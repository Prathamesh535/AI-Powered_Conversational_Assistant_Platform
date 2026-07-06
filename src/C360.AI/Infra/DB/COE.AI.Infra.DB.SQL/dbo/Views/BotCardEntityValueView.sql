CREATE VIEW [dbo].[BotCardEntityValueView] AS
SELECT ROW_NUMBER() OVER(ORDER BY EV.[LookupId] ASC) AS Id
      ,E.[Key]
      ,E.[Type]
      ,EV.[LookupId]
	  ,EV.[LocaleCode]
	  ,EV.[Value]
      ,E.[IsDeleted]
      ,E.[CreatedBy]
      ,E.[CreatedOn]
      ,E.[ModifiedBy]
      ,E.[ModifiedOn]
  FROM [dbo].[BotCardEntity] AS E
  LEFT JOIN [dbo].[BotCardEntityValue] AS EV ON E.Id = EV.EntityId