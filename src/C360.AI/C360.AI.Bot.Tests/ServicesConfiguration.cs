using C360.AI.Bot.Core;
using COE.AI.Infra.Contracts.Core;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Moq;
using System;

namespace C360.AI.Bot.Tests
{
    public static class ServicesConfiguration
    {
        public static IConfiguration Configuration;
        public static IServiceProvider AddCustomServices()
        {
            var services = new ServiceCollection();
            var configuration = new Mock<IConfiguration>();

            var configurationSection = new Mock<IConfigurationSection>();
            configurationSection.Setup(a => a.Value).Returns("testvalue");

            configuration.Setup(a => a.GetSection("TestValueKey")).Returns(configurationSection.Object);
            services.AddSingleton(provider => Configuration);
            services.AddTransient<IBotService, BotService>();
            services.AddHttpClient();
            return services.BuildServiceProvider();
        }
    }
}
