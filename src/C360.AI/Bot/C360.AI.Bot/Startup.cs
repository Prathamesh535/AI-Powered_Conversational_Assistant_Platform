using Azure.Storage.Blobs;
using C360.AI.Bot.Bots;
using C360.AI.Bot.Context;
using C360.AI.Bot.Contracts;
using C360.AI.Bot.Core;
using C360.AI.Bot.Core.API;
using C360.AI.Bot.Dialogs;
using C360.AI.Bot.Middlewares;
using COE.AI.Common.Contracts.Core;
using COE.AI.Flow.Contracts.Conversation;
using COE.AI.Flow.Contracts.Fields;
using COE.AI.Flow.Contracts.Intents;
using COE.AI.Flow.Contracts.MessageResolver;
using COE.AI.Flow.Contracts.Steps;
using COE.AI.Flow.Conversation;
using COE.AI.Flow.Core.Conversation;
using COE.AI.Flow.Core.Fields;
using COE.AI.Flow.Core.Intents;
using COE.AI.Flow.Core.MessageResolver;
using COE.AI.Flow.Core.Steps;
using COE.AI.Flow.Repository.Extensions;
using COE.AI.Flow.Steps.ApiRequest.Extensions;
using COE.AI.Flow.Steps.Core;
using COE.AI.Flow.Steps.Core.Contracts;
using COE.AI.Flow.Steps.FileUpload.Extensions;
using COE.AI.Flow.Steps.TemplateGeneration.Extensions;
using COE.AI.Infra.Caching.Extensions;
using COE.AI.Infra.Contracts.Blob;
using COE.AI.Infra.Contracts.Core;
using COE.AI.Infra.Contracts.FAQ;
using COE.AI.Infra.Contracts.LanguageUnderstanding;
using COE.AI.Infra.Core.Persistence.Blob;
using COE.AI.Infra.Data.Repositories;
using COE.AI.Infra.Data.SQL;
using COE.AI.Services.Azure.FAQ;
using COE.AI.Services.Azure.LanguageService;
using COE.AI.Services.Azure.LanguageService.Services;
using COE.AI.Services.Core;
using COE.AI.Services.Core.Extensions;
using COE.AI.Services.Logging;
using Microsoft.ApplicationInsights;
using Microsoft.ApplicationInsights.Extensibility;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Bot.Builder;
using Microsoft.Bot.Builder.ApplicationInsights;
using Microsoft.Bot.Builder.Azure.Blobs;
using Microsoft.Bot.Builder.Integration.ApplicationInsights.Core;
using Microsoft.Bot.Builder.Integration.AspNet.Core;
using Microsoft.Bot.Connector.Authentication;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using System;
using System.Net.Http;

namespace C360.AI.Bot
{
    public class Startup
    {

        public Startup(IConfiguration configuration)
        {
            Configuration = configuration;
        }

        public IConfiguration Configuration { get; }

