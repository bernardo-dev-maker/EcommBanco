USE EcommerceDB;
GO

CREATE OR ALTER PROCEDURE sp_ListarCategorias
AS
BEGIN
	SET NOCOUNT ON;
	SELECT 
		IdCategoria,
		Nome,
		Ativo
	FROM Categorias
	WHERE Ativo = 1
	ORDER BY Nome ASC;
END;
GO