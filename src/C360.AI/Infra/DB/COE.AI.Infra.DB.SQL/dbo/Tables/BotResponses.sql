CREATE TABLE [dbo].[BotResponses] (
    [Id]       INT            IDENTITY (1, 1) NOT NULL,
    [Key]      NVARCHAR (MAX) NULL,
    [Message]  NVARCHAR (MAX) NULL,
    [Language] VARCHAR (255)  NULL,
    CONSTRAINT [PK_BotResponses] PRIMARY KEY CLUSTERED ([Id] ASC)
);

