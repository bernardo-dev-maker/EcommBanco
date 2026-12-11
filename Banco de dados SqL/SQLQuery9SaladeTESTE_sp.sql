USE EcommerceDB;
go

                      -----NOSSA SALA DE TESTE DAS NOSSAS PROCEDURES-------


----ESSA LINHA CADASTRA A CATEGORIA 1
EXEC sp_SalvarCategoria @Nome = 'Eletrônicos';

---ESSA LINHA CADASTRA A CATEGORIA 2
EXEC sp_SalvarCategoria @Nome = 'Informática';



----AQUI VAMOS CADASTRAR 2 PRODUTOS VINCULADOS A ESSAS VATEGORIAS

---VAMOS CADASTRAR UM PRODUTO NA CATEGORIA 1 (ELETRÔNICOS)
EXEC sp_SalvarProdutos	
	@IdCategoria = 1,
	@Nome = 'Smartphone Galaxy S23',
	@Descricao = 'Smartphone 256GB Tela 6.1',
	@Preco = 3499.90,
	@Estoque = 10,
	@UrlImagem = 'https://link-da-imagem.com/foto1.jpg';


----VAMOS CADASTRAR MAIS UM PRODUTO NA CATEGORIA 2 (INFORMÁTICA)
EXEC sp_SalvarProdutos
	@IdCategoria = 2,
	@Nome = 'Notebook Dell Core i7',
	@Descricao = 'Notebook 16GB RAM SSD 512GB',
	@Preco = 4899.00,
	@Estoque = 5,
	@UrlImagem = 'https://link-da-imagem.com/foto2.jpg';
	
	---AGORA VAMOS DAR UM EXEC PARA VER OS DADOS COMBINADOS NA VITRINE

	EXEC sp_ListarProdutosVitrine;

	SELECT * FROM Produtos;

	DELETE FROM Produtos WHERE IdProduto = 3;


	---AQUI VAMOS TESTAR O CADASTRO COM TRANSAÇÃO

	---AGORA VAMOS TESTAR O CADASTRO DO NOSSO PRIMEIRO CLIENTE REAL EXECUTANDO A PROCEDURE SP_CADASTROCLIENTE

	EXEC sp_CadastroCliente
		@Email = 'joao.silva@gmail.com',
		@SenhaHash = '$2a$11$e8k...hashficticio', --ESSA SERÁ  A CRIPTOGRAFIA QUE VIRÁ DO C#
		@Nome = 'João da Silva',
		@CPF = '1234567891',
		@Telefone = '149999988888';


SELECT * FROM Usuarios;
SELECT * FROM Clientes;




-----AGORA VAMOS TESTAR A PROCEDURE CADASTRAR ENDEREÇOS

EXEC sp_CadastarEndereco	
	@IdCliente = 1,
	@CEP = '01001000',
	@Logradouro = 'Praça da Sé',
	@Numero = '100',
	@Complemento = 'Apto 12',
	@Bairro = 'Sé',
	@Cidade = 'São Paulo',
	@Estado = 'SP',
	@Principal = 1;

	SELECT * FROM Enderecos;

	

	---TESTANDO A PROCEDURE ADICIONAR CARRINHO

	---1° TESTE: ADICIONAR 1 SMARTPHONE NO CARRINHO DO JOÃO
	EXEC sp_AdicionarCarrinho @IdCliente = 1, @IdProduto = 1, @Quantidade = 1;

	---2° TESTE ADICIONAR MAIS 2 SMARTPHONES NO CARRINHO DO JOÃO (O MESMO PRODUTO)
	EXEC sp_AdicionarCarrinho @IdCliente = 1, @IdProduto = 1, @Quantidade = 3;

	SELECT * FROM Carrinho;


	---TESTANTO A TABELA PEDIDOS E ITENSPEDIDO

	SELECT * FROM Pedidos;
	SELECT * FROM ItenPedido;





	---VAMOS TESTAR A PROCEDURE FinalizarPedido
	EXEC sp_FinalizarPedido @IdCliente = 1, @IdEnderecoEntrega = 1;