CREATE TABLE [dbo].[NoneIntents] (
    [Id]                  INT            IDENTITY (1, 1) NOT NULL,
    [ConversationId]      NVARCHAR (255) NULL,
    [NoneIntentQuestion]  NVARCHAR (MAX) NULL,
    [NoneIntentTimeStamp] DATETIME       NULL,
    [UserChatHistory]     NVARCHAR (MAX) NULL,
    [UserName]            NVARCHAR (MAX) NULL,
    [SentimentLabel]      NCHAR (255)    NULL,
    [SentimentScore]      FLOAT (53)     NULL,
    CONSTRAINT [PK_NoneIntents] PRIMARY KEY CLUSTERED ([Id] ASC)
);

