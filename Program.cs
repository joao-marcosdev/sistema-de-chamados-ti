var builder = WebApplication.CreateBuilder(args);
var dados = new Banco(builder.Environment.ContentRootPath);
dados.Inicializar();
var app = builder.Build();
app.UseDefaultFiles();
app.UseStaticFiles();

app.MapGet("/api/chamados", () => dados.Listar());
app.MapGet("/api/chamados/{id:long}", (long id) => dados.Detalhar(id));

app.MapPost("/api/chamados", (NovoChamado pedido) =>
{
    var titulo = pedido.Titulo?.Trim() ?? "";
    var descricao = pedido.Descricao?.Trim() ?? "";
    var solicitante = pedido.Solicitante?.Trim() ?? "";
    if (titulo.Length is < 3 or > 100 || descricao.Length is < 5 or > 2000 ||
        solicitante.Length is < 2 or > 80 || !PrioridadeValida(pedido.Prioridade))
        return Results.BadRequest(new { erro = "Revise título (3–100), descrição (5–2000), solicitante (2–80) e prioridade." });

    return dados.Criar(titulo, descricao, solicitante, pedido.Prioridade!);
});

app.MapPut("/api/chamados/{id:long}/atendimento", (long id, Atendimento pedido) =>
{
    var tecnico = pedido.Tecnico?.Trim() ?? "";
    var nota = pedido.Nota?.Trim() ?? "";
    if (tecnico.Length is < 2 or > 80 || nota.Length > 1000 || pedido.Versao < 1 ||
        !PrioridadeValida(pedido.Prioridade) || pedido.Status is not ("Em atendimento" or "Resolvido"))
        return Results.BadRequest(new { erro = "Confira técnico (2–80), status, prioridade e nota (até 1000 caracteres)." });
    return dados.Atender(id, pedido with { Tecnico = tecnico, Nota = nota, Relatorio = pedido.Relatorio?.Trim() });
});

app.MapGet("/api/pessoas", () => dados.Pessoas());
app.MapPost("/api/pessoas", (Cadastro pedido) => dados.Cadastrar(pedido));
app.MapDelete("/api/pessoas/{id:long}", (long id) => dados.RemoverPessoa(id));
app.MapGet("/api/historico", () => dados.HistoricoGeral());
app.MapPost("/api/chamados/{id:long}/reabrir", (long id, Reabertura pedido) => dados.Reabrir(id, pedido));
app.MapPost("/api/chamados/{id:long}/avaliar", (long id, Avaliacao pedido) => dados.Avaliar(id, pedido));

app.Run();

static bool PrioridadeValida(string? prioridade) => prioridade is "Baixa" or "Média" or "Alta";
