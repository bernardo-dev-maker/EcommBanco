USE EcommerceDB;
GO

----ESSA PROCEDURE VAI RECEBER O NOME DA CATEGORIA E SALVAR NO BANCO---

CREATE OR ALTER PROCEDURE sp_SalvarCategoria
	@Nome VARCHAR(100)
AS
BEGIN
	SET NOCOUNT ON;---ESSA LINHA ELA SERVE PARA DESLIGAR AS MENSAGENS INTERNAS DO SQL(AQUELA MENSAGEM 1 LINHA AFETADA) ISSO ECONOMIZA TRÁFEGO DE REDE E MELHORA A PERFORMANCE DA API C#

	---INSERE A NOVA CATEGORIA--
	INSERT INTO Categorias (Nome)---Pega o valor que veio do C# no parâmetro @Nome e grava na coluna Nome da tabela Categorias.
	VALUES (@Nome);

	---ESSA LINHA RETORNA O ID DA CATEGORIA RECÉM-CRIADA PARA A API C#]
	SELECT SCOPE_IDENTITY() AS NovoIdCategoria;----Esta linha é crucial! O campo IdCategoria é gerado automaticamente pelo banco (IDENTITY). O SCOPE_IDENTITY() pega o exato ID que o banco acabou de gerar para essa nova categoria e devolve para o C#. Assim, o C# sabe qual é o código numérico da categoria que acabou de ser criada.
END;
GO



---AGORA VAMOS CRIAR A PROCEDURE SALVAR PRODUTOS, ESSA PROC RECEBE AS INFORMAÇÕES DO PRODUTO E A IdCateegorias A QUAL ELE PERTENCE

CREATE OR ALTER PROCEDURE sp_SalvarProdutos
	@IdCategoria INT,
	@Nome VARCHAR(150),
	@Descricao VARCHAR(MAX),
	@Preco DECIMAL(10,2),----Garante precisão numérea para o dinheiro (até 8 dígitos inteiros e 2 casas decimais, ex: 99999999.99).
	@Estoque INT,
	@UrlImagem VARCHAR(500)
AS
BEGIN
	SET NOCOUNT ON;

	---VALIDAÇÃO DE SEGURANÇA: GARANTE QUE O ESTOQUE NÃO SEJA REGATIVO
	IF @Estoque < 0   -------Esta é uma Regra de Defesa. Antes de dar o INSERT, o banco testa: "O usuário digitou um estoque menor que zero?". Se sim, o comando RAISERROR interrompe a execução imediatamente e lança uma exceção. O RETURN faz o SQL parar ali mesmo, impedindo que o registro incorreto seja gravado no banco.
	BEGIN
		RAISERROR('O estoque não pode ser negativo.', 16, 1);---
		RETURN;
	END
	INSERT INTO Produtos (IdCategoria, Nome, Descricao, Preco, Estoque, UrlImagem)
	VALUES (@IdCategoria, @Nome, @Descricao, @Preco, @Estoque, @UrlImagem);

	SELECT SCOPE_IDENTITY() AS NovoIdProduto;
END;
GO


---AGORA VAMOS CRIAR A PROCEDURE QUE VAI ABASTECER A NOSSA TELA PRINCIPAL DO E-COMMERCE.ELA USA UM INNER JOIB PARA TRAZER O NOME DA CATEGORIA JUNTO COM O PRODUTO.

CREATE OR ALTER PROCEDURE sp_ListarProdutosVitrine---Esta procedure é o motor da tela principal do e-commerce.
AS
BEGIN
	SET NOCOUNT ON;

	SELECT
		P.IdProduto,
		P.IdCategoria,
		P.Nome AS NomeProduto,
		P.Descricao,
		P.Preco,
		P.Estoque,
		P.UrlImagem,
		C.Ativo,
		C.DataCadastro,
		C.Nome AS NomeCategoria
	FROM Produtos P
	INNER JOIN Categorias C ON P.IdCategoria = C.IdCategoria -----Junta a tabela Produtos (apelidada de P) com a tabela Categorias (apelidada de C). É assim que conseguimos pegar o nome da categoria que pertence àquele produto.
	WHERE P.Ativo = 1 AND C.Ativo = 1 AND P.Estoque > 0       -->P.Ativo = 1: Só exibe produtos que não foram desativados (Soft Delete).
	ORDER BY P.Nome ASC;                                      -->C.Ativo = 1: Se uma categoria inteira for desativada (ex: "Moda de Inverno"), todos os produtos dessa categoria somem automaticamente da vitrine.
