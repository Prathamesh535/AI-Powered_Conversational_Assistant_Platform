using COE.AI.Common.Models;
using COE.AI.Flow.Data.Static.Cards;
using COE.AI.Infra.Data.SQL;
using COE.AI.Infra.Models.Core;
using COE.AI.Infra.Models.Core.Cards;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;
using System;
using System.Linq;
using System.Transactions;

namespace COE.AI.Patcher.Patches.Cards
{
    public class CardDataPatch : Patch
    {
        [Patch("CreateCardDataPatch", Message = "Create new card data")]
        public void CreateCardData()
        {
            var cards = CardsStaticDataProvider.GetStaticCardData();
            var actions = CardsStaticDataProvider.GetBotCardActions();
            var entities = CardsStaticDataProvider.GetBotCardEntities();
            var responses = CardsStaticDataProvider.GetBotResponses();

            // Dev Connection String
            var connectionString = "<set-via-environment-or-user-secrets>";
             
            // UAT Connection String
            //var connectionString = "<set-via-environment-or-user-secrets>";
            
            // Prod Connection String
            //var connectionString = "<set-via-environment-or-user-secrets>";

            using (TransactionScope scope = new TransactionScope())
            {
                var dbContext = new BotDBContext(GetOptions(connectionString), true);

                try
                {
                    var botCards = cards.Select(c => new BotCard
                    {
                        Name = c.Name,
                        Description = c.Description,
                        Subtitle = c.Subtitle,
                        Template = JsonConvert.SerializeObject(JsonConvert.DeserializeObject<object>(c.Template)),
                        Text = c.Text,
                        Title = c.Title,
                        CreatedOn = DateTime.UtcNow,
                        ModifiedOn = DateTime.UtcNow,
                        CreatedBy = "System",
                        ModifiedBy = "System",
                    });

                    Console.WriteLine("Adding cards...");
                    dbContext.BotCard.AddRange(botCards);

                    var botResponses = responses.Select(c => new BotResponse
                    {
                        Id = c.Id,
                        Key = c.Key,
                        Message = c.Message,
                        Language = c.Language,                          
                    });
                    Console.WriteLine("Adding responses...");
                    dbContext.BotResponses.AddRange(botResponses);


                    var botCardActions = actions.Select(c => new BotCardAction
                    {
                        Title = c.Title,
                        Text = c.Text,
                        DisplayText = c.DisplayText,
                        ImageUrl = c.ImageUrl,
                        LocaleCode = c.LocaleCode,
                        LookupId = c.LookupId,
                        Type = c.Type,
                        Value = c.Value,
                        CreatedOn = DateTime.UtcNow,
                        ModifiedOn = DateTime.UtcNow,
                        CreatedBy = "System",
                        ModifiedBy = "System",
                    });

                    Console.WriteLine("Adding card actions...");
                    dbContext.BotCardAction.AddRange(botCardActions);

                    var uniqueEntities = entities.GroupBy(e => e.Key).ToList();

                    var botCardEntities = uniqueEntities.Select(e => new BotCardEntity
                    {
                        Key = e.Key,
                        Type = (short)CardEntityType.Predefined,
                        CreatedOn = DateTime.UtcNow,
                        ModifiedOn = DateTime.UtcNow,
                        CreatedBy = "System",
                        ModifiedBy = "System",
                    });

                    foreach (var entity in botCardEntities)
                    {
                        // Insert BotCardEntity and get the key.
                        Console.WriteLine($"Adding entity key '{entity.Key}'...");
                        dbContext.BotCardEntity.Add(entity);
                        dbContext.SaveChanges();

                        var entityValues = entities.Where(e => e.Key == entity.Key).Select(e => new BotCardEntityValue
                        {
                            EntityId = entity.Id, // entity.Id is set by the dbContext.Add
                            LocaleCode = e.LocaleCode,
                            LookupId = e.LookupId,
                            Value = JsonConvert.SerializeObject(e.Value ?? string.Empty)?.Trim('"'),
                            CreatedOn = DateTime.UtcNow,
                            ModifiedOn = DateTime.UtcNow,
                            CreatedBy = "System",
                            ModifiedBy = "System",
                        });

                        Console.WriteLine($"Adding entity values for key '{entity.Key}'...");
                        dbContext.BotCardEntityValue.AddRange(entityValues);
                    }

                    Console.WriteLine("Saving changes to the DB...\n");
                    dbContext.SaveChanges();
                }
                catch (Exception e)
                {
                    Console.WriteLine("An exception has occurred, aborting the operation and reverting the transaction!\n");
                    dbContext.Dispose();
                    throw e;
                }
                finally
                {
                    Console.WriteLine("Successfully updated the patch!");
                    scope.Complete();
                }
            }
        }

        private static DbContextOptions<BotDBContext> GetOptions(string connectionString)
        {
            return SqlServerDbContextOptionsExtensions.UseSqlServer(new DbContextOptionsBuilder<BotDBContext>(), connectionString).Options;
        }
    }
}
