using C360.AI.Bot.Contracts;
using COE.AI.Infra.Contracts.Context;
using Microsoft.Bot.Builder;
using System.Threading;
using System.Threading.Tasks;

namespace C360.AI.Bot.Middlewares
{
    public class InitMiddleware : IMiddleware
    {
        private IConversationContextBuilder ConversationContextBuilder { get; set; }

        public InitMiddleware(IConversationContextBuilder messageContextBuilder)
        {
            this.ConversationContextBuilder = messageContextBuilder;
        }

        public async Task OnTurnAsync(ITurnContext turnContext, NextDelegate next, CancellationToken cancellationToken = default)
        {
            // Build context on request.
            var context = this.ConversationContextBuilder.Build(turnContext);
            // Save context in TurnState
            turnContext.TurnState.Add<IConversationContext>(context);

            await next(cancellationToken);
        }
    }
}
