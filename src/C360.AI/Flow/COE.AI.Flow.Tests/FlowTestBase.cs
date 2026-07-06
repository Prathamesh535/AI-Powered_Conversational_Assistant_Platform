using Azure.Storage.Blobs;
using C360.AI.Bot.Core;
using C360.AI.Bot.Models;
using COE.AI.Flow.Contracts.Conversation;
using COE.AI.Flow.Contracts.Fields;
using COE.AI.Flow.Contracts.Steps;
using COE.AI.Flow.Conversation;
using COE.AI.Flow.Core.Conversation;
using COE.AI.Flow.Core.Fields;
using COE.AI.Flow.Core.Intents;
using COE.AI.Flow.Core.Steps;
using COE.AI.Flow.Models;
using COE.AI.Flow.Repository.Extensions;
using COE.AI.Flow.Steps.ApiRequest.Extensions;
using COE.AI.Flow.Steps.Core;
using COE.AI.Flow.Steps.Core.Contracts;
using COE.AI.Flow.Steps.FileUpload.Extensions;
using COE.AI.Flow.Steps.TemplateGeneration.Extensions;
using COE.AI.Flow.Tests.Fields;
using COE.AI.Flow.Tests.Providers;
using COE.AI.Infra.Caching.Extensions;
using COE.AI.Infra.Contracts.Blob;
using COE.AI.Infra.Contracts.Caching;
using COE.AI.Infra.Core.Persistence.Blob;
using COE.AI.Infra.Data.Contracts;
using COE.AI.Infra.Data.SQL;
using COE.AI.Services.Core.Configuration;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Moq;
using System;
using System.IO;

namespace COE.AI.Flow.Tests
{
    public class FlowTestBase
    {
        public IFieldsResolver FieldsResolverService { get; set; }

        public IConversationFlowManager ConversationFlowExecutor { get; set; }

        public IStepExecutor StepExecutor { get; set; }

        public IConfiguration Configuration { get; set; }

        public ConversationFlow ConversationFlow { get; set; }

        public string ConversationId { get { return Guid.NewGuid().ToString(); } }

        public InitialData InitialData { get; set; }

        private ServiceCollection _services;

        private ServiceProvider _serviceProvider;

        public FlowTestBase()
        {
            IConfigurationBuilder configBuilder = new ConfigurationBuilder()
                                                        .SetBasePath(Directory.GetCurrentDirectory())
                                                        .AddJsonFile("appsettings.json");
            IConfiguration config = configBuilder.Build();

            this.Configuration = config;

            _services = new ServiceCollection();
            _services.AddScoped<IFieldsResolver, FieldsResolver>();
            _services.AddScoped<IMappingService, MappingService>();
            _services.AddCacheProvider(TimeSpan.FromMinutes(config.GetValue<int>("Redis:TimeoutInMinutes")), config.GetValue<bool>("Redis:UseRedis"), config["Redis:ConnectionString"], config["Redis:Prefix"]);

            _services.AddTemplateGenerationAction();
            _services.AddApiRequestAction();
            _services.AddFileUploadAction();

            _services.AddCosmosConfig(this.Configuration);
            _services.AddRepositories();

            _services.AddScoped<IStepActionFactory, StepActionFactory>();
            _services.AddSingleton<BlobServiceClient>(sp => new BlobServiceClient(this.Configuration["BlobConnectionString"]));
            _services.AddScoped<IBlobService, BlobService>();

            _serviceProvider = _services.BuildServiceProvider();

            this.FieldsResolverService = _serviceProvider.GetService<IFieldsResolver>();

            var stepConditionResolver = new StepConditionResolver(FieldsResolverService);
            var configService = new ConfigurationService(this.Configuration);

            var stepActionFactory = _serviceProvider.GetService<IStepActionFactory>();
            var flowDataProvider = _serviceProvider.GetService<IConversationFlowDataProvider>();
            var stepExecutor = new StepExecutor(stepConditionResolver, stepActionFactory, this.FieldsResolverService, flowDataProvider, null, null, configService);
            this.StepExecutor = stepExecutor;

            var mockIntents = IntentMockDataProvider.GetMockIntents();

            var mockIntentsDbSet = MockDataService.GetQueryableAsMockDbSet(mockIntents);

            var mockContext = new Mock<BotDBContext>();
            mockContext.Setup(m => m.Intent).Returns(mockIntentsDbSet.Object);

            var dataProvider = this.GetService<IConversationFlowDataProvider>();
            var flowDefinitionRepository = this.GetService<IConversationFlowDefinitionRepository>();
            var flowRepository = this.GetService<IConversationFlowRepository>();

            var intentService = new IntentService(mockContext.Object, dataProvider);
            var cacheProvider = _serviceProvider.GetService<ICacheProvider>();
            var conversationFlowDataProvider = new ConversationFlowDataProvider(cacheProvider, config, flowDefinitionRepository, flowRepository);

            this.ConversationFlowExecutor = new ConversationFlowManager(intentService, FieldsResolverService, conversationFlowDataProvider, stepExecutor, null, null);

            var initialDataProvider = new InitialDataProvider(config);

            var userData = FieldDataProvider.GetMockUserData();
            var initialData = initialDataProvider.GetInitialData(userData);

            this.InitialData = initialData;
        }

        protected T GetService<T>()
        {
            return this._serviceProvider.GetService<T>();
        }
    }
}
