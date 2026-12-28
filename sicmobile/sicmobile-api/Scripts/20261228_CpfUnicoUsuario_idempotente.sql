-- Se algo falhar (ex.: CPF repetido em Usuarios), desfaz tudo em vez de registrar a migration pela metade.
SET XACT_ABORT ON;
GO

IF OBJECT_ID(N'[__EFMigrationsHistory]') IS NULL
BEGIN
    CREATE TABLE [__EFMigrationsHistory] (
        [MigrationId] nvarchar(150) NOT NULL,
        [ProductVersion] nvarchar(32) NOT NULL,
        CONSTRAINT [PK___EFMigrationsHistory] PRIMARY KEY ([MigrationId])
    );
END;
GO

BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261208214047_Inicial'
)
BEGIN
    CREATE TABLE [Entidades] (
        [Id] uniqueidentifier NOT NULL,
        [Cnpj] nvarchar(max) NOT NULL,
        [RazaoSocial] nvarchar(max) NOT NULL,
        [Sigla] nvarchar(max) NULL,
        [Email] nvarchar(max) NULL,
        [Telefone] nvarchar(max) NULL,
        [DtCriacao] datetime2 NOT NULL,
        [DtAtualizacao] datetime2 NULL,
        [Ativo] bit NOT NULL,
        CONSTRAINT [PK_Entidades] PRIMARY KEY ([Id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261208214047_Inicial'
)
BEGIN
    CREATE TABLE [RespostasVistoria] (
        [Id] uniqueidentifier NOT NULL,
        [ItemChecklistId] uniqueidentifier NOT NULL,
        [UsuarioId] uniqueidentifier NOT NULL,
        [ClientId] uniqueidentifier NOT NULL,
        [Valor] int NOT NULL,
        [Constatacao] nvarchar(max) NULL,
        [Observacao] nvarchar(max) NULL,
        [DtRespostaUtc] datetime2 NOT NULL,
        [DtCriacao] datetime2 NOT NULL,
        [DtAtualizacao] datetime2 NULL,
        [Ativo] bit NOT NULL,
        CONSTRAINT [PK_RespostasVistoria] PRIMARY KEY ([Id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261208214047_Inicial'
)
BEGIN
    CREATE TABLE [Usuarios] (
        [Id] uniqueidentifier NOT NULL,
        [Cpf] nvarchar(max) NOT NULL,
        [GovBrSub] nvarchar(max) NOT NULL,
        [Nome] nvarchar(max) NOT NULL,
        [Email] nvarchar(max) NOT NULL,
        [Telefone] nvarchar(max) NULL,
        [Perfil] int NOT NULL,
        [DtCriacao] datetime2 NOT NULL,
        [DtAtualizacao] datetime2 NULL,
        [Ativo] bit NOT NULL,
        CONSTRAINT [PK_Usuarios] PRIMARY KEY ([Id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261208214047_Inicial'
)
BEGIN
    CREATE TABLE [Projetos] (
        [Id] uniqueidentifier NOT NULL,
        [EntidadeId] uniqueidentifier NOT NULL,
        [NumeroProcesso] nvarchar(max) NOT NULL,
        [Objeto] nvarchar(max) NOT NULL,
        [Status] int NOT NULL,
        [DtPrevistaInicio] datetime2 NULL,
        [DtPrevistaFim] datetime2 NULL,
        [DtCriacao] datetime2 NOT NULL,
        [DtAtualizacao] datetime2 NULL,
        [Ativo] bit NOT NULL,
        CONSTRAINT [PK_Projetos] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_Projetos_Entidades_EntidadeId] FOREIGN KEY ([EntidadeId]) REFERENCES [Entidades] ([Id]) ON DELETE CASCADE
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261208214047_Inicial'
)
BEGIN
    CREATE TABLE [FotosEvidencia] (
        [Id] uniqueidentifier NOT NULL,
        [RespostaVistoriaId] uniqueidentifier NOT NULL,
        [ClientId] uniqueidentifier NOT NULL,
        [CaminhoArquivo] nvarchar(max) NOT NULL,
        [Latitude] float NOT NULL,
        [Longitude] float NOT NULL,
        [DtHoraUtc] datetime2 NOT NULL,
        [HashSha256] nvarchar(max) NOT NULL,
        [DistanciaInstalacaoMetros] float NULL,
        [DtCriacao] datetime2 NOT NULL,
        [DtAtualizacao] datetime2 NULL,
        [Ativo] bit NOT NULL,
        CONSTRAINT [PK_FotosEvidencia] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_FotosEvidencia_RespostasVistoria_RespostaVistoriaId] FOREIGN KEY ([RespostaVistoriaId]) REFERENCES [RespostasVistoria] ([Id]) ON DELETE CASCADE
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261208214047_Inicial'
)
BEGIN
    CREATE TABLE [VinculosEntidadeUsuario] (
        [Id] uniqueidentifier NOT NULL,
        [EntidadeId] uniqueidentifier NOT NULL,
        [UsuarioId] uniqueidentifier NOT NULL,
        [DtCriacao] datetime2 NOT NULL,
        [DtAtualizacao] datetime2 NULL,
        [Ativo] bit NOT NULL,
        CONSTRAINT [PK_VinculosEntidadeUsuario] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_VinculosEntidadeUsuario_Entidades_EntidadeId] FOREIGN KEY ([EntidadeId]) REFERENCES [Entidades] ([Id]) ON DELETE CASCADE,
        CONSTRAINT [FK_VinculosEntidadeUsuario_Usuarios_UsuarioId] FOREIGN KEY ([UsuarioId]) REFERENCES [Usuarios] ([Id]) ON DELETE CASCADE
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261208214047_Inicial'
)
BEGIN
    CREATE TABLE [Checklists] (
        [Id] uniqueidentifier NOT NULL,
        [ProjetoId] uniqueidentifier NOT NULL,
        [Codigo] nvarchar(max) NOT NULL,
        [DtGeracao] datetime2 NOT NULL,
        [DtCriacao] datetime2 NOT NULL,
        [DtAtualizacao] datetime2 NULL,
        [Ativo] bit NOT NULL,
        CONSTRAINT [PK_Checklists] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_Checklists_Projetos_ProjetoId] FOREIGN KEY ([ProjetoId]) REFERENCES [Projetos] ([Id]) ON DELETE CASCADE
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261208214047_Inicial'
)
BEGIN
    CREATE TABLE [Instalacoes] (
        [Id] uniqueidentifier NOT NULL,
        [ProjetoId] uniqueidentifier NOT NULL,
        [Nome] nvarchar(max) NOT NULL,
        [TipoSistema] nvarchar(max) NOT NULL,
        [Latitude] float NULL,
        [Longitude] float NULL,
        [DtCriacao] datetime2 NOT NULL,
        [DtAtualizacao] datetime2 NULL,
        [Ativo] bit NOT NULL,
        CONSTRAINT [PK_Instalacoes] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_Instalacoes_Projetos_ProjetoId] FOREIGN KEY ([ProjetoId]) REFERENCES [Projetos] ([Id]) ON DELETE CASCADE
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261208214047_Inicial'
)
BEGIN
    CREATE TABLE [ItensChecklist] (
        [Id] uniqueidentifier NOT NULL,
        [ChecklistId] uniqueidentifier NOT NULL,
        [Grupo] int NOT NULL,
        [Pergunta] nvarchar(max) NOT NULL,
        [Ordem] int NOT NULL,
        [DtCriacao] datetime2 NOT NULL,
        [DtAtualizacao] datetime2 NULL,
        [Ativo] bit NOT NULL,
        CONSTRAINT [PK_ItensChecklist] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_ItensChecklist_Checklists_ChecklistId] FOREIGN KEY ([ChecklistId]) REFERENCES [Checklists] ([Id]) ON DELETE CASCADE
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261208214047_Inicial'
)
BEGIN
    CREATE INDEX [IX_Checklists_ProjetoId] ON [Checklists] ([ProjetoId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261208214047_Inicial'
)
BEGIN
    CREATE INDEX [IX_FotosEvidencia_RespostaVistoriaId] ON [FotosEvidencia] ([RespostaVistoriaId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261208214047_Inicial'
)
BEGIN
    CREATE INDEX [IX_Instalacoes_ProjetoId] ON [Instalacoes] ([ProjetoId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261208214047_Inicial'
)
BEGIN
    CREATE INDEX [IX_ItensChecklist_ChecklistId] ON [ItensChecklist] ([ChecklistId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261208214047_Inicial'
)
BEGIN
    CREATE INDEX [IX_Projetos_EntidadeId] ON [Projetos] ([EntidadeId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261208214047_Inicial'
)
BEGIN
    CREATE INDEX [IX_VinculosEntidadeUsuario_EntidadeId] ON [VinculosEntidadeUsuario] ([EntidadeId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261208214047_Inicial'
)
BEGIN
    CREATE INDEX [IX_VinculosEntidadeUsuario_UsuarioId] ON [VinculosEntidadeUsuario] ([UsuarioId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261208214047_Inicial'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261208214047_Inicial', N'10.0.14');
END;

COMMIT;
GO

BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261221175327_AdicionaVistoria'
)
BEGIN
    ALTER TABLE [RespostasVistoria] ADD [VistoriaId] uniqueidentifier NOT NULL DEFAULT '00000000-0000-0000-0000-000000000000';
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261221175327_AdicionaVistoria'
)
BEGIN
    CREATE TABLE [Vistorias] (
        [Id] uniqueidentifier NOT NULL,
        [ProjetoId] uniqueidentifier NOT NULL,
        [InstalacaoId] uniqueidentifier NULL,
        [ChecklistId] uniqueidentifier NOT NULL,
        [VistoriadorId] uniqueidentifier NOT NULL,
        [ClientId] uniqueidentifier NOT NULL,
        [Status] int NOT NULL,
        [DtInicioUtc] datetime2 NOT NULL,
        [DtConclusaoUtc] datetime2 NULL,
        [Observacao] nvarchar(2000) NULL,
        [DtCriacao] datetime2 NOT NULL,
        [DtAtualizacao] datetime2 NULL,
        [Ativo] bit NOT NULL,
        CONSTRAINT [PK_Vistorias] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_Vistorias_Checklists_ChecklistId] FOREIGN KEY ([ChecklistId]) REFERENCES [Checklists] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_Vistorias_Instalacoes_InstalacaoId] FOREIGN KEY ([InstalacaoId]) REFERENCES [Instalacoes] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_Vistorias_Projetos_ProjetoId] FOREIGN KEY ([ProjetoId]) REFERENCES [Projetos] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_Vistorias_Usuarios_VistoriadorId] FOREIGN KEY ([VistoriadorId]) REFERENCES [Usuarios] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261221175327_AdicionaVistoria'
)
BEGIN
    CREATE UNIQUE INDEX [IX_RespostasVistoria_ClientId] ON [RespostasVistoria] ([ClientId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261221175327_AdicionaVistoria'
)
BEGIN
    CREATE INDEX [IX_RespostasVistoria_ItemChecklistId] ON [RespostasVistoria] ([ItemChecklistId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261221175327_AdicionaVistoria'
)
BEGIN
    CREATE INDEX [IX_RespostasVistoria_UsuarioId] ON [RespostasVistoria] ([UsuarioId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261221175327_AdicionaVistoria'
)
BEGIN
    CREATE INDEX [IX_RespostasVistoria_VistoriaId_ItemChecklistId] ON [RespostasVistoria] ([VistoriaId], [ItemChecklistId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261221175327_AdicionaVistoria'
)
BEGIN
    CREATE INDEX [IX_Vistorias_ChecklistId] ON [Vistorias] ([ChecklistId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261221175327_AdicionaVistoria'
)
BEGIN
    CREATE UNIQUE INDEX [IX_Vistorias_ClientId] ON [Vistorias] ([ClientId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261221175327_AdicionaVistoria'
)
BEGIN
    CREATE INDEX [IX_Vistorias_InstalacaoId] ON [Vistorias] ([InstalacaoId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261221175327_AdicionaVistoria'
)
BEGIN
    CREATE INDEX [IX_Vistorias_ProjetoId_Status] ON [Vistorias] ([ProjetoId], [Status]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261221175327_AdicionaVistoria'
)
BEGIN
    CREATE INDEX [IX_Vistorias_VistoriadorId] ON [Vistorias] ([VistoriadorId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261221175327_AdicionaVistoria'
)
BEGIN
    ALTER TABLE [RespostasVistoria] ADD CONSTRAINT [FK_RespostasVistoria_ItensChecklist_ItemChecklistId] FOREIGN KEY ([ItemChecklistId]) REFERENCES [ItensChecklist] ([Id]) ON DELETE NO ACTION;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261221175327_AdicionaVistoria'
)
BEGIN
    ALTER TABLE [RespostasVistoria] ADD CONSTRAINT [FK_RespostasVistoria_Usuarios_UsuarioId] FOREIGN KEY ([UsuarioId]) REFERENCES [Usuarios] ([Id]) ON DELETE NO ACTION;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261221175327_AdicionaVistoria'
)
BEGIN
    ALTER TABLE [RespostasVistoria] ADD CONSTRAINT [FK_RespostasVistoria_Vistorias_VistoriaId] FOREIGN KEY ([VistoriaId]) REFERENCES [Vistorias] ([Id]) ON DELETE CASCADE;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261221175327_AdicionaVistoria'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261221175327_AdicionaVistoria', N'10.0.14');
END;

COMMIT;
GO

BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261221182556_RespostaUnicaPorItem'
)
BEGIN
    DROP INDEX [IX_RespostasVistoria_VistoriaId_ItemChecklistId] ON [RespostasVistoria];
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261221182556_RespostaUnicaPorItem'
)
BEGIN
    CREATE UNIQUE INDEX [IX_RespostasVistoria_VistoriaId_ItemChecklistId] ON [RespostasVistoria] ([VistoriaId], [ItemChecklistId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261221182556_RespostaUnicaPorItem'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261221182556_RespostaUnicaPorItem', N'10.0.14');
END;

COMMIT;
GO

BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261222013444_AjustaFluxoChecklistV4'
)
BEGIN
    ALTER TABLE [Projetos] DROP CONSTRAINT [FK_Projetos_Entidades_EntidadeId];
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261222013444_AjustaFluxoChecklistV4'
)
BEGIN
    DROP INDEX [IX_RespostasVistoria_VistoriaId_ItemChecklistId] ON [RespostasVistoria];
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261222013444_AjustaFluxoChecklistV4'
)
BEGIN
    CREATE SEQUENCE [SeqNumeroSicmobile] AS int START WITH 1 INCREMENT BY 1 NO CYCLE;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261222013444_AjustaFluxoChecklistV4'
)
BEGIN
    EXEC(N'ALTER SEQUENCE [SeqNumeroSicmobile] NO CACHE');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261222013444_AjustaFluxoChecklistV4'
)
BEGIN
    DECLARE @var nvarchar(max);
    SELECT @var = QUOTENAME([d].[name])
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[RespostasVistoria]') AND [c].[name] = N'VistoriaId');
    IF @var IS NOT NULL EXEC(N'ALTER TABLE [RespostasVistoria] DROP CONSTRAINT ' + @var + ';');
    ALTER TABLE [RespostasVistoria] ALTER COLUMN [VistoriaId] uniqueidentifier NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261222013444_AjustaFluxoChecklistV4'
)
BEGIN
    DECLARE @var1 nvarchar(max);
    SELECT @var1 = QUOTENAME([d].[name])
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[RespostasVistoria]') AND [c].[name] = N'Valor');
    IF @var1 IS NOT NULL EXEC(N'ALTER TABLE [RespostasVistoria] DROP CONSTRAINT ' + @var1 + ';');
    ALTER TABLE [RespostasVistoria] ALTER COLUMN [Valor] int NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261222013444_AjustaFluxoChecklistV4'
)
BEGIN
    ALTER TABLE [RespostasVistoria] ADD [Justificativa] nvarchar(2000) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261222013444_AjustaFluxoChecklistV4'
)
BEGIN
    ALTER TABLE [RespostasVistoria] ADD [MotivoReprovacao] nvarchar(1000) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261222013444_AjustaFluxoChecklistV4'
)
BEGIN
    ALTER TABLE [RespostasVistoria] ADD [Resultado] int NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261222013444_AjustaFluxoChecklistV4'
)
BEGIN
    DECLARE @var2 nvarchar(max);
    SELECT @var2 = QUOTENAME([d].[name])
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[Projetos]') AND [c].[name] = N'EntidadeId');
    IF @var2 IS NOT NULL EXEC(N'ALTER TABLE [Projetos] DROP CONSTRAINT ' + @var2 + ';');
    ALTER TABLE [Projetos] ALTER COLUMN [EntidadeId] uniqueidentifier NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261222013444_AjustaFluxoChecklistV4'
)
BEGIN
    ALTER TABLE [Projetos] ADD [NumeroSicmobile] int NOT NULL DEFAULT (NEXT VALUE FOR [SeqNumeroSicmobile]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261222013444_AjustaFluxoChecklistV4'
)
BEGIN
    ALTER TABLE [ItensChecklist] ADD [DtValidacaoUtc] datetime2 NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261222013444_AjustaFluxoChecklistV4'
)
BEGIN
    ALTER TABLE [ItensChecklist] ADD [MotivoReprovacao] nvarchar(1000) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261222013444_AjustaFluxoChecklistV4'
)
BEGIN
    ALTER TABLE [ItensChecklist] ADD [Situacao] int NOT NULL DEFAULT 1;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261222013444_AjustaFluxoChecklistV4'
)
BEGIN
    ALTER TABLE [ItensChecklist] ADD [Versao] rowversion NOT NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261222013444_AjustaFluxoChecklistV4'
)
BEGIN
    ALTER TABLE [Checklists] ADD [CriadoPorId] uniqueidentifier NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261222013444_AjustaFluxoChecklistV4'
)
BEGIN
    ALTER TABLE [Checklists] ADD [DataEntrega] date NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261222013444_AjustaFluxoChecklistV4'
)
BEGIN
    ALTER TABLE [Checklists] ADD [DtValidacaoFinalUtc] datetime2 NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261222013444_AjustaFluxoChecklistV4'
)
BEGIN
    ALTER TABLE [Checklists] ADD [Nome] nvarchar(200) NOT NULL DEFAULT N'';
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261222013444_AjustaFluxoChecklistV4'
)
BEGIN
    ALTER TABLE [Checklists] ADD [Situacao] int NOT NULL DEFAULT 1;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261222013444_AjustaFluxoChecklistV4'
)
BEGIN
    ALTER TABLE [Checklists] ADD [Versao] rowversion NOT NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261222013444_AjustaFluxoChecklistV4'
)
BEGIN
    EXEC(N'UPDATE [Checklists] SET [Nome] = LEFT([Codigo], 200)');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261222013444_AjustaFluxoChecklistV4'
)
BEGIN
    CREATE TABLE [ChecklistExecutores] (
        [Id] uniqueidentifier NOT NULL,
        [ChecklistId] uniqueidentifier NOT NULL,
        [UsuarioId] uniqueidentifier NOT NULL,
        [DtCriacao] datetime2 NOT NULL,
        [DtAtualizacao] datetime2 NULL,
        [Ativo] bit NOT NULL,
        CONSTRAINT [PK_ChecklistExecutores] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_ChecklistExecutores_Checklists_ChecklistId] FOREIGN KEY ([ChecklistId]) REFERENCES [Checklists] ([Id]) ON DELETE CASCADE,
        CONSTRAINT [FK_ChecklistExecutores_Usuarios_UsuarioId] FOREIGN KEY ([UsuarioId]) REFERENCES [Usuarios] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261222013444_AjustaFluxoChecklistV4'
)
BEGIN
    EXEC(N'CREATE UNIQUE INDEX [IX_RespostasVistoria_VistoriaId_ItemChecklistId] ON [RespostasVistoria] ([VistoriaId], [ItemChecklistId]) WHERE [VistoriaId] IS NOT NULL');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261222013444_AjustaFluxoChecklistV4'
)
BEGIN
    CREATE UNIQUE INDEX [IX_Projetos_NumeroSicmobile] ON [Projetos] ([NumeroSicmobile]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261222013444_AjustaFluxoChecklistV4'
)
BEGIN
    CREATE INDEX [IX_Checklists_CriadoPorId] ON [Checklists] ([CriadoPorId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261222013444_AjustaFluxoChecklistV4'
)
BEGIN
    CREATE UNIQUE INDEX [IX_ChecklistExecutores_ChecklistId_UsuarioId] ON [ChecklistExecutores] ([ChecklistId], [UsuarioId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261222013444_AjustaFluxoChecklistV4'
)
BEGIN
    CREATE INDEX [IX_ChecklistExecutores_UsuarioId] ON [ChecklistExecutores] ([UsuarioId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261222013444_AjustaFluxoChecklistV4'
)
BEGIN
    ALTER TABLE [Checklists] ADD CONSTRAINT [FK_Checklists_Usuarios_CriadoPorId] FOREIGN KEY ([CriadoPorId]) REFERENCES [Usuarios] ([Id]) ON DELETE NO ACTION;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261222013444_AjustaFluxoChecklistV4'
)
BEGIN
    ALTER TABLE [Projetos] ADD CONSTRAINT [FK_Projetos_Entidades_EntidadeId] FOREIGN KEY ([EntidadeId]) REFERENCES [Entidades] ([Id]) ON DELETE NO ACTION;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261222013444_AjustaFluxoChecklistV4'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261222013444_AjustaFluxoChecklistV4', N'10.0.14');
END;

COMMIT;
GO

BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261222013712_RemoveEntidades'
)
BEGIN
    ALTER TABLE [Projetos] DROP CONSTRAINT [FK_Projetos_Entidades_EntidadeId];
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261222013712_RemoveEntidades'
)
BEGIN
    DROP TABLE [VinculosEntidadeUsuario];
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261222013712_RemoveEntidades'
)
BEGIN
    DROP TABLE [Entidades];
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261222013712_RemoveEntidades'
)
BEGIN
    DROP INDEX [IX_Projetos_EntidadeId] ON [Projetos];
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261222013712_RemoveEntidades'
)
BEGIN
    DECLARE @var3 nvarchar(max);
    SELECT @var3 = QUOTENAME([d].[name])
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[Projetos]') AND [c].[name] = N'EntidadeId');
    IF @var3 IS NOT NULL EXEC(N'ALTER TABLE [Projetos] DROP CONSTRAINT ' + @var3 + ';');
    ALTER TABLE [Projetos] DROP COLUMN [EntidadeId];
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261222013712_RemoveEntidades'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261222013712_RemoveEntidades', N'10.0.14');
END;

COMMIT;
GO

BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261228202806_CpfUnicoUsuario'
)
BEGIN
    DECLARE @var4 nvarchar(max);
    SELECT @var4 = QUOTENAME([d].[name])
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[Usuarios]') AND [c].[name] = N'Cpf');
    IF @var4 IS NOT NULL EXEC(N'ALTER TABLE [Usuarios] DROP CONSTRAINT ' + @var4 + ';');
    ALTER TABLE [Usuarios] ALTER COLUMN [Cpf] varchar(11) NOT NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261228202806_CpfUnicoUsuario'
)
BEGIN
    CREATE UNIQUE INDEX [IX_Usuarios_Cpf] ON [Usuarios] ([Cpf]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261228202806_CpfUnicoUsuario'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261228202806_CpfUnicoUsuario', N'10.0.14');
END;

COMMIT;
GO

