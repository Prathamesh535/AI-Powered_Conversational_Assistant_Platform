using COE.AI.Flow.Data.Static.ConversationFlow;
using COE.AI.Flow.Repository;
using COE.AI.Infra.Models.Azure;
using System;
using System.Collections.Generic;

namespace COE.AI.Patcher.Patches.ConversationFlowDefinition
{
    public class ConversationFlowDefinitionPatch : Patch
    {
        [Patch("CreateConversationFlowDefinition", Message = "Create a new Conversation Flow Definition")]
        public void CreateConversationFlowDefinition()
        {
            // Dev connection
            var cosmosConfig = new CosmosConfig
            {
                ConnectionString = "<set-via-environment-or-user-secrets>",
                Database = "chat-bot",
                Collection = "chat-bot-data",
            };

            // UAT connection
            //var cosmosConfig = new CosmosConfig
            //{
            //    ConnectionString = "<set-via-environment-or-user-secrets>",
            //    Database = "c360-bot-uat",
            //    Collection = "chat-history-new",
            //};

            // Prod connection
            //var cosmosConfig = new CosmosConfig
            //{
            //    ConnectionString = "",
            //    Database = "",
            //    Collection = "",
            //};

            var definitions = ConversationFlowStaticDataProvider.CreateStaticConversationFlowDefinitions();

            Dictionary<string, string> ids = new Dictionary<string, string>
            {
                { "ConversationFlowDefinition-1", "" },
                { "ConversationFlowDefinition-DueDate", "" },
            }; // Add the IDs of the item from the respective DB here to Replace instead of Add.

            foreach (var definition in definitions)
            {
                definition.DataSchema = ConversationFlowStaticDataProvider.CreateStaticDataSchema(definition.Id);

                Console.WriteLine("Fetched the static data successfully\n\n");


                Console.WriteLine("----------------------------------------------------------------------------");
                Console.WriteLine("Creating CosmosDB repository\n");
                var repository = new ConversationFlowDefinitionRepository(cosmosConfig);
                Console.WriteLine("Created CosmosDB repository successfully!\n");

                Console.WriteLine("Adding the conversation flow to the DB\n");
                try
                {
                    var id = ids[definition.Id];
                    var existingDefinition = repository.GetByIdAsync(id).GetAwaiter().GetResult();
                    if (existingDefinition != null && !string.IsNullOrEmpty(existingDefinition.Id))
                    {
                        definition.Id = existingDefinition.Id;
                        var result = repository.ReplaceAsync(definition).GetAwaiter().GetResult();
                        Console.WriteLine($"New conversation flow definition with ID {result.Id} has been replaced successfully!\n");
                    }
                    else
                    {
                        definition.Id = null;
                        var result = repository.AddAsync(definition).GetAwaiter().GetResult();
                        Console.WriteLine($"New conversation flow definition with ID {result.Id} has been created successfully!\n");
                    }
                }
                catch (Exception e)
                {
                    Console.WriteLine(e.ToString());
                    Console.WriteLine($"An error occurred while adding a new conversation flow definition: {e.Message}");
                }
            }

            Console.WriteLine("----------------------------------------------------------------------------");
            Console.WriteLine("\n\n");
        }
    }
}
