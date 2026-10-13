# Documentação — Pulso & Cia (rascunho para preencher o modelo da faculdade)

**Tema:** E-commerce de relógios | **Público-alvo:** classes B e C | **Integrantes:** 1 (individual)
**Tecnologias:** ASP.NET Core MVC (C#), Entity Framework Core, SQL Server, Bootstrap 5

## 1. Descrição
Loja virtual de relógios com preços acessíveis e parcelamento em até 6x. Clientes consultam o catálogo,
montam o carrinho e fazem pedidos. A equipe da loja gerencia produtos, clientes e pedidos em uma área restrita.

## 2. Requisitos funcionais
- RF01 Visitante consulta catálogo, filtra (nome, categoria, marca, preço) e vê detalhes do produto
- RF02 Visitante se cadastra e faz login como cliente
- RF03 Cliente adiciona/remove itens no carrinho e finaliza o pedido
- RF04 Cliente consulta seus pedidos
- RF05 Funcionário faz login na área restrita
- RF06 CRUD de produtos, categorias, marcas, clientes e usuários
- RF07 Consulta de pedidos e alteração de status (cancelar devolve estoque)
- RF08 Dashboard com vendas, totais e alerta de estoque baixo

## 3. Requisitos não funcionais
Interface responsiva (Bootstrap), senhas com hash, controle de acesso por perfil, validação de dados no servidor.

## 4. Perfis
Visitante, Cliente, Vendedor, Admin (Admin também gerencia usuários).

## 5. Modelo de dados
Categoria(Id, Nome, Descricao) | Marca(Id, Nome) | Produto(Id, Nome, Descricao, Preco, Estoque, ImagemUrl, CategoriaId, MarcaId, Ativo, Destaque)
Cliente(Id, Nome, Email, SenhaHash, Telefone, Endereco, DataCadastro) | Usuario(Id, Nome, Email, SenhaHash, Perfil)
Pedido(Id, ClienteId, DataPedido, Status, ValorTotal) | ItemPedido(Id, PedidoId, ProdutoId, Quantidade, PrecoUnitario)
Relações: Categoria 1—N Produto; Marca 1—N Produto; Cliente 1—N Pedido; Pedido 1—N ItemPedido; Produto 1—N ItemPedido.

## 6. Telas
Pública: Home, Catálogo, Detalhes, Carrinho, Login, Cadastro, Meus pedidos, Sobre, Contato.
Restrita: Dashboard, listas e formulários (salvar/consultar/alterar/excluir) de cada entidade, detalhe do pedido.
