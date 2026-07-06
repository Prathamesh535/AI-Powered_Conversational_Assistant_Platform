CREATE TABLE [dbo].[BotCardEntity]
(
	[Id]         INT            IDENTITY (1, 1) NOT NULL,
    [Key]        NVARCHAR (50)  NOT NULL,
    [Type]       SMALLINT       NOT NULL,
	[IsDeleted]  BIT            NOT NULL DEFAULT (0),
    [CreatedBy]  NVARCHAR (50)  NOT NULL,
    [CreatedOn]  DATETIME       NOT NULL,
    [ModifiedBy] NVARCHAR (50)  NOT NULL,
    [ModifiedOn] DATETIME       NOT NULL,
	CONSTRAINT [PK_BotCardEntity] PRIMARY KEY CLUSTERED ([Id] ASC)
)
