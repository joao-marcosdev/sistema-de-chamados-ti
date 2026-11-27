public record NovoChamado(string? Titulo, string? Descricao, string? Solicitante, string? Prioridade);
public record Atendimento(string? Tecnico, string? Status, string? Prioridade, string? Nota, int Versao, string? Relatorio = null);
public record Chamado(long Id, string Titulo, string Descricao, string Solicitante, string Prioridade,
    string Status, string Tecnico, string CriadoEm, int Versao)
{
    public string? PrimeiraResposta { get; init; }
}
public record Evento(string RegistradoEm, string Mensagem);

public record Cadastro(string? Tipo, string? Nome);
public record Pessoa(long Id, string Tipo, string Nome);
public record Reabertura(int Versao, string? Motivo);
public record Avaliacao(int Versao, int Estrelas, string? Comentario);
public record Conclusao(string Tecnico, string ConcluidoEm, string? Relatorio, int? Estrelas,
    string? Comentario, string? ReabertoEm);
public record Registro(long ChamadoId, string Titulo, string RegistradoEm, string Mensagem);
