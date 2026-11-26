# HelpDesk · Plantão TI

Sistema full-stack para acompanhar um chamado de suporte desde a abertura até o registro da solução. O solicitante descreve o problema e define a prioridade. O técnico assume o chamado, registra o atendimento e documenta a solução. Cada etapa fica disponível no histórico do protocolo.

**Tecnologias** — C#, ASP.NET Core 10 (Minimal API), SQLite, SQL, HTML, CSS e JavaScript.

## Executar no Windows

1. Instale o [.NET 10 SDK](https://dotnet.microsoft.com/pt-br/download/dotnet/10.0). Abra um novo PowerShell depois de instalar.
2. Abra a pasta que contém `Chamados.csproj` no Explorador de Arquivos. Clique na barra de endereço, digite `powershell` e pressione Enter.
3. Execute os comandos abaixo, um por vez. O primeiro mostra os SDKs instalados (procure uma linha iniciada por 10). O segundo baixa as dependências. O terceiro inicia o servidor.

```powershell
dotnet --list-sdks
dotnet restore
dotnet run --urls http://localhost:5080
```

4. Quando aparecer **Now listening on**, abra **http://localhost:5080** no navegador. Mantenha o terminal aberto enquanto usa o sistema. Para encerrá-lo, pressione **Ctrl+C**.

Na primeira execução, o sistema cria as tabelas e o arquivo `App_Data/chamados.db`. Os chamados continuam disponíveis depois de reiniciar o servidor. A demonstração roda localmente, com identificação manual do solicitante e do técnico, sem login ou separação de permissões. Use nomes fictícios para demonstrá-la.

## Painel de suporte

O painel apresenta seis indicadores, o volume por situação e prioridade, o percentual resolvido entre os chamados abertos hoje, a atribuição da fila ativa e três gráficos de distribuição. A curva amarela mostra, por dia da primeira resposta, a média de minutos entre abertura e primeiro atendimento nos últimos sete dias. Dias sem resposta ficam sem ponto no gráfico.

Ao abrir uma base vazia, o painel exibe **Dados de exemplo** para demonstrar os gráficos. A fila, os relatórios e as listas de pessoas sempre mostram os registros reais. Após a abertura do primeiro chamado, o painel passa automaticamente para **Dados da fila**. No menu lateral, use **Chamados** para consultar os protocolos e **Técnicos** ou **Solicitantes** para ver os totais por pessoa.

## Demonstração em três minutos

1. Clique em **Novo chamado**. Informe o título **Impressora da recepção offline**, o solicitante **Equipe Recepção**, a prioridade **Alta** e descreva o problema. Clique em **Abrir chamado**. A fila mostra o protocolo e o contador de abertos aumenta.
2. Clique no título na fila. Em **Técnico responsável**, escreva **Técnico A**. Mantenha **Em atendimento**, registre a nota **Verificando o cabo de rede** e salve.
3. Abra o mesmo chamado. Selecione **Resolvido**, escreva **Cabo reconectado e página de teste impressa** na nota e salve.
4. Filtre a fila por **Resolvido** e abra o protocolo. O histórico deve mostrar a abertura, o início do atendimento e a solução. Reinicie o servidor e consulte o mesmo número para verificar a persistência.

## Como o projeto funciona

| Arquivo | Responsabilidade |
| --- | --- |
| `wwwroot/index.html` e `wwwroot/estilo.css` | Painel, menu lateral, fila e formulários responsivos |
| `wwwroot/painel.js` | Calcula indicadores, desenha gráficos e controla a navegação |
| `wwwroot/app.js` | Lê formulários, chama a API com fetch e atualiza a tela |
| `Program.cs` e `Modelos.cs` | Recebem as requisições HTTP, validam os campos e definem os dados trocados |
| `Dados/Banco.cs` | Executa SQL parametrizado e grava o atendimento e seu histórico na mesma transação |
| `Dados/schema.sql` | Define as tabelas chamados e historico, ligadas pelo número do chamado |

| Método e rota | Resultado |
| --- | --- |
| GET /api/chamados | Lista a fila, com os protocolos mais recentes primeiro |
| POST /api/chamados | Abre um chamado e devolve seu ID (201) |
| GET /api/chamados/{id} | Consulta os detalhes e o histórico |
| PUT /api/chamados/{id}/atendimento | Atualiza técnico, status, prioridade e nota (204) |

O fluxo segue **Aberto → Em atendimento → Resolvido**. Um chamado em atendimento aceita novas notas e mudanças de prioridade ou responsável. Para resolver, o técnico precisa descrever a solução. O protocolo resolvido fica disponível para consulta. Se duas abas abrirem o mesmo chamado, a API verifica a versão e devolve 409 quando a segunda tenta salvar dados desatualizados.

## Publicar no GitHub

O [guia de Git para Windows](docs/PUBLICAR-NO-GITHUB.md) acompanha a preparação do repositório, o primeiro commit, o envio ao GitHub e o próximo commit.
