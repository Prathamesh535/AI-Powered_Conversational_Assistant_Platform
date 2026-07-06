using System.Threading.Tasks;
using Microsoft.Bot.Builder;
using COE.AI.Infra.Models.Core;
using System.Threading;
using System.Collections.Generic;

namespace COE.AI.Infra.Contracts.Core
{
    public interface IBotService
    {
        /// <summary>
        /// Deterines which service (FAQ or Language Understanding) should execute the user utterace based on score threshold
        /// and returns the appropriate service result.
        /// </summary>
        /// <param name="turnContext">The bot's turn context</param>
        /// <param name="cancellationToken">The cancellation token</param>
        /// <returns>
        /// AssistiveResult that contains properties required for the bot post execution from either FAQ or Language Understanding service.
        /// </returns>
        public Task<AssistiveResult> GetResult(ITurnContext turnContext, CancellationToken cancellationToken);

        /// <summary>
        /// Gets the result from language understand service.
        /// </summary>
        /// <param name="turnContext">The bot's turn context</param>
        /// <param name="utterance">The utterance given by the user</param>
        /// <param name="cancellationToken">The cancellation token</param>
        /// <returns>The language understanding result.</returns>
        public Task<AssistiveResult> GetLanguageResult(ITurnContext turnContext = null, string utterance = null, CancellationToken cancellationToken = default(CancellationToken));

        /// <summary>
        /// Get the result from the FAQ service.
        /// </summary>
        /// <param name="turnContext">The bot's turn context</param>
        /// <param name="cancellationToken">The cancellation token</param>
        /// <returns>The FAQ result</returns>
        public AssistiveResult GetFaqResult(ITurnContext turnContext, CancellationToken cancellationToken);

        /// <summary>
        /// Processes the user feedback through Language Understanding service to determine if the user is satisfied or not
        /// </summary>
        /// <param name="turnContext">The bot's turn context</param>
        /// <param name="cancellationToken">The cancellation token</param>
        /// <returns>
        /// The feedback result with score
        /// </returns>
        public Task<Dictionary<string, double>> GetFeedbackResult(ITurnContext turnContext, CancellationToken cancellationToken);

    }
}
