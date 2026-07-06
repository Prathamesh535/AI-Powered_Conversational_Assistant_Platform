CREATE TABLE [dbo].[Intent] (
    [Id]                           NVARCHAR (50) NOT NULL,
    [Key]                          NVARCHAR (50) NOT NULL,
    [ConversationFlowDefinitionId] NVARCHAR (50) NOT NULL,
    [StepDefinitionId]             NVARCHAR (50) NOT NULL
);

