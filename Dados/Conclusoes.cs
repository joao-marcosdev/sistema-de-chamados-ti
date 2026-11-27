using Microsoft.Data.Sqlite;

public sealed partial class Banco
{
    private static List<Conclusao> LerConclusoes(SqliteConnection db, SqliteTransaction tx, long id)
    {
        using var sql = Comando(db, tx, """
            SELECT tecnico, concluido_em, relatorio, estrelas, comentario, reaberto_em
            FROM conclusoes WHERE chamado_id=$id ORDER BY id DESC
            """, ("$id", id));
        using var r = sql.ExecuteReader();
        var lista = new List<Conclusao>();
        while (r.Read()) lista.Add(new(r.GetString(0), r.GetString(1), r.IsDBNull(2) ? null : r.GetString(2),
            r.IsDBNull(3) ? null : r.GetInt32(3), r.IsDBNull(4) ? null : r.GetString(4),
            r.IsDBNull(5) ? null : r.GetString(5)));
        return lista;
    }

    public List<Registro> HistoricoGeral()
    {
        using var db = Abrir();
        using var sql = Comando(db, null, """
            SELECT c.id,c.titulo,h.registrado_em,h.mensagem FROM historico h
            JOIN chamados c ON c.id=h.chamado_id ORDER BY h.id DESC
            """);
        using var r = sql.ExecuteReader();
        var lista = new List<Registro>();
        while (r.Read()) lista.Add(new(r.GetInt64(0), r.GetString(1), r.GetString(2), r.GetString(3)));
        return lista;
    }

    private static IResult? ValidarResolvido(Chamado? chamado, int versao)
    {
        if (chamado is null) return Results.NotFound(new { erro = "Chamado não encontrado." });
        if (chamado.Versao != versao) return Results.Conflict(new { erro = "Reabra os detalhes para carregar a última atualização." });
        if (chamado.Status != "Resolvido") return Results.BadRequest(new { erro = "O chamado precisa estar resolvido." });
        return null;
    }

    public IResult Avaliar(long id, Avaliacao pedido)
    {
        var comentario = pedido.Comentario?.Trim() ?? "";
        if (pedido.Estrelas is < 1 or > 5 || comentario.Length > 1000)
            return Results.BadRequest(new { erro = "Escolha de 1 a 5 estrelas e use até 1000 caracteres no comentário." });
        using var db = Abrir();
        using var tx = db.BeginTransaction();
        var erro = ValidarResolvido(Buscar(db, tx, id), pedido.Versao);
        if (erro != null) return erro;
        using var avaliar = Comando(db, tx, """
            UPDATE conclusoes SET estrelas=$nota, comentario=$texto
            WHERE chamado_id=$id AND reaberto_em IS NULL AND estrelas IS NULL
            """, ("$nota", pedido.Estrelas), ("$texto", comentario), ("$id", id));
        if (avaliar.ExecuteNonQuery() != 1) return Results.Conflict(new { erro = "Esta conclusão já foi avaliada." });
        using var atualizar = Comando(db, tx, "UPDATE chamados SET versao=versao+1 WHERE id=$id", ("$id", id));
        atualizar.ExecuteNonQuery();
        Registrar(db, tx, id, Agora(), $"Avaliação do cliente: {pedido.Estrelas}/5. {comentario}".TrimEnd());
        tx.Commit();
        return Results.NoContent();
    }

    public IResult Reabrir(long id, Reabertura pedido)
    {
        var motivo = pedido.Motivo?.Trim() ?? "";
        if (motivo.Length is < 1 or > 1000) return Results.BadRequest(new { erro = "Informe o motivo da reabertura (até 1000 caracteres)." });
        using var db = Abrir();
        using var tx = db.BeginTransaction();
        var erro = ValidarResolvido(Buscar(db, tx, id), pedido.Versao);
        if (erro != null) return erro;
        var data = Agora();
        using var sql = Comando(db, tx, """
            UPDATE conclusoes SET reaberto_em=$data WHERE chamado_id=$id AND reaberto_em IS NULL;
            UPDATE chamados SET status='Aberto', tecnico='', versao=versao+1 WHERE id=$id;
            """, ("$id", id), ("$data", data));
        sql.ExecuteNonQuery();
        Registrar(db, tx, id, data, $"Chamado reaberto. Motivo: {motivo}");
        tx.Commit();
        return Results.NoContent();
    }
}
