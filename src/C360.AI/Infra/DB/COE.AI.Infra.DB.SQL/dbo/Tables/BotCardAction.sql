CREATE TABLE [dbo].[BotCardAction] (
    [Id]          INT            IDENTITY (1, 1) NOT NULL,
	[LookupId]    NVARCHAR (50)  NOT NULL,
    [Type]        NVARCHAR (50)  NULL,
    [Title]       NVARCHAR (50)  NULL,
    [ImageUrl]    NVARCHAR (MAX) NULL,
    [Text]        NVARCHAR (MAX) NULL,
    [DisplayText] NVARCHAR (MAX) NULL,
    [Value]       NVARCHAR (MAX) NULL,
    [LocaleCode]  NVARCHAR (50)  NOT NULL,
    [IsDeleted]   BIT            NOT NULL DEFAULT (0),
    [CreatedBy]   NVARCHAR (50)  NOT NULL,
    [CreatedOn]   DATETIME       NOT NULL,
    [ModifiedBy]  NVARCHAR (50)  NOT NULL,
    [ModifiedOn]  DATETIME       NOT NULL,
    CONSTRAINT [PK_CardAction] PRIMARY KEY CLUSTERED ([Id] ASC)
);

