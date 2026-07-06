using Microsoft.Bot.Builder;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace C360.AI.Bot.Middlewares
{
    public class LogBotMiddleware : IMiddleware
    {
        public async Task OnTurnAsync(ITurnContext turnContext, NextDelegate next, CancellationToken cancellationToken = default)
        {
            // await turnContext.SendActivityAsync(MessageFactory.Text("Logged:Pre", "Logged:Pre"), cancellationToken);
            await next(cancellationToken);
            //  await turnContext.SendActivityAsync(MessageFactory.Text("Logged:Post", "Logged:Post"), cancellationToken);

        }
    }
}
