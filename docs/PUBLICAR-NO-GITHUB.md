# Do ZIP ao primeiro commit no GitHub

Você vai publicar os arquivos do projeto individualmente. Assim, quem visitar o repositório poderá ler o README, navegar pelo C# e consultar o esquema SQL no próprio GitHub.

## 1. Abra o PowerShell na pasta certa

1. Baixe o ZIP, clique nele com o botão direito e escolha **Extrair Tudo**.
2. Abra a pasta extraída até encontrar **Chamados.csproj**, **README.md** e **Program.cs** juntos.
3. Clique na barra de endereço do Explorador, digite **powershell** e pressione Enter.
4. Execute uma linha de cada vez.

```powershell
Get-Location
Get-ChildItem -Force
git --version
```

O primeiro comando mostra em qual pasta você está. O segundo lista os arquivos, incluindo o .gitignore. O terceiro deve mostrar uma versão do Git. Se o Windows não reconhecer git, instale o [Git para Windows](https://git-scm.com/downloads/win) e abra um novo PowerShell na pasta do projeto.

## 2. Inicie o repositório e confira a autoria

```powershell
git init -b main
git config user.name
git config user.email
```

O primeiro comando cria o histórico local com a ramificação principal chamada main. Os dois seguintes mostram qual nome e e-mail aparecerão nos commits. Se estiverem vazios ou quiser usar outros neste projeto, substitua os exemplos pelos seus dados.

```powershell
git config user.name "Seu nome no GitHub"
git config user.email "seu-email-de-commit"
```

Para associar o commit à sua conta e manter seu endereço pessoal privado, copie o endereço noreply exibido nas configurações de e-mail do GitHub. Esses comandos configuram a autoria apenas neste repositório.

## 3. Faça o primeiro commit

```powershell
git status
git add .
git diff --cached --stat
git commit -m "feat: adiciona sistema de chamados de TI"
git log -1 --oneline
```

| Comando | O que observar |
| --- | --- |
| git status | Exibe o que o Git encontrou na pasta. No primeiro uso, os arquivos aparecem como novos. |
| git add . | Prepara os arquivos da pasta atual, respeitando o .gitignore. |
| git diff --cached --stat | Mostra os arquivos que vão entrar no commit. Confira README.md, Program.cs, Dados e wwwroot. Os dados de App_Data e as pastas bin e obj ficam de fora. |
| git commit -m | Salva uma versão local com a mensagem entre aspas. |
| git log -1 --oneline | Mostra o código curto do commit e sua mensagem. |

## 4. Crie um repositório vazio no GitHub

Entre na sua conta e abra [Novo repositório](https://github.com/new). Use **sistema-de-chamados-ti** como nome. Para um portfólio visível a recrutadores, escolha **Public**. Deixe desmarcada a criação de README, .gitignore e licença nessa tela, pois seu primeiro commit já está pronto. Clique em **Create repository**. Na página seguinte, selecione **HTTPS** e copie a URL terminada em .git.

## 5. Envie o commit

No mesmo PowerShell, substitua a URL da primeira linha pela que você copiou.

```powershell
git remote add origin https://github.com/SEU-USUARIO/sistema-de-chamados-ti.git
git remote -v
git push -u origin main
```

**origin** é o apelido do repositório no GitHub. Confira o endereço mostrado por git remote -v antes de enviar. O push envia o histórico da main. A opção -u associa a ramificação local à remota, permitindo usar apenas git push nos próximos envios. Se uma janela de autenticação abrir, entre na sua conta pelo navegador.

Atualize a página do repositório. Você deve ver a mensagem do primeiro commit, os arquivos na raiz e o README logo abaixo. Quem clonar o projeto poderá executá-lo seguindo o README. A publicação do código no GitHub e a hospedagem do servidor ASP.NET Core são etapas distintas.

## 6. Pratique o próximo commit

Abra README.md e acrescente, com suas palavras, o que aprendeu ao testar o atendimento. Salve o arquivo e execute:

```powershell
git diff
git add README.md
git commit -m "docs: registra aprendizado com o fluxo de atendimento"
git push
git status
```

Veja a mudança na aba de commits do GitHub. Ao final, git status deve indicar que a área de trabalho está limpa.

## Se aparecer uma mensagem inesperada

| Mensagem | Como conferir |
| --- | --- |
| Author identity unknown | Configure user.name e user.email como na etapa 2 e repita o commit. |
| remote origin already exists | Confira com git remote -v. Se o endereço estiver certo, siga para o push. Se foi digitado errado, corrija com git remote set-url origin seguido da URL correta. |
| src refspec main does not match any | Use git log -1 para verificar o primeiro commit e git branch --show-current para conferir o nome da ramificação. Se o primeiro commit existe e a ramificação tem outro nome, use git branch -m main. |
| Repository not found | Confira se o repositório foi criado, se a URL está correta e se você entrou na conta que tem acesso. |
| rejected / fetch first no primeiro envio | Acesse o repositório remoto e confira seu conteúdo. Para seguir este roteiro preservando o histórico existente, crie um novo repositório vazio e atualize a URL com git remote set-url origin. |

Referência oficial para publicar um projeto local. [Documentação do GitHub](https://docs.github.com/pt/migrations/importing-source-code/using-the-command-line-to-import-source-code/adding-locally-hosted-code-to-github)

## Atualizar um repositório que já contém a primeira versão

Se você já publicou a primeira versão e a pasta local está conectada ao GitHub, extraia este ZIP em uma pasta separada. Copie o conteúdo extraído para a raiz do repositório existente (onde está Chamados.csproj). Mantenha as pastas .git e App_Data locais. Se você editou os mesmos arquivos, compare as alterações antes de copiá-los.

Rode o projeto e confira o painel. Depois, no PowerShell da pasta do repositório:

```powershell
git status
git add wwwroot Dados/Banco.cs Modelos.cs README.md docs/PUBLICAR-NO-GITHUB.md
git diff --cached --stat
git commit -m "feat: adiciona painel de suporte com indicadores e gráficos"
git push
```
