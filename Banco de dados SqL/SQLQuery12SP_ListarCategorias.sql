USE EcommerceDB;
go
---VAMOS FAZER A PROCEDURE LISTAR CATEGORIA
--- PROCEDURE PARA LISTAR TODAS AS CATEGORIAS ATIVAS DO E-COMMERCE

CREATE OR ALTER PROCEDURE sp_ListarCategorias
AS
BEGIN
	SET NOCOUNT ON;

	SELECT 
		IdCategoria,
		Nome
	FROM Categorias
	WHERE Ativo = 1 -- Retorna apenas as categorias que não foram desativadas
	ORDER BY Nome ASC; -- Organiza em ordem alfabética (A-Z)
END;
GO

---TESTANDO ELA
EXEC sp_ListarCategorias;