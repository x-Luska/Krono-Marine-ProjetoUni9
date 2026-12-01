# Krono Marine

Loja virtual de relógios feita como projeto da disciplina **Projeto e Modelagem de Sistemas de Software**, do curso de Análise e Desenvolvimento de Sistemas da UNINOVE (2026).

A ideia da loja é simples: vender relógios de marcas conhecidas, com preço justo e parcelamento, para quem quer um relógio bom sem gastar muito. Escolhemos esse tema porque é um tipo de e-commerce que todo mundo já usou, então ficou mais fácil pensar nas telas e nas regras do ponto de vista de quem compra.

O sistema tem duas partes. A **área pública**, onde qualquer pessoa navega pelo catálogo, monta o carrinho e faz o pedido, e a **área restrita**, onde a equipe da loja cadastra produtos, acompanha os pedidos e controla o estoque.

## Equipe

| Nome | RA |
|------|----|
| Kenai Alves Lima | 924208796 |
| Lucas dos Santos | 924204560 |
| Lucas Gonçalves Dias | 924207340 |
| Rodrigo Macedo | 924203986 |
| Vitor Pimenta | 924121061 |

## O que foi entregue

O modelo da disciplina pedia sete partes. Esta tabela mostra onde cada uma está:

| Item pedido | Situação | Onde está |
|---|---|---|
| 1. Objetivo do sistema | Entregue | Documento do trabalho (PDF) |
| 2.1 Análise da concorrência (checklist de 53 itens) | Entregue | Documento do trabalho. Analisamos o site da Time Center |
| 2.2 Wireframe de uma tela de cadastro | Entregue | Documento do trabalho e `docs/wireframe-cadastro.png` |
| 3. Requisitos funcionais e não funcionais | Entregue | Documento do trabalho (14 RFs e 12 RNFs) |
| 4. Processo de negócio em BPMN | Entregue | Documento do trabalho e `docs/bpmn-processo-de-venda.png` |
| 5. Site simples em ASP | Entregue | Este repositório (ASP.NET Core MVC) e prints em `docs/prints` |
| 6. Conclusão | Entregue | Documento do trabalho |
| 7. Referências (ABNT) | Entregue | Documento do trabalho |

## Funcionalidades

**Área pública**
- Página inicial com os relógios em destaque
- Catálogo com busca por nome, filtros por categoria, marca e preço máximo, e ordenação por preço
- Página de detalhes de cada produto
- Carrinho de compras, que não deixa colocar mais unidades do que o estoque tem
- Cadastro e login de cliente
- Finalização do pedido, com baixa automática no estoque
- Página "Meus pedidos", onde o cliente acompanha o status de cada compra
- Páginas Sobre nós e Contato

**Área restrita (`/Admin`)**
- Painel com total de produtos, clientes, pedidos e valor vendido, além de um alerta de produtos com 5 unidades ou menos e os últimos pedidos
- Cadastro, consulta, edição e exclusão de produtos, categorias, marcas, clientes e usuários da equipe
- Lista de pedidos com filtro por status. O status vai de Pendente para Pago, Enviado e Entregue. Se o pedido for cancelado, os itens voltam para o estoque

**Perfis de acesso**

| Perfil | O que pode fazer |
|---|---|
| Visitante | Ver o catálogo e montar o carrinho |
| Cliente | Comprar e acompanhar os próprios pedidos |
| Vendedor | Entrar no painel, consultar produtos, categorias e marcas, e cuidar de clientes e pedidos |
| Administrador | Tudo o que o vendedor faz, mais criar, editar e excluir produtos, categorias, marcas e usuários |

As permissões são checadas no servidor, com `[Authorize(Roles = ...)]` nos controllers. Não é só esconder botão: se o vendedor digitar direto o endereço de uma tela de edição, o sistema mostra acesso negado.

## Telas do sistema

Prints tirados com o sistema rodando em `http://localhost:5050`, já conectado ao banco no Supabase.

**Página inicial**, com o banner e os relógios em destaque:

![Página inicial](docs/prints/01-pagina-inicial.png)

**Catálogo** filtrando relógios analógicos de até R$ 300:

![Catálogo com filtro](docs/prints/02-catalogo-filtro.png)

