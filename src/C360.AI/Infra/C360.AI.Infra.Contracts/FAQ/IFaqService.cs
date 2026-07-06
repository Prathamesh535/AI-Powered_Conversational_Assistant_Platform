using COE.AI.Infra.Models.Core;
using Microsoft.Bot.Builder;
using System.Threading;

namespace COE.AI.Infra.Contracts.FAQ
{
    public interface IFaqService
    {
        /// <summary>
        /// Get the result from the FAQ knowledge base.
        /// </summary>
        /// <param name="turnContext">The bot's turn context</param>
        /// <param name="cancellationToken">The cancellation token</param>
        /// <returns>
        /// The result from the FAQ service.
        /// </returns>
        public AssistiveResult GetResult(ITurnContext turnContext, CancellationToken cancellationToken);
    }
}
