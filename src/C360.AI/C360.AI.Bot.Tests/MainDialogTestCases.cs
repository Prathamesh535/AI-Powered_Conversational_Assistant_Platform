using C360.AI.Bot.Tests.Common;
using COE.AI.Infra.Contracts.Core;
using COE.AI.Services.Logging;
using Microsoft.Bot.Builder;
using Microsoft.Bot.Builder.Testing.XUnit;
using Microsoft.Extensions.DependencyInjection;
using Xunit.Abstractions;

namespace C360.AI.Bot.Tests
{
    public class MainDialogTestCases: BotTestBase
    {
        public ILogger logger;
        public IBotService botService;
        private readonly IMiddleware[] _middlewares;
        public MainDialogTestCases(ITestOutputHelper output) : base(output)
        {
            _middlewares = new IMiddleware[] { new XUnitDialogTestLogger(output) };
            ServicesConfiguration.AddCustomServices();
            var serviceProvider = ServicesConfiguration.AddCustomServices();
            botService = serviceProvider.GetService<IBotService>();
        }
    }
}