END;                                                          --->P.Estoque > 0: Garante que o cliente não consiga ver nem comprar um produto que está zerado no estoque.
GO                                                            --->ORDER BY P.Nome ASC: Organiza os produtos em ordem alfabética (A-Z) para exibição na tela.      


-----CRIANDO A PROCEDURE sp_CADASTROCLIENTE

CREATE OR ALTER PROCEDURE sp_CadastroCliente
	@Email VARCHAR(100),
	@SenhaHash VARCHAR(255),
	@Nome VARCHAR(100),
	@CPF VARCHAR(11),
	@Telefone VARCHAR(20)
AS 
BEGIN
	SET NOCOUNT ON;

	---AQUI É O INÍCIO DO BLOCO DE PROTEÇÃO CONTRA ERROS
	BEGIN TRY
		--AQUI ABRE A TRANSAÇÃO
		BEGIN TRANSACTION;

		-- 1° INSERE A CONTA DE ACESSO NA TABELA USUÁRIOS
		INSERT INTO Usuarios (Email, SenhaHash, Perfil, Ativo)
		VALUES (@Email, @SenhaHash, 'Cliente', 1);

		--2° CAPTURA O IDUSUARIO QUE O BANCO ACABOU DE GERAR
		DECLARE @NovoIdUsuario INT;
		SET @NovoIdUsuario = SCOPE_IDENTITY();

		--3° INSERE OS DADOS PESSOAIS NA TABELA CLIENTES APONTANDO PARA O IDUSUARIO
		INSERT INTO Clientes (IdUsuario, Nome, CPF, Telefone)
		VALUES (@NovoIdUsuario, @Nome, @CPF, @Telefone);

		--SE TUDO DER CERTO ATÉ AQUI, CONFIRMA A GRAVAÇÃO NO BANCO!
		COMMIT TRANSACTION;

		--RETORNA O ID DO CLIENTE CRIADO PARA A APLICAÇÃO
		SELECT SCOPE_IDENTITY() AS NovoIdCliente;
	END TRY
	BEGIN CATCH
		---SE OCORRER ALGUM ERRO EM QUALQUER ETAPA, DESFAZ TUDO O QUE FOI FEITO!
		IF @@TRANCOUNT > 0
			ROLLBACK TRANSACTION;

			---AQUI LANÇA O ERRO ORIGINAL PARA QUE A API C# SAIBA O QUE ACONTECEU
			THROW;
	END CATCH
END;
GO



---AGORA VAMOS CRIAR A SP_CADASTRARENDEREÇO

---AGORA VAMOS CRIAR A PROCEDURE QUE PERMITE AO CLIENTE CADASTRAR NOVOS ENDEREÇOS NA CONTA DELE

