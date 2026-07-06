using COE.AI.Flow.Steps.ApiRequest.Clients;
using COE.AI.Flow.Steps.ApiRequest.Contracts;
using COE.AI.Flow.Steps.ApiRequest.Mappers;
using COE.AI.Infra.Contracts.API;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Text;

namespace COE.AI.Flow.Steps.ApiRequest.Extensions
{
    public static class ServiceRegistrationExtensions
    {
        public static IServiceCollection AddApiRequestAction(this IServiceCollection services)
        {
            services.AddScoped<IApiClient, ApiRequestActionApiClient>();
            services.AddScoped<IApiRequestActionExecutor, ApiRequestActionExecutor>();
            services.AddScoped<IApiEntityValueMapper, ApiEntityValueMapper>();

            return services;
        }
    }
}
