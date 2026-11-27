using Microsoft.Data.Sqlite;

public sealed partial class Banco
{
    private static SqliteCommand Comando(SqliteConnection db, SqliteTransaction? tx, string texto,
        params (string Nome, object Valor)[] parametros)
    {
        var sql = db.CreateCommand();
        sql.Transaction = tx;
        sql.CommandText = texto;
        foreach (var p in parametros) sql.Parameters.AddWithValue(p.Nome, p.Valor);
        return sql;
    }

    private static string Chave(string nome) => nome.Trim().Normalize().ToUpperInvariant();

    private static void MigrarCadastros(SqliteConnection db)
    {
        using var tx = db.BeginTransaction();
        using var versao = Comando(db, tx, "PRAGMA user_version");
        if (Convert.ToInt32(versao.ExecuteScalar()) >= 1) return;
        using var antigos = Comando(db, tx, """
            SELECT DISTINCT 'cliente', solicitante FROM chamados
            UNION SELECT DISTINCT 'tecnico', tecnico FROM chamados WHERE tecnico <> ''
            """);
        var nomes = new List<(string Tipo, string Nome)>();
        using (var r = antigos.ExecuteReader())
            while (r.Read()) nomes.Add((r.GetString(0), r.GetString(1)));
        foreach (var p in nomes) NomeParaChamado(db, tx, p.Tipo, p.Nome);
        using var migrar = Comando(db, tx, """
            INSERT INTO conclusoes(chamado_id, tecnico, concluido_em)
            SELECT c.id, c.tecnico, COALESCE((SELECT h.registrado_em FROM historico h
                WHERE h.chamado_id=c.id ORDER BY h.id DESC LIMIT 1), c.criado_em)
            FROM chamados c WHERE c.status='Resolvido';
            PRAGMA user_version = 1;
            """);
        migrar.ExecuteNonQuery();
        tx.Commit();
    }

    // Na abertura ou atribuição, nomes novos também podem ser cadastrados diretamente.
    private static string? NomeParaChamado(SqliteConnection db, SqliteTransaction tx, string tipo, string nome)
    {
        var chave = Chave(nome);
        using var inserir = Comando(db, tx, """
            INSERT INTO pessoas(tipo,nome,chave) VALUES ($tipo,$nome,$chave)
            ON CONFLICT(tipo,chave) DO NOTHING
            """, ("$tipo", tipo), ("$nome", nome), ("$chave", chave));
        inserir.ExecuteNonQuery();
        using var buscar = Comando(db, tx,
            "SELECT nome FROM pessoas WHERE tipo=$tipo AND chave=$chave AND ativo=1",
            ("$tipo", tipo), ("$chave", chave));
        return buscar.ExecuteScalar() as string;
    }

    private static IResult CadastroRemovido() => Results.Conflict(new
        { erro = "Este cadastro foi removido. Escolha outro nome ou cadastre a pessoa novamente." });

    public List<Pessoa> Pessoas()
    {
        using var db = Abrir();
        using var sql = Comando(db, null, "SELECT id,tipo,nome FROM pessoas WHERE ativo=1 ORDER BY chave");
        using var r = sql.ExecuteReader();
        var lista = new List<Pessoa>();
        while (r.Read()) lista.Add(new(r.GetInt64(0), r.GetString(1), r.GetString(2)));
        return lista;
    }

    public IResult Cadastrar(Cadastro pedido)
    {
        var nome = pedido.Nome?.Trim() ?? "";
        if (nome.Length is < 2 or > 80 || pedido.Tipo is not ("cliente" or "tecnico"))
            return Results.BadRequest(new { erro = "Informe o tipo e um nome entre 2 e 80 caracteres." });
        using var db = Abrir();
        using var sql = Comando(db, null, """
            INSERT INTO pessoas(tipo,nome,chave) VALUES ($tipo,$nome,$chave)
            ON CONFLICT(tipo,chave) DO UPDATE SET ativo=1 WHERE ativo=0
            RETURNING id
            """, ("$tipo", pedido.Tipo), ("$nome", nome), ("$chave", Chave(nome)));
        if (sql.ExecuteScalar() is not long id) return Results.Conflict(new { erro = "Este nome já está cadastrado." });
        return Results.Ok(new { id });
    }

    public IResult RemoverPessoa(long id)
    {
        using var db = Abrir();
        using var sql = Comando(db, null, "UPDATE pessoas SET ativo=0 WHERE id=$id AND ativo=1", ("$id", id));
        return sql.ExecuteNonQuery() == 1 ? Results.NoContent() : Results.NotFound(new { erro = "Cadastro não encontrado." });
    }
}
