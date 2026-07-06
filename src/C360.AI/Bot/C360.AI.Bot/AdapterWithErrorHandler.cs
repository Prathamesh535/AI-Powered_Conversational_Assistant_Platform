using C360.AI.Bot.Middlewares;
using COE.AI.Common.Models.Constants;
using COE.AI.Infra.Contracts.Core;
using Microsoft.Bot.Builder;
using Microsoft.Bot.Builder.Integration.ApplicationInsights.Core;
using Microsoft.Bot.Builder.Integration.AspNet.Core;
using Microsoft.Bot.Builder.TraceExtensions;
using Microsoft.Bot.Connector.Authentication;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using System.Collections.Generic;

namespace C360.AI.Bot
{
    // Messges coming to the bot are first intercepted by this Middleware
    // This middleware is also activated if a bug is encountered by the bot in the middle of a conversation
    public class AdapterWithErrorHandler : CloudAdapter
    {
        private readonly IBotTelemetryClient _adapterBotTelemetryClient;

        private IBotResponsesService BotResponsesService { get; set; }

        public AdapterWithErrorHandler(
            IConfiguration configuration,
            ILogger<CloudAdapter> logger,
            LogBotMiddleware logBotMiddleware, 
            InitMiddleware authMiddleware,
            TypingMiddleware typingMiddleware,
            TelemetryInitializerMiddleware telemetryInitializerMiddleware,
            BotFrameworkAuthentication authentication,
            IBotTelemetryClient botTelemetryClient,
            IBotResponsesService botResponsesService
        ) : base(authentication, logger)
        {
            Use(telemetryInitializerMiddleware);
            Use(logBotMiddleware);
            Use(authMiddleware);

            var isDebugEnv = configuration.GetValue<bool>("IsDebugEnv");

            _adapterBotTelemetryClient = botTelemetryClient;
            this.BotResponsesService = botResponsesService;

            OnTurnError = async (turnContext, exception) =>
            {
                var properties = new Dictionary<string, string>
                { {"Bot exception caught in", $"{nameof(AdapterWithErrorHandler)} - {nameof(OnTurnError)}"}};

                _adapterBotTelemetryClient.TrackException(exception, properties);
                // Log any leaked exception from the application.
                logger.LogError(exception, $"[OnTurnError] unhandled error : {exception.Message}");

                if (isDebugEnv)
                {
                    await turnContext.SendActivityAsync($"Error: {exception.Message}");
                }
                else
                {
                    // Send a message to the user
                    await turnContext.SendActivityAsync(this.BotResponsesService.FetchCachedResponseMessage(BotResponseKeys.BOT_ERROR).Message);
                }

                // Send a trace activity, which will be displayed in the Bot Framework Emulator
                await turnContext.TraceActivityAsync("OnTurnError Trace", exception.Message, "https://www.botframework.com/schemas/error", "TurnError");
            };
        }
    }
}
