public record NovoChamado(string? Titulo, string? Descricao, string? Solicitante, string? Prioridade);
public record Atendimento(string? Tecnico, string? Status, string? Prioridade, string? Nota, int Versao);
public record Chamado(long Id, string Titulo, string Descricao, string Solicitante, string Prioridade,
    string Status, string Tecnico, string CriadoEm, int Versao)
{
    public string? PrimeiraResposta { get; init; }
}
public record Evento(string RegistradoEm, string Mensagem);