**Cadastro de cliente**, a mesma tela do wireframe (`docs/wireframe-cadastro.png`):

![Cadastro de cliente](docs/prints/03-cadastro-cliente.png)

**Carrinho** com três relógios, antes de finalizar o pedido:

![Carrinho](docs/prints/04-carrinho.png)

**Meus pedidos**, logo depois de finalizar a compra. O pedido entra como Pendente:

![Meus pedidos](docs/prints/05-meus-pedidos.png)

**Painel administrativo**, com o total vendido, o alerta de estoque baixo e o pedido que acabou de chegar:

![Dashboard do painel](docs/prints/06-painel-dashboard.png)

**Produtos no painel**, onde o administrador cadastra, edita e exclui relógios. O estoque baixo aparece em vermelho:

![Lista de produtos no painel](docs/prints/07-painel-produtos.png)

## Tecnologias

- C# com ASP.NET Core MVC (.NET 8)
- Entity Framework Core
- PostgreSQL **na nuvem, pelo [Supabase](https://supabase.com)**
- Bootstrap 5, Bootstrap Icons e fonte Montserrat
- Login por cookie, com senhas guardadas como hash PBKDF2 (nunca em texto puro)

### Banco de dados na nuvem

O banco não roda no computador de quem abre o projeto. Ele fica hospedado no Supabase, um serviço que oferece PostgreSQL na nuvem, num servidor em São Paulo (`sa-east-1`). Escolhemos assim por dois motivos:

- Todo mundo do grupo trabalha com os mesmos dados. Um produto cadastrado por um aparece para os outros.
- Ninguém precisa instalar PostgreSQL. Basta ter o .NET e a string de conexão.

Na primeira vez que o sistema roda, ele cria as tabelas sozinho e cadastra dados de exemplo: 4 categorias, 6 marcas, 10 relógios e 2 usuários da equipe.

Um detalhe do plano gratuito: se o banco ficar alguns dias sem uso, o Supabase pausa o projeto. Se o site der erro de conexão mesmo com tudo certo, alguém da equipe precisa entrar no painel do Supabase e reativar o banco.

## Como abrir o projeto (passo a passo para Windows)

Leva uns 15 minutos na primeira vez. Depois disso é só o passo 6.

### 1. Abrir o terminal

Aperte **Windows + X** e clique em **Terminal** (ou **Windows PowerShell**).

Cole um comando por vez (botão direito do mouse cola no terminal), aperte Enter e espere terminar antes de colar o próximo.

### 2. Instalar o Git e o .NET 8

```powershell
winget install Git.Git
```

Quando terminar:

```powershell
winget install Microsoft.DotNet.SDK.8
```

Se o terminal perguntar alguma coisa, digite `Y` e aperte Enter.

### 3. Fechar e abrir o terminal de novo

Esse passo é obrigatório, senão o Windows não reconhece os programas que acabaram de ser instalados. Depois de reabrir, confira:

```powershell
git --version
dotnet --version
```

Se aparecerem números, deu certo. O do `dotnet` tem que começar com 8.

### 4. Baixar o projeto

**Se recebeu o zip pelo Google Drive:** extraia o zip em `C:\Projetos`, abra o terminal e entre na pasta:

```powershell
cd C:\Projetos\Krono-Marine-ProjetoUni9
```

Depois pule para o passo 6.

**Se for baixar pelo GitHub:**

```powershell
mkdir C:\Projetos
cd C:\Projetos
git clone https://github.com/x-Luska/Krono-Marine-ProjetoUni9.git
cd Krono-Marine-ProjetoUni9
```

Se o `mkdir` avisar que a pasta já existe, pode ignorar.

### 5. Configurar a conexão com o banco

**Recebeu o projeto pelo zip do Google Drive?** Pule este passo. O arquivo `appsettings.Development.json`, com a conexão completa, já vem dentro do zip. Vá direto para o passo 6.

**Baixou pelo GitHub?** A senha do banco não fica no GitHub. Peça para alguém da equipe a string de conexão e crie o arquivo de configuração:

```powershell
notepad appsettings.Development.json
```

O Bloco de Notas vai perguntar se quer criar o arquivo. Clique em **Sim**, cole o texto abaixo trocando `SENHA_DO_BANCO` pela senha que a equipe passou, salve com **Ctrl + S** e feche:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Host=aws-1-sa-east-1.pooler.supabase.com;Port=5432;Database=postgres;Username=postgres.uzmtexflyergpqrmiedq;Password=SENHA_DO_BANCO;SSL Mode=Require;Trust Server Certificate=true"
  }
}
```

Para conferir:

```powershell
dir appsettings*
```

Têm que aparecer dois arquivos: `appsettings.json` e `appsettings.Development.json`. Se o segundo terminar em `.txt`, o Bloco de Notas salvou errado. Apague e faça de novo.

O `appsettings.Development.json` já está no `.gitignore`, então ele nunca sobe para o GitHub.

### 6. Ligar o site

```powershell
$env:ASPNETCORE_ENVIRONMENT = "Development"
dotnet run --urls "http://localhost:5050"
```

A primeira vez demora um pouco. Espere aparecer:

```
Now listening on: http://localhost:5050
```

Se aparecer em vermelho um aviso `fail ... CREATE TABLE`, está tudo bem. É o sistema tentando criar tabelas que já existem no banco.

A linha do `ASPNETCORE_ENVIRONMENT` é necessária porque é ela que faz o .NET ler o arquivo do passo 5.

### 7. Abrir no navegador

Acesse **http://localhost:5050** no Chrome ou no Edge.

| Perfil | E-mail | Senha |
|---|---|---|
| Administrador | admin@pulsocia.com | Admin@123 |
| Vendedor | vendedor@pulsocia.com | Vendedor@123 |
| Cliente | crie uma conta em **Cadastre-se** | a que você escolher |

Os e-mails ainda têm o nome antigo do projeto (Pulso & Cia). Trocamos o nome da loja depois que o sistema já estava pronto e preferimos não mexer nos usuários que já estavam no banco.

### 8. Desligar

Clique no terminal e aperte **Ctrl + C**. O site só funciona enquanto o terminal estiver aberto.

### Da próxima vez

Não precisa instalar nada de novo:

```powershell
cd C:\Projetos\Krono-Marine-ProjetoUni9
git pull
$env:ASPNETCORE_ENVIRONMENT = "Development"
dotnet run --urls "http://localhost:5050"
```

O `git pull` baixa o que o resto do grupo tiver atualizado.

### Deu erro?

| Mensagem | O que fazer |
|---|---|
| `git` ou `dotnet` não é reconhecido | Feche o terminal e abra outro (passo 3) |
| `address already in use` | O site já está rodando em outra janela. Feche as outras ou troque 5050 por 5051 no comando e acesse http://localhost:5051 |
| Erro de conexão, banco ou senha | Revise o passo 5. O texto tem que estar idêntico, sem espaço sobrando e sem aspas faltando |
| O banco não responde | O Supabase pode ter pausado o banco por falta de uso. Avise quem administra o projeto no Supabase para reativar |
| Qualquer outro erro | Tire um print do terminal inteiro e mande no grupo |

## Estrutura de pastas

```
Areas/Admin/   painel administrativo (controllers e telas)
Controllers/   área pública: Home, Catálogo, Carrinho, Conta
Models/        tabelas do banco: Produto, Categoria, Marca, Cliente, Usuario, Pedido, ItemPedido
Data/          conexão com o banco (AppDbContext) e dados de exemplo (SeedData)
Helpers/       hash de senha e carrinho na sessão
ViewModels/    modelos usados só nas telas
Views/         telas da área pública
wwwroot/       CSS e imagens
docs/          wireframe, BPMN e prints das telas (docs/prints)
```

## O que ficou de fora

Algumas coisas que uma loja de verdade teria e que não entraram no escopo do trabalho:

- Pagamento real. O pedido é registrado como Pendente e a equipe muda o status manualmente.
- Cálculo de frete.
- Upload de imagem dos produtos. Hoje a imagem é cadastrada por URL.
- O carrinho fica na sessão do servidor, então some se o site for reiniciado.
- Não usamos migrations. As tabelas são criadas pelo código na inicialização.
- Testes automatizados.
