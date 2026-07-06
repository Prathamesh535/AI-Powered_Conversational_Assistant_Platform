using COE.AI.Infra.Contracts.Core;
using COE.AI.Services.Core.Attachments;
using COE.AI.Services.Core.BotResponses;
using COE.AI.Services.Core.Cards;
using COE.AI.Services.Core.Configuration;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace COE.AI.Services.Core.Extensions
{
    public static class ServiceRegistrationExtensions
    {
        public static IServiceCollection AddCoreServices(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddScoped<IAttachmentService, AttachmentService>();

            services.AddScoped<IBotResponsesService, BotResponsesService>();

            services.AddScoped<IBotCardAttachmentsService, BotCardAttachmentsService>();

            services.AddScoped<IBotCardsService, BotCardsService>();

            services.AddSingleton(sp => new ConfigurationService(configuration));

            return services;
        }
    }
}
