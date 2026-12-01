-- Este script cria somente os objetos ausentes. Execute conectado ao banco GestaoDeCompraDB.

IF OBJECT_ID(N'dbo.Obras_TB', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[Obras_TB] (
        [Id] int NOT NULL,
        [Titulo] nvarchar(50) NOT NULL,
        [Imagem] nvarchar(500) NOT NULL,
        [Categoria] nvarchar(50) NOT NULL,
        [Preco] decimal(18,2) NOT NULL,
        CONSTRAINT [PK_Obras_TB] PRIMARY KEY ([Id])
    );
END;
GO

IF OBJECT_ID(N'dbo.Compras_TB', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[Compras_TB] (
        [Id] uniqueidentifier NOT NULL,
        [CriadoEm] datetime2(7) NOT NULL,
        [Status] nvarchar(30) NOT NULL,
        CONSTRAINT [PK_Compras_TB] PRIMARY KEY ([Id])
    );
END;
GO

IF OBJECT_ID(N'dbo.ItensCompra_TB', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[ItensCompra_TB] (
        [Id] int IDENTITY(1,1) NOT NULL,
        [CompraId] uniqueidentifier NOT NULL,
        [ObraId] int NOT NULL,
        [PrecoUnitario] decimal(18,2) NOT NULL,
        CONSTRAINT [PK_ItensCompra_TB] PRIMARY KEY ([Id])
    );
END;
GO

IF NOT EXISTS (
    SELECT 1
    FROM sys.foreign_keys
    WHERE [name] = N'FK_ItensCompra_Compras'
      AND [parent_object_id] = OBJECT_ID(N'dbo.ItensCompra_TB')
)
BEGIN
    ALTER TABLE [dbo].[ItensCompra_TB]
    ADD CONSTRAINT [FK_ItensCompra_Compras]
        FOREIGN KEY ([CompraId]) REFERENCES [dbo].[Compras_TB] ([Id])
        ON DELETE CASCADE ON UPDATE CASCADE;
END;
GO

IF NOT EXISTS (
    SELECT 1
    FROM sys.foreign_keys
    WHERE [name] = N'FK_ItensCompra_Obras'
      AND [parent_object_id] = OBJECT_ID(N'dbo.ItensCompra_TB')
)
BEGIN
    ALTER TABLE [dbo].[ItensCompra_TB]
    ADD CONSTRAINT [FK_ItensCompra_Obras]
        FOREIGN KEY ([ObraId]) REFERENCES [dbo].[Obras_TB] ([Id])
        ON DELETE CASCADE ON UPDATE CASCADE;
END;
GO
