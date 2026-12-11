USE EcommerceDB;
GO


CREATE TABLE CarrinhoItem (
    IdCarrinhoItem INT IDENTITY(1,1) PRIMARY KEY,
    IdCarrinho INT NOT NULL,
    IdProduto INT NOT NULL,
    Quantidade INT NOT NULL DEFAULT 1,
    CONSTRAINT FK_CarrinhoItem_Carrinho FOREIGN KEY (IdCarrinho) REFERENCES Carrinho(IdCarrinho),
    CONSTRAINT FK_CarrinhoItem_Produtos FOREIGN KEY (IdProduto) REFERENCES Produtos(IdProduto)
);
GO