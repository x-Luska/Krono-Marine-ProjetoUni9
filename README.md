# Krono Marine

Loja virtual de relógios que fiz como trabalho da faculdade (curso de Análise e Desenvolvimento de Sistemas). O tema era livre, então escolhi relógios, com foco em quem quer um modelo bom sem gastar muito.

O trabalho pedia duas partes: uma área pública, onde qualquer pessoa vê os produtos e compra, e uma área restrita, onde a loja cadastra e gerencia tudo no banco de dados. Fiz o projeto sozinho, do banco às telas.

## O que o sistema faz

**Área pública**
- Página inicial com os produtos em destaque
- Catálogo com busca e filtros por categoria, marca e preço máximo, com ordenação por preço
- Página de detalhes do produto
- Carrinho de compras (guardado na sessão do navegador)
- Cadastro e login de cliente
- Finalização do pedido e lista de "Meus pedidos" (só para cliente logado)
- Páginas Sobre e Contato

**Área restrita (`/Admin`)**
- Dashboard com totais de produtos, clientes, pedidos e vendas, mais a lista de produtos com estoque baixo e os últimos pedidos
- CRUD de produtos, categorias, marcas, clientes e usuários
- Gerenciamento de pedidos, com troca de status (Pendente, Pago, Enviado, Entregue, Cancelado)

**Perfis de acesso**

| Perfil   | O que pode fazer |
|----------|------------------|
| Cliente  | Comprar e ver os próprios pedidos |
| Vendedor | Acessar o painel. Só consulta produtos, categorias e marcas. Gerencia clientes e pedidos |
| Admin    | Tudo isso, mais criar, editar e excluir produtos, categorias, marcas e usuários |

As restrições do vendedor estão no servidor (`[Authorize(Roles = ...)]` nos controllers), e não só escondendo botão na tela. Se ele tentar abrir uma URL de edição direto, recebe acesso negado.

## Tecnologias

- C# e ASP.NET Core MVC (.NET 8)
- Entity Framework Core
- PostgreSQL, hospedado no Supabase
- Bootstrap 5 e Bootstrap Icons
- Autenticação por cookie, com senhas guardadas como hash (PBKDF2)

## Como rodar

Você precisa do [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0) e de um banco PostgreSQL.

1. Clone o repositório:
   ```
   git clone https://github.com/x-Luska/krono-marine-ProjetoUni9.git
   cd krono-marine-ProjetoUni9
   ```

2. A string de conexão com o banco não está no repositório. Crie um arquivo chamado `appsettings.Development.json` na raiz do projeto, no mesmo formato do `appsettings.json`, com os dados reais:
   ```json
   {
     "ConnectionStrings": {
       "DefaultConnection": "Host=...;Port=5432;Database=postgres;Username=...;Password=...;SSL Mode=Require;Trust Server Certificate=true"
     }
   }
   ```
   Pode ser um banco do Supabase ou um PostgreSQL local. Se for local, o `SSL Mode` pode ser `Disable`.

3. Rode, no PowerShell:
   ```
   $env:ASPNETCORE_ENVIRONMENT = "Development"
   dotnet run --urls "http://localhost:5050"
   ```
   O passo do `ASPNETCORE_ENVIRONMENT` é necessário porque o projeto não tem `launchSettings.json`, e sem ele o `dotnet run` não lê o arquivo do passo 2.

4. Abra `http://localhost:5050`.

Na primeira execução as tabelas são criadas e o banco recebe dados de exemplo (categorias, marcas, 10 produtos e dois usuários). Se aparecer um aviso de "falha" no log nas execuções seguintes, é só o Entity Framework avisando que as tabelas já existem. O site continua normalmente.

## Logins de exemplo

| Perfil   | E-mail                | Senha        |
|----------|-----------------------|--------------|
| Admin    | admin@pulsocia.com    | Admin@123    |
| Vendedor | vendedor@pulsocia.com | Vendedor@123 |

Cliente: é só se cadastrar em `/Conta/Cadastro`.

Esses e-mails ainda têm o nome antigo do projeto (Pulso & Cia), porque troquei o nome da loja depois que o sistema já estava pronto.

## Estrutura

```
Areas/Admin/     painel administrativo (controllers e views)
Controllers/     área pública
Models/          entidades do banco
Data/            AppDbContext e dados de exemplo (SeedData)
Helpers/         hash de senha e carrinho na sessão
ViewModels/      modelos usados só nas telas
Views/           telas da área pública
wwwroot/         CSS e imagens
```

## O que ainda falta

- Não tem pagamento de verdade. O pedido é registrado, mas ninguém paga nada.
- Não tem cálculo de frete.
- As imagens dos produtos são por URL. Não existe upload de arquivo.
- O carrinho fica na sessão, então some se o servidor reiniciar.
- Não usei migrations. As tabelas são criadas direto pelo código na inicialização, o que serve para este projeto mas não para um banco que muda com frequência.
- Não escrevi testes automatizados.