CREATE OR ALTER PROCEDURE sp_CadastarEndereco
	@IdCliente INT,
	@CEP VARCHAR(8),
	@Logradouro VARCHAR(150),
	@Numero VARCHAR(20),
	@Complemento VARCHAR(50),
	@Bairro VARCHAR(100),
	@Cidade VARCHAR(100),
	@Estado CHAR(2),
	@Principal BIT

	AS
	BEGIN
		SET NOCOUNT ON;
		
		--SE O NOVO EENDEREÇO FOR MARCADO COMO PRINCIPAL,
		--DESMARCAMOS OS OUTROS ENDEREÇOS ANTIGOS DESTE MESMO CLIENTE
		IF @Principal = 1
		BEGIN 
			UPDATE Enderecos
			SET Principal = 0
			WHERE IdCliente = @IdCliente;
		END	

		--AQUI INSERE O NOVO ENDEREÇO

		INSERT INTO Enderecos (
			IdCliente, CEP, Logradouro, Numero,
			Complemento, Bairro, Cidade, Estado, Principal
		)
		VALUES (
			@IdCliente, @CEP, @Logradouro, @Numero,
			@Complemento, @Bairro, @Cidade, @Estado, @Principal
		);

		SELECT SCOPE_IDENTITY() AS NovoIdEndereco;
	END;
	GO




	---AGORA VAMOS CRIAR A PROCEDURE DO CARRINHO

	CREATE OR ALTER PROCEDURE SP_AdicionarCarrinho
		@IdCliente INT,
		@IdProduto INT,
		@Quantidade INT
	AS
	BEGIN
		SET NOCOUNT ON;

		--1° VERIFICA SE O PRODUTO TEM ESTOQUE DISPONÍVEL SUFICIENTE
		DECLARE @EstoqueAtual INT;
		SELECT @EstoqueAtual = Estoque FROM Produtos WHERE IdProduto = @IdProduto AND Ativo = 1;

		IF @EstoqueAtual IS NULL OR @EstoqueAtual < @Quantidade
		BEGIN
			RAISERROR('Estoque insuficiente para este produto.', 16, 1);
			RETURN;
		END

		---2° SE O PRODUTO JÁ ESTIVER NO CARRINHO DO CLIENTE, APENAS ATUALIZA A QUANTIDADE
		IF EXISTS (SELECT 1 FROM Carrinho WHERE IdCliente = @IdCliente AND IdProduto = @IdProduto)
		BEGIN
			UPDATE Carrinho
			SET Quantidade = Quantidade + @Quantidade
			WHERE IdCliente = @IdCliente AND IdProduto = @IdProduto;
		END
		ELSE
		BEGIN
			---3° SE FOR A PRIMEIRA VEZ ADICIONADO ESTE PRODUTO, FAZ O INSERT
			INSERT INTO Carrinho (IdCliente, IdProduto, Quantidade)
			VALUES (@IdCliente, @IdProduto, @Quantidade);
		END

	END;
	GO




	--AGORA VAMOS CRIAR A PROCEDURE MAIS  IMPORTANTE DE TODO O E-COMMERCE , APROCEDURE FINALIZARPEDIDO ELA VAI ENCAPSULAR TODAS AS REGRAS DE NEGÓCIOS DE UMA VENDA EM UMA ÚNICA
	--TRANSAÇÃO sql(BEGIN TRANSACTION), GARANTINDO ATOMICIDADE ABSOLUTA
	--OU SEJA: OU TUDO DÁ CERTO OU NADA MUDA NO BANCO

	CREATE OR ALTER PROCEDURE sp_FinalizarPedido
		@IdCliente INT,
		@IdEnderecoEntrega INT
	AS

	BEGIN
		SET NOCOUNT ON;

		BEGIN TRY
			BEGIN TRANSACTION;

			--1° VALIDA SE O CARRINHO DO CLIENTE NÃO ESTÁ VAZIO
			IF NOT EXISTS (SELECT 1 FROM Carrinho WHERE IdCliente = @IdCliente)
			BEGIN
				RAISERROR('O carrinho está vazio.', 16, 1);
				RETURN;
			END

			--2° CALCULA O VALOR TOTAL DOS ITENS NO CARRINHO
			DECLARE @ValorTotal	DECIMAL(10,2);

			SELECT
				@ValorTotal = SUM(C.Quantidade * P.Preco)
			FROM Carrinho C
			INNER JOIN Produtos P ON C.IdProduto = P.IdProduto
			WHERE C.IdCliente = @IdCliente;

			--3° CRIAR O PEDIDO (CABEÇALHO)
			INSERT INTO Pedidos (IdCliente, IdEnderecoEntrega, ValorTotal, Status)
			VALUES(@IdCliente, @IdEnderecoEntrega, @ValorTotal, 'Aguardando Pagamento');

			DECLARE @NovoIdPedido INT;
			SET @NovoIdPedido = SCOPE_IDENTITY();

			--4° COPIA OS ITENS DO CARRINHO PARA ITENSPEDIDO CONGELANDO O PREÇO ATUAL
			INSERT INTO ItenPedido (IdPedido, IdProduto, Quantidade, PrecoUnitario)
			SELECT
				@NovoIdPedido,
				C.IdProduto,
				C.Quantidade,
				P.Preco --PREÇO FICA CONGELADO NO MOMENTO EXATO DO CHECKOUT!
			FROM Carrinho C
			INNER JOIN Produtos P ON C.IdProduto = P.IdProduto
			WHERE C.IdCliente = @IdCliente;
			
			--5° ATUALIZA (DÁ BAIXA) NO ESTOQUE DOS PRODUTOS COMPRADOS
			UPDATE P 
			SET P.Estoque = P.Estoque - C.Quantidade
			FROM Produtos P
			INNER JOIN Carrinho C ON P.IdProduto = C.IdProduto
			WHERE C.IdCliente = @IdCliente;

			--6° LIMPA O CARRINHO DO CLIENTE
			DELETE FROM Carrinho WHERE IdCliente = @IdCliente;

			COMMIT TRANSACTION;

			--RETORNA O ID DO PEDIDO GERADO PARA A APLICAÇÃO
			SELECT @NovoIdPedido AS IdPedidoGerado;
		END TRY
		BEGIN CATCH
			IF @@TRANCOUNT > 0
				ROLLBACK TRANSACTION;
			THROW;	
		END CATCH
	END;
	GO
