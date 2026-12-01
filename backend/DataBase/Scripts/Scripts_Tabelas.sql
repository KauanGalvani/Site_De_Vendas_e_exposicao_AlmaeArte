CREATE TABLE [dbo].[Obras_TB] (
[Id] int NOT NULL,
[Titulo] nvarchar(50) NOT NULL,
[Imagem] nvarchar(500) NOT NULL,
[Categoria] nvarchar(50) NOT NULL,
[Preco] decimal(18,2) NOT NULL,
PRIMARY KEY ([Id])
);

CREATE TABLE [dbo].[Compras_TB] (
    [Id] uniqueidentifier NOT NULL PRIMARY KEY,
    [CriadoEm] datetime2 NOT NULL,
    [Status] nvarchar(30) NOT NULL
);

CREATE TABLE dbo.ItensCompra_TB (
    Id int IDENTITY(1,1) NOT NULL PRIMARY KEY,
    CompraId uniqueidentifier NOT NULL,
    ObraId int NOT NULL,
    PrecoUnitario decimal(18,2) NOT NULL,

    CONSTRAINT FK_ItensCompra_Compras
        FOREIGN KEY (CompraId) REFERENCES dbo.Compras_TB(Id),

    CONSTRAINT FK_ItensCompra_Obras
        FOREIGN KEY (ObraId) REFERENCES dbo.Obras_TB(Id)
);
