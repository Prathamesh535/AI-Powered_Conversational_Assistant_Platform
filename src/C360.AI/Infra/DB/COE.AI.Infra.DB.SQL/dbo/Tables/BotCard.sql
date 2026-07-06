CREATE TABLE [dbo].[BotCard] (
    [Id]          INT            IDENTITY (1, 1) NOT NULL,
    [Name]        NVARCHAR (50)  NOT NULL,
    [Description] NVARCHAR (300) NULL,
    [Template]    NVARCHAR (MAX) NULL,
    [Title]       NVARCHAR (50)  NULL,
    [Subtitle]    NVARCHAR (100) NULL,
    [Text]        NVARCHAR (MAX) NULL,
    [IsDeleted]   BIT            NOT NULL DEFAULT (0),
    [CreatedBy]   NVARCHAR (50)  NOT NULL,
    [CreatedOn]   DATETIME       NOT NULL,
    [ModifiedBy]  NVARCHAR (50)  NOT NULL,
    [ModifiedOn]  DATETIME       NOT NULL,
    CONSTRAINT [PK_Card] PRIMARY KEY CLUSTERED ([Id] ASC)
);

