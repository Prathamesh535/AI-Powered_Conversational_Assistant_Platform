CREATE TABLE [dbo].[BotCardEntityValue]
(
	[Id]         INT            IDENTITY (1, 1) NOT NULL,
	[EntityId]   INT            NOT NULL,
	[LookupId]   NVARCHAR (50)  NOT NULL,
	[LocaleCode] NVARCHAR (50)  NOT NULL,
    [Value]      NVARCHAR (MAX) NULL,
	[IsDeleted]  BIT            NOT NULL DEFAULT (0),
    [CreatedBy]  NVARCHAR (50)  NOT NULL,
    [CreatedOn]  DATETIME       NOT NULL,
    [ModifiedBy] NVARCHAR (50)  NOT NULL,
    [ModifiedOn] DATETIME       NOT NULL,
)
