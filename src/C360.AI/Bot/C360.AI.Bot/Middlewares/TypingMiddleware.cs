using C360.AI.Bot.Extensions;
using Microsoft.Bot.Builder;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace C360.AI.Bot.Middlewares
{
    public class TypingMiddleware : IMiddleware
    {
        public async Task OnTurnAsync(ITurnContext context, NextDelegate next, CancellationToken cancellationToken = default)
        {
            if (context.Activity.UserHasJustJoinedConversation() || context.Activity.UserHasJustSentMessage())
            {
                await context.Activity.DoWithTyping(async () =>
                {
                    await next(cancellationToken);
                });
            }
            else
            {
                await next(cancellationToken);
            }
        }
    }
}
