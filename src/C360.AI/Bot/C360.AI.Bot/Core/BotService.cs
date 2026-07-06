using COE.AI.Infra.Contracts.LanguageUnderstanding;
using COE.AI.Infra.Contracts.Core;
using COE.AI.Infra.Contracts.FAQ;
using COE.AI.Infra.Models.Core;
using Microsoft.Bot.Builder;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace C360.AI.Bot.Core
{
    public class BotService : IBotService 
    {
        public ILanguageService LanguageService { get; set; }

        public IFaqService FaqService { get; set; }

        public BotService(ILanguageService languageService, IFaqService faqService)
        {
            this.LanguageService = languageService;
            this.FaqService = faqService;
        }

        /// <summary>
        /// Deterines which service (FAQ or Language Understanding) should execute the user utterace based on score threshold
        /// and returns the appropriate service result.
        /// </summary>
        /// <param name="turnContext">The bot's turn context</param>
        /// <param name="cancellationToken">The cancellation token</param>
        /// <returns>
        /// AssistiveResult that contains properties required for the bot post execution from either FAQ or language service.
        /// </returns>
        public async Task<AssistiveResult> GetResult(ITurnContext turnContext, CancellationToken cancellationToken)
        {
            try
            {
                var assistiveResult = new AssistiveResult();

                if (!string.IsNullOrEmpty(turnContext.Activity.Text))
                {
                    // First, a matching answer from Question Answering service is searched for the user asked question
                    assistiveResult = FaqService.GetResult(turnContext, cancellationToken);
                    if (assistiveResult.CanAnswer)
                    {
                        return assistiveResult;
                    }

                    // If the Question Answering service fails to give an answer or is the answer score does not match the threshold, we call the luis
                    // service for matching intents
                    return await LanguageService.GetResult(turnContext, cancellationToken: cancellationToken);
                }

                return assistiveResult;
            }
            catch (Exception e)
            {
                throw e;
            }
        }

        /// <summary>
        /// Gets the result from language understand service.
        /// </summary>
        /// <param name="turnContext">The bot's turn context</param>
        /// <param name="utterance">The utterance given by the user</param>
        /// <param name="cancellationToken">The cancellation token</param>
        /// <returns>The language understanding result.</returns>
        public Task<AssistiveResult> GetLanguageResult(ITurnContext turnContext = null, string utterance = null, CancellationToken cancellationToken = default(CancellationToken))
        {
            return this.LanguageService.GetResult(turnContext, utterance, cancellationToken);
        }

        /// <summary>
        /// Get the result from the FAQ service.
        /// </summary>
        /// <param name="turnContext">The bot's turn context</param>
        /// <param name="cancellationToken">The cancellation token</param>
        /// <returns>The FAQ result</returns>
        public AssistiveResult GetFaqResult(ITurnContext turnContext, CancellationToken cancellationToken)
        {
            return this.FaqService.GetResult(turnContext, cancellationToken);
        }

        /// <summary>
        /// Processes the user feedback through language service to determine if the user is satisfied or not
        /// </summary>
        /// <param name="turnContext">The bot's turn context</param>
        /// <param name="cancellationToken">The cancellation token</param>
        /// <returns>
        /// The feedback result with score
        /// </returns>
        public async Task<Dictionary<string, double>> GetFeedbackResult(ITurnContext turnContext, CancellationToken cancellationToken)
        {
            var recognizerResult = await this.LanguageService.GetRawResult(turnContext, cancellationToken);
            var topScoringIntent = recognizerResult.GetTopScoringIntent();

            Dictionary<string, double> topIntent = new Dictionary<string, double>();
            topIntent.Add(topScoringIntent.score >= 0.8 &&
             topScoringIntent.intent != "None"
             ?
             topScoringIntent.intent
             :
             turnContext.Activity.Text != null
             ?
             turnContext.Activity.Text
             :
             topScoringIntent.intent, (double)topScoringIntent.score);

            return topIntent;
        }
    }
}
