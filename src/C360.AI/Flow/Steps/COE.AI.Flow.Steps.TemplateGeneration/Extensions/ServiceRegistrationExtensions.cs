using COE.AI.Flow.Steps.TemplateGeneration.Contracts;
using COE.AI.Flow.Steps.TemplateGeneration.Contracts.Parsers;
using COE.AI.Flow.Steps.TemplateGeneration.Parsers;
using Microsoft.Extensions.DependencyInjection;

namespace COE.AI.Flow.Steps.TemplateGeneration.Extensions
{
    public static class ServiceRegistrationExtensions
    {
        public static IServiceCollection AddTemplateGenerationAction(this IServiceCollection services)
        {
            services.AddScoped<ITemplateGenerationActionExecutor, TemplateGenerationActionExecutor>();
            services.AddScoped<ITemplateParser, TemplateParser>();

            return services;
        }
    }
}
