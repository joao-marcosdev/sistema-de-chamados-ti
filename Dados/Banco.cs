using System.Globalization;
using Microsoft.Data.Sqlite;

public sealed partial class Banco
{
    private readonly string conexao;
    // O primeiro evento é a abertura. O segundo marca o início do atendimento.
    private const string Colunas = """
        id, titulo, descricao, solicitante, prioridade, status, tecnico, criado_em, versao,
        (SELECT registrado_em FROM historico WHERE chamado_id = chamados.id
         ORDER BY id LIMIT 1 OFFSET 1) AS primeira_resposta
        """;


    public Banco(string raiz)
    {
        var pasta = Directory.CreateDirectory(Path.Combine(raiz, "App_Data"));
        conexao = new SqliteConnectionStringBuilder
        {
            DataSource = Path.Combine(pasta.FullName, "chamados.db"),
            ForeignKeys = true
        }.ToString();
    }

    private SqliteConnection Abrir()
    {
        var db = new SqliteConnection(conexao);
        db.Open();
        return db;
    }

    public void Inicializar()
    {
        using var arquivo = typeof(Banco).Assembly.GetManifestResourceStream("schema.sql")!;
        using var leitor = new StreamReader(arquivo);
        using var db = Abrir();
        using var sql = db.CreateCommand();
        sql.CommandText = leitor.ReadToEnd();
        sql.ExecuteNonQuery();
        MigrarCadastros(db);
    }

    private static Chamado Ler(SqliteDataReader r) => new(r.GetInt64(0), r.GetString(1), r.GetString(2),
        r.GetString(3), r.GetString(4), r.GetString(5), r.GetString(6), r.GetString(7), r.GetInt32(8))
        { PrimeiraResposta = r.IsDBNull(9) ? null : r.GetString(9) };

    public List<Chamado> Listar()
    {
        using var db = Abrir();
        using var sql = db.CreateCommand();
        sql.CommandText = $"SELECT {Colunas} FROM chamados ORDER BY id DESC";
        using var leitor = sql.ExecuteReader();
        var fila = new List<Chamado>();
        while (leitor.Read()) fila.Add(Ler(leitor));
        return fila;
    }

    private static Chamado? Buscar(SqliteConnection db, SqliteTransaction tx, long id)
    {
        using var sql = db.CreateCommand();
        sql.Transaction = tx;
        sql.CommandText = $"SELECT {Colunas} FROM chamados WHERE id = $id";
        sql.Parameters.AddWithValue("$id", id);
        using var leitor = sql.ExecuteReader();
        return leitor.Read() ? Ler(leitor) : null;
    }

    public IResult Detalhar(long id)
    {
        using var db = Abrir();
        using var tx = db.BeginTransaction(deferred: true);
        var chamado = Buscar(db, tx, id);
        if (chamado is null) return Results.NotFound(new { erro = "Chamado não encontrado." });
        using var sql = db.CreateCommand();
        sql.Transaction = tx;
        sql.CommandText = "SELECT registrado_em, mensagem FROM historico WHERE chamado_id = $id ORDER BY id";
        sql.Parameters.AddWithValue("$id", id);
        var historico = new List<Evento>();
        using (var leitor = sql.ExecuteReader())
            while (leitor.Read()) historico.Add(new(leitor.GetString(0), leitor.GetString(1)));
        return Results.Ok(new { chamado, historico, conclusoes = LerConclusoes(db, tx, id) });
    }

    private static void Registrar(SqliteConnection db, SqliteTransaction tx, long id, string data, string mensagem)
    {
        using var sql = db.CreateCommand();
        sql.Transaction = tx;
        sql.CommandText = "INSERT INTO historico(chamado_id, registrado_em, mensagem) VALUES ($id, $data, $mensagem)";
        sql.Parameters.AddWithValue("$id", id);
        sql.Parameters.AddWithValue("$data", data);
        sql.Parameters.AddWithValue("$mensagem", mensagem);
        sql.ExecuteNonQuery();
    }

