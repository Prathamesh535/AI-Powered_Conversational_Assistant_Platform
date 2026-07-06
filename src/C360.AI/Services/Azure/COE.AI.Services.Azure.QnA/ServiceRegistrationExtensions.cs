using COE.AI.Infra.Contracts.FAQ.Factories;
using COE.AI.Services.Azure.FAQ.Factories;
using COE.AI.Services.Azure.FAQ.Models;
using COE.AI.Services.Core.Configuration;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using System.Collections.Generic;

namespace COE.AI.Services.Azure.FAQ
{
    public static class ServiceRegistrationExtensions
    {
        public static IServiceCollection AddQuestionAnswering(this IServiceCollection services, IConfiguration configuration)
        {
            var config = configuration.GetSection("KnowledgeBases").Get<List<KnowledgeBaseConnection>>();
            Dictionary<string, KnowledgeBaseConnection> kbConnections = new Dictionary<string, KnowledgeBaseConnection>();
            foreach (var regionConfig in config)
            {
                kbConnections.Add(regionConfig.Locale, regionConfig);
            }

            KnowledgeBaseConfig kbconfig = new KnowledgeBaseConfig
            {
                ConnectionConfig = kbConnections
            };

            services.AddScoped<IQuestionAnsweringFactory>(sp => new QuestionAnsweringFactory(kbconfig));

            return services;
        }

        public static IServiceCollection AddFaqKnowledgeBases(this IServiceCollection services, IConfiguration configuration)
        {
            // Get the KnowledgeBases key from IConfiguration
            // Deserialize it into `KnowledgeBaseConfig` object
            // Iterate over the keys and register `QuestionAnsweringClient`-s and `QuestionAnsweringProject`-s for each location against each key

            var config = configuration.GetSection("KnowledgeBases").Get<List<KnowledgeBaseConnection>>();
            Dictionary<string, KnowledgeBaseConnection> kbConnection = new Dictionary<string, KnowledgeBaseConnection>();
            foreach (var regionConfig in config)
            {
                kbConnection.Add(regionConfig.Locale, regionConfig);
            }
            KnowledgeBaseConfig kbconfig = new KnowledgeBaseConfig
            {
                ConnectionConfig = kbConnection
            };

            services.AddSingleton(kbconfig);

            return services;
        }
    }
}
