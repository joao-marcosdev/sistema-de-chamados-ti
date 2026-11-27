# HelpDesk · Plantão TI

Sistema local de chamados de TI em C#, ASP.NET Core 10, SQLite e JavaScript. O painel acompanha prioridades, situação dos protocolos e tempo de primeira resposta. Cada ciclo de atendimento guarda seu relatório de conclusão e a avaliação do cliente.

## Instalar pelo terminal no Windows

Abra o PowerShell. Se já tiver o Git e o .NET 10 SDK, avance diretamente para a clonagem. Para instalar as ferramentas pelo terminal, execute:

```powershell
winget install --id Git.Git --exact
winget install --id Microsoft.DotNet.SDK.10 --exact
```

Feche e abra o PowerShell para carregar as ferramentas instaladas. Confira se a segunda linha lista um SDK 10.x.

```powershell
git --version
dotnet --list-sdks
```

Na pasta onde deseja guardar o projeto, execute uma linha por vez. Estes comandos também funcionam no macOS e Linux com Git e o .NET 10 SDK instalados.

```sh
git clone https://github.com/joao-marcosdev/sistema-de-chamados-ti.git
cd sistema-de-chamados-ti
dotnet restore
dotnet run --urls http://localhost:5080
```

Quando aparecer **Now listening on**, abra **http://localhost:5080** no navegador. Para abri-lo pelo PowerShell, use `Start-Process http://localhost:5080` em outra janela. Mantenha o terminal do servidor aberto durante o uso. Pressione **Ctrl+C** para encerrar.

### Atualizar uma instalação existente

Com o servidor parado, abra o terminal na pasta clonada e execute:

```sh
git pull --ff-only
dotnet restore
dotnet run --urls http://localhost:5080
```

O sistema cria ou atualiza automaticamente `App_Data/chamados.db`. Ao atualizar da versão anterior, os protocolos e eventos existentes são preservados. Os nomes de clientes e técnicos que constam nos chamados passam a integrar os cadastros. Conclusões antigas continuam com a documentação disponível no histórico original.

## Experimentar o fluxo

1. Em **Clientes**, cadastre **Recepção**. Em **Técnicos**, cadastre **Equipe de suporte**. Você também pode digitar um nome novo ao abrir ou assumir um chamado.
2. Clique em **Novo chamado**, informe o cliente, título, prioridade e descrição. Um exemplo é uma impressora que aparece offline.
3. Abra o protocolo em **Chamados**, escolha o técnico e salve com o status **Em atendimento**. Registre as ações nas notas de atendimento.
4. Para concluir, escolha **Resolvido** e preencha o **Relatório de conclusão**. Descreva o diagnóstico, a ação executada e o resultado do teste.
5. Abra o protocolo resolvido para dar **1 a 5 estrelas** e, se quiser, deixar um comentário. Cada conclusão aceita uma avaliação.
6. Se o problema voltar, informe o motivo em **Reabrir chamado**. O mesmo protocolo retorna à fila **Aberto**, disponível para nova atribuição. A conclusão seguinte recebe outro relatório e pode ser avaliada separadamente.
7. Consulte **Histórico de atendimentos** para ver os eventos da equipe. Clique em um evento para abrir o protocolo e consultar todos os relatórios, avaliações e reaberturas.

Em **Clientes** e **Técnicos**, o botão **Remover** desativa o cadastro após confirmação. Os nomes continuam visíveis nos chamados anteriores. Para permitir novas atribuições à mesma pessoa, cadastre seu nome novamente.

## Painel e dados

A interface usa vermelho escuro e preto. Com a fila vazia, o painel identifica seus gráficos como **Dados de exemplo**. Depois do primeiro chamado, exibe as informações do banco. O projeto foi desenvolvido para demonstração local, com identificação manual e sem autenticação.

| Componente | Local |
| --- | --- |
| Rotas da API e contratos | `Program.cs` e `Modelos.cs` |
| Persistência, migração, histórico e conclusões | `Dados/` |
| Interface e gráficos | `wwwroot/` |
| Guia de commits para Windows | [Publicar no GitHub](docs/PUBLICAR-NO-GITHUB.md) |