    private static string Agora() => DateTime.UtcNow.ToString("o", CultureInfo.InvariantCulture);

    public IResult Criar(string titulo, string descricao, string solicitante, string prioridade)
    {
        using var db = Abrir();
        using var tx = db.BeginTransaction();
        var cliente = NomeParaChamado(db, tx, "cliente", solicitante);
        if (cliente is null) return CadastroRemovido();
        using var sql = db.CreateCommand();
        sql.Transaction = tx;
        sql.CommandText = """
            INSERT INTO chamados(titulo, descricao, solicitante, prioridade, criado_em)
            VALUES ($titulo, $descricao, $solicitante, $prioridade, $data) RETURNING id
            """;
        var data = Agora();
        sql.Parameters.AddWithValue("$titulo", titulo);
        sql.Parameters.AddWithValue("$descricao", descricao);
        sql.Parameters.AddWithValue("$solicitante", cliente);
        sql.Parameters.AddWithValue("$prioridade", prioridade);
        sql.Parameters.AddWithValue("$data", data);
        var id = (long)sql.ExecuteScalar()!;
        Registrar(db, tx, id, data, $"Abertura por {cliente}. Prioridade {prioridade}.");
        tx.Commit();
        return Results.Created($"/api/chamados/{id}", new { id });
    }

    public IResult Atender(long id, Atendimento pedido)
    {
        using var db = Abrir();
        using var tx = db.BeginTransaction();
        var anterior = Buscar(db, tx, id);
        if (anterior is null) return Results.NotFound(new { erro = "Chamado não encontrado." });
        if (pedido.Versao != anterior.Versao)
            return Results.Conflict(new { erro = "Outra atualização foi salva. Feche e abra o chamado para ver a versão atual." });
        if (anterior.Status == "Resolvido" || (anterior.Status == "Aberto" && pedido.Status == "Resolvido"))
            return Results.BadRequest(new { erro = "Siga a ordem Aberto → Em atendimento → Resolvido." });
        if (pedido.Status == "Resolvido" && (pedido.Relatorio?.Length ?? 0) is < 1 or > 4000)
            return Results.BadRequest(new { erro = "Informe um relatório de conclusão com até 4000 caracteres." });
        var tecnico = NomeParaChamado(db, tx, "tecnico", pedido.Tecnico!);
        if (tecnico is null) return CadastroRemovido();
        if (tecnico == anterior.Tecnico && pedido.Status == anterior.Status &&
            pedido.Prioridade == anterior.Prioridade && string.IsNullOrEmpty(pedido.Nota))
            return Results.BadRequest(new { erro = "Altere um campo ou escreva uma nota." });

        using var sql = db.CreateCommand();
        sql.Transaction = tx;
        sql.CommandText = """
            UPDATE chamados SET tecnico = $tecnico, status = $status, prioridade = $prioridade,
                versao = versao + 1 WHERE id = $id
            """;
        sql.Parameters.AddWithValue("$tecnico", tecnico);
        sql.Parameters.AddWithValue("$status", pedido.Status!);
        sql.Parameters.AddWithValue("$prioridade", pedido.Prioridade!);
        sql.Parameters.AddWithValue("$id", id);
        sql.ExecuteNonQuery();
        var mensagem = $"Responsável: {tecnico}. Status: {pedido.Status}. Prioridade: {pedido.Prioridade}.";
        if (!string.IsNullOrEmpty(pedido.Nota)) mensagem += $" Nota: {pedido.Nota}";
        var data = Agora();
        if (pedido.Status == "Resolvido")
        {
            using var conclusao = Comando(db, tx, """
                INSERT INTO conclusoes(chamado_id, tecnico, concluido_em, relatorio)
                VALUES ($id, $tecnico, $data, $relatorio)
                """, ("$id", id), ("$tecnico", tecnico), ("$data", data), ("$relatorio", pedido.Relatorio!));
            conclusao.ExecuteNonQuery();
        }
        Registrar(db, tx, id, data, mensagem);
        tx.Commit();
        return Results.NoContent();
    }
}
