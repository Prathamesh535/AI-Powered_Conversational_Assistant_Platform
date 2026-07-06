using COE.AI.Infra.Caching.Extensions;
using COE.AI.Infra.Data.Repositories;
using COE.AI.Infra.Data.SQL;
using COE.AI.Infra.Models.Azure;
using COE.AI.Services.Core.Configuration;
using COE.AI.Services.Core.Extensions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Moq;
using System;
using System.IO;

namespace COE.AI.Services.Test
{
    public class ServicesTestBase
    {
        private ServiceCollection _services;

        private ServiceProvider _serviceProvider;

        protected Mock<BotDBContext> MockDbContext;

        protected readonly string sqlConnectionString;

        protected ConfigurationService configurationService;

        public ServicesTestBase()
        {
            IConfigurationBuilder configBuilder = new ConfigurationBuilder()
                                                        .SetBasePath(Directory.GetCurrentDirectory())
                                                        .AddJsonFile("appSettings_ServicesTest.json");

            IConfiguration config = configBuilder.Build();

            this.sqlConnectionString = "<set-via-environment-or-user-secrets>";

            var redisConnectionString = "<set-via-environment-or-user-secrets>";
            _services = new ServiceCollection();

            CosmosConfig cosmosConfig = new CosmosConfig
            {
                Collection = "chat-bot-data",
                ConnectionString = "<set-via-environment-or-user-secrets>",
                Database = "chat-bot",
                NoneCollection = "chat-bot-data-none",
            };

            _services.AddSingleton(s => config);
            _services.AddSingleton(s => cosmosConfig);

            _services.AddSingleton<IConversationHistoryRepository, ConversationHistoryRepository>();

            _services.AddCacheProvider(TimeSpan.FromMinutes(30), true, redisConnectionString, "Test");

            _services.AddCoreServices(config);

            _serviceProvider = _services.BuildServiceProvider();

            this.configurationService = this.GetService<ConfigurationService>();

            this.MockDbContext = new Mock<BotDBContext>();
        }

        protected T GetService<T>()
        {
            return this._serviceProvider.GetService<T>();
        }

        protected static DbContextOptions<BotDBContext> GetOptions(string connectionString)
        {
            return SqlServerDbContextOptionsExtensions.UseSqlServer(new DbContextOptionsBuilder<BotDBContext>(), connectionString).Options;
        }
    }
}
