using COE.AI.Infra.Data.Contracts;
using COE.AI.Infra.Models.Azure;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace COE.AI.Flow.Repository.Extensions
{
    public static class ServiceRegistrationExtensions
    {
        public static IServiceCollection AddRepositories(this IServiceCollection serviceCollection)
        {
            serviceCollection.AddSingleton<IConversationFlowDefinitionRepository, ConversationFlowDefinitionRepository>();
            serviceCollection.AddSingleton<IConversationFlowRepository, ConversationFlowRepository>();
            return serviceCollection;
        }

        public static IServiceCollection AddCosmosConfig(this IServiceCollection serviceCollection, IConfiguration configuration)
        {
            CosmosConfig config = new CosmosConfig
            {
                Collection = configuration["Cosmos:Collection"],
                ConnectionString = configuration["Cosmos:ConnectionString"],
                Database = configuration["Cosmos:Database"],
                NoneCollection = configuration["Cosmos:NoneCollection"]
            };

            serviceCollection.AddSingleton(s => config);

            return serviceCollection;
        }
    }
}
