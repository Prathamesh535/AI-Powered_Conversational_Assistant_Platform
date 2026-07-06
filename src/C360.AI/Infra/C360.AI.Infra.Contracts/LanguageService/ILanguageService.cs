using COE.AI.Infra.Models.Core;
using Microsoft.Bot.Builder;
using System.Threading;
using System.Threading.Tasks;

namespace COE.AI.Infra.Contracts.LanguageUnderstanding
{
    public interface ILanguageService
    {
        /// <summary>
        /// Processes the user utterance through language understanding service
        /// </summary>
        /// <param name="turnContext">The bot's turn context</param>
        /// <param name="utterance">The utterance given by the user</param>
        /// <param name="cancellationToken">The cancellation token</param>
        /// <returns>
        /// Assistive Result which contains the language understanding service-determined intent and entities
        /// </returns>
        public Task<AssistiveResult> GetResult(ITurnContext turnContext = null, string utterance = null, CancellationToken cancellationToken = default(CancellationToken));

        /// <summary>
        /// Gets the raw Language Understanding result.
        /// </summary>
        /// <param name="turnContext">The bot's turn context</param>
        /// <param name="cancellationToken">The cancellation token</param>
        /// <returns>The raw language understanding result.</returns>
        public Task<RecognizerResult> GetRawResult(ITurnContext turnContext, CancellationToken cancellationToken);
    }
}