        // This method gets called by the runtime. Use this method to add services to the container.
        public void ConfigureServices(IServiceCollection services)
        {
            services.AddCors(options =>
            {
                options.AddPolicy("CorsApi",
                    builder => builder.WithOrigins("http://localhost:3000")
                        .AllowAnyHeader()
                        .AllowAnyMethod());
            });

            services.AddHttpClient().AddControllers().AddNewtonsoftJson();

            services.AddCacheProvider(
                TimeSpan.FromMinutes(this.Configuration.GetValue<int>("Redis:TimeoutInMinutes")),
                this.Configuration.GetValue<bool>("Redis:UseRedis"),
                this.Configuration["Redis:ConnectionString"],
                this.Configuration["Redis:Prefix"]
            );

            // Create the storage we'll be using for User and Conversation state. (Memory is great for testing purposes.)
            services.AddSingleton<IStorage, MemoryStorage>();

            // Create the User state. (Used in this bot's Dialog implementation.)
            services.AddSingleton<UserState>();

            // Create the Conversation state. (Used by the Dialog system itself.)
            services.AddSingleton<ConversationState>();

            services.AddDbContext<BotDBContext>(options => options.UseSqlServer(this.Configuration.GetConnectionString("DBConnectionString")), ServiceLifetime.Scoped);

            services.AddBot<DialogAndWelcomeBot<MainDialog>>(options =>
            {
                options.Middleware.Add(new LogBotMiddleware());
            });

            var storage = new MemoryStorage();

            var userState = new UserState(storage);
            services.AddSingleton(userState);

            var conversationState = new ConversationState(storage);
            services.AddSingleton(conversationState);

            services.AddCosmosConfig(this.Configuration);

            services.AddSingleton<IConversationHistoryRepository, ConversationHistoryRepository>();

            services.AddSingleton<IChatDataRepository, ChatDataRepository>();            

            services.AddSingleton<INoneIntentChatDataRepository, NoneIntentChatDataRepository>();

            services.AddRepositories();

            services.AddSingleton<BlobServiceClient>(sp => new BlobServiceClient(this.Configuration["BlobConnectionString"]));

            services.AddSingleton<IBotTelemetryClient, BotTelemetryClient>();

            services.AddSingleton<ITelemetryInitializer, OperationCorrelationTelemetryInitializer>();

            services.AddSingleton<ITelemetryInitializer, TelemetryBotIdInitializer>();

            services.AddSingleton<TelemetryInitializerMiddleware>();

            services.AddSingleton<TelemetryLoggerMiddleware>();

            services.AddQuestionAnswering(this.Configuration);

            services.AddSingleton<IConfiguration>(sp => this.Configuration);

            services.AddSingleton<IStorage>(
            new BlobsStorage(
                 Configuration.GetValue<string>("BlobConnectionString"),
                 Configuration.GetValue<string>("BlobContainerName")
             ));

            services.AddSingleton<BlobService>();
            services.AddSingleton<ILogger>((s) =>
            {
                var telemetryClient = s.GetService<TelemetryClient>();
                if (string.IsNullOrEmpty(telemetryClient.InstrumentationKey))
                {
                    telemetryClient.InstrumentationKey = this.Configuration["ApplicationInsights:IntrumentationKey"];
                }
                return new Infra.Logging.ApplicationInsights.AppInsightsLogger(telemetryClient);
            });

            services.AddSingleton<BotFrameworkAuthentication, ConfigurationBotFrameworkAuthentication>();

            // Create the Bot Framework Adapter with error handling enabled.
            services.AddScoped<IBotFrameworkHttpAdapter, AdapterWithErrorHandler>();

            services.AddScoped<IUsersService, UsersService>();

            services.AddScoped<IConversationHistoryService, ConversationHistoryService>();

            services.AddScoped<MainDialog>();

            services.AddScoped<SelfServiceDialog>();

            services.AddScoped<IBotService, BotService>();

            services.AddScoped<ILanguageService, LanguageService>();

            services.AddScoped<IRecognizerResultBuilder,RecognizerResultBuilder>();

            services.AddScoped<IFaqService, FaqService>();

            services.AddScoped<IConversationContextBuilder, ConversationContextBuilder>();

            services.AddScoped<IBlobService, BlobService>();

            services.AddScoped<IC360AccountServicesApiClient>(serviceProvider => new C360AccountServicesApiClient(this.Configuration["C360ApiEndpoints:AccountServices"]));

            services.AddScoped<IC360AccountServicesService, C360AccountServicesService>();

            services.AddScoped<IC360ClaimService, C360ClaimService>();

            services.AddScoped<IMessageResolverService, MessageResolverService>();

            services.AddScoped<IConversationFlowDataProvider, ConversationFlowDataProvider>();

            services.AddScoped<IConversationFlowManager, ConversationFlowManager>();

            services.AddScoped<IIntentService, IntentService>();

            services.AddScoped<IFieldsResolver, FieldsResolver>();

            services.AddScoped<IMappingService, MappingService>();

            services.AddScoped<IStepExecutor, StepExecutor>();

            services.AddScoped<IStepConditionResolver, StepConditionResolver>();

            services.AddScoped<IStepActionFactory, StepActionFactory>();

            services.AddScoped<InitMiddleware>();

            services.AddScoped<LogBotMiddleware>();

            services.AddScoped<TypingMiddleware>();

            services.AddScoped<InitialDataProvider>();

            services.AddScoped<C360ProfileService>();

            services.AddApiRequestAction();

            services.AddFileUploadAction();

            services.AddTemplateGenerationAction();

            services.AddCoreServices(this.Configuration);

            services.AddHttpClient(nameof(IC360AccountServicesService), (s, c) => BuildHttpClient(c, this.Configuration["C360ApiEndpoints:AccountServices"]));

            services.AddHttpClient(nameof(IC360ClaimService), config =>
            {
                config.BaseAddress = new Uri(this.Configuration["C360ApiEndpoints:ClaimServices"]);
                config.Timeout = new TimeSpan(0, 0, 30);
                config.DefaultRequestHeaders.Clear();
            });

            services.AddHttpClient(nameof(C360ProfileService), config =>
            {
                config.BaseAddress = new Uri(this.Configuration["C360ApiEndpoints:BaseUrl"]);
                config.DefaultRequestHeaders.Add(this.Configuration["C360ApiEndpoints:APIKey:Name"], this.Configuration["C360ApiEndpoints:APIKey:Value"]);
            });

            services.AddApplicationInsightsTelemetry();

            services.AddMvc()
                .AddNewtonsoftJson(options =>
                {
                    options.SerializerSettings.ReferenceLoopHandling = Newtonsoft.Json.ReferenceLoopHandling.Ignore;
                });

            services.AddControllers()
                .AddNewtonsoftJson(options =>
                {
                    // Using the default property (Pascal) casing
                    // options.SerializerSettings.ContractResolver = new CamelCasePropertyNamesContractResolver();
                    options.SerializerSettings.ReferenceLoopHandling = Newtonsoft.Json.ReferenceLoopHandling.Ignore;
                });
        }

        public void BuildHttpClient(HttpClient config, string url)
        {
            config.BaseAddress = new Uri(url);
            config.Timeout = new TimeSpan(0, 0, 30);
            config.DefaultRequestHeaders.Clear();
        }

        // This method gets called by the runtime. Use this method to configure the HTTP request pipeline.
        public void Configure(IApplicationBuilder app, IWebHostEnvironment env)
        {
            if (env.IsDevelopment())
            {
                app.UseDeveloperExceptionPage();
            }

            app.UseDefaultFiles()
                .UseStaticFiles()
                .UseWebSockets()
                .UseRouting()
                .UseCors("CorsApi")
                .UseAuthorization()
                .UseEndpoints(endpoints =>
                {
                    endpoints.MapControllers();
                });
        }
    }
}
