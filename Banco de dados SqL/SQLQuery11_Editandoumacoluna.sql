USE EcommerceDB;
GO

---ALTERANDO A O NOME DA COLUNA INCORRETA PARA EMAIL
EXEC sp_rename 'Usuarios.Emaail', 'Email', 'COLUMN';
GO

--'Usuarios.NomeErrado': O SQL precisa saber exatamente qual tabela e qual coluna você quer mexer.
--'Email': O novo nome correto que a coluna vai passar a ter.
--'COLUMN': Avisa o SQL Server que o objeto que você está renomeando é uma coluna (e não uma tabela ou procedure).

SELECT TOP 1 * FROM Usuarios;