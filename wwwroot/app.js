const el = id => document.getElementById(id);
const novo = el("form-novo");
const atender = el("form-atender");
const dataLocal = new Intl.DateTimeFormat("pt-BR", { dateStyle: "short", timeStyle: "short" });
let fila = [];
let atual;

function elemento(tag, texto, classe) {
  const node = document.createElement(tag);
  node.textContent = texto;
  if (classe) node.className = classe;
  return node;
}

async function api(url, metodo = "GET", dados) {
  const opcoes = { method: metodo };
  if (dados) {
    opcoes.headers = { "Content-Type": "application/json" };
    opcoes.body = JSON.stringify(dados);
  }
  const resposta = await fetch(url, opcoes);
  if (!resposta.ok) {
    const corpo = await resposta.json().catch(() => ({}));
    throw new Error(corpo.erro || "Falha ao consultar o servidor. Tente novamente.");
  }
  if (resposta.status !== 204) return resposta.json();
}

function renderizar() {
  const busca = el("busca").value.trim().toLocaleLowerCase("pt-BR");
  const status = el("f-status").value;
  const prioridade = el("f-prioridade").value;
  const selecao = fila.filter(c =>
    (!status || c.status === status) && (!prioridade || c.prioridade === prioridade) &&
    `#${c.id} ${c.titulo} ${c.solicitante}`.toLocaleLowerCase("pt-BR").includes(busca));
  const lista = el("fila");
  lista.replaceChildren();
  if (!selecao.length) {
    const msg = fila.length ? "Nenhum chamado corresponde aos filtros." : "A fila está vazia. Abra o primeiro chamado para começar.";
    lista.append(elemento("p", msg, "empty"));
  }
  for (const c of selecao) {
    const linha = elemento("button", "", "item");
    const info = elemento("span", "");
    info.append(elemento("strong", c.titulo), elemento("small", `#${c.id} · ${c.solicitante}`));
    const tags = elemento("span", "", "tags");
    tags.append(elemento("span", c.prioridade, c.prioridade === "Alta" ? "tag alta" : "tag"), elemento("span", c.status, "tag"));
    linha.append(info, tags);
    linha.onclick = () => abrirDetalhes(c.id).catch(mostrarErro);
    lista.append(linha);
  }
}

function mostrarErro(e) { el("aviso").textContent = e.message; }
async function carregar() { fila = await api("/api/chamados"); renderizar(); renderizarPainel(fila); }

async function abrirDetalhes(id) {
  const { chamado, historico } = await api(`/api/chamados/${id}`);
  atual = chamado;
  el("protocolo").textContent = "Chamado #" + id;
  el("titulo-detalhes").textContent = chamado.titulo;
  el("resumo").textContent = [chamado.solicitante, chamado.status, "Prioridade " + chamado.prioridade,
    chamado.tecnico || "Sem técnico atribuído"].join(" · ");
  el("descricao").textContent = chamado.descricao;
  el("historico").replaceChildren(...historico.map(evento => {
    const li = elemento("li", evento.mensagem);
    const t = elemento("time", dataLocal.format(new Date(evento.registradoEm)));
    t.dateTime = evento.registradoEm;
    li.prepend(t);
    return li;
  }));
  atender.reset();
  atender.hidden = chamado.status === "Resolvido";
  atender.elements.tecnico.value = chamado.tecnico;
  atender.elements.prioridade.value = chamado.prioridade;
  atender.elements.status.options[1].disabled = chamado.status === "Aberto";
  atender.elements.nota.required = false;
  atender.querySelector(".erro").textContent = "";
  el("detalhes").showModal();
}

async function enviar(evento, salvar, mensagem) {
  evento.preventDefault();
  const form = evento.currentTarget;
  const botao = form.querySelector(".primary");
  botao.disabled = true;
  form.querySelector(".erro").textContent = "";
  try {
    const resultado = await salvar(Object.fromEntries(new FormData(form)));
    form.closest("dialog").close();
    el("aviso").textContent = mensagem(resultado);
    if (form === novo) {
      el("busca").value = "";
      el("f-status").value = "";
      el("f-prioridade").value = "";
      location.hash = "chamados";
    }
    await carregar().catch(mostrarErro);
  } catch (e) { form.querySelector(".erro").textContent = e.message; }
  finally { botao.disabled = false; }
}

el("novo").onclick = () => {
  novo.reset();
  novo.querySelector(".erro").textContent = "";
  el("criacao").showModal();
};
document.querySelectorAll(".fechar").forEach(b => b.onclick = () => b.closest("dialog").close());

el("atualizar").onclick = () => carregar().then(() => el("aviso").textContent = "Fila atualizada.").catch(mostrarErro);
atender.elements.status.onchange = () => atender.elements.nota.required = atender.elements.status.value === "Resolvido";
novo.onsubmit = e => enviar(e, d => api("/api/chamados", "POST", d), r => `Chamado #${r.id} aberto.`);
atender.onsubmit = e => enviar(e, d => api(`/api/chamados/${atual.id}/atendimento`, "PUT",
  { ...d, versao: atual.versao }), () => "Atendimento registrado.");
