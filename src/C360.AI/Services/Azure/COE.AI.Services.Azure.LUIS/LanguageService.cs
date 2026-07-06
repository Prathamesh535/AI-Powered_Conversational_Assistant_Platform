using COE.AI.Infra.Contracts.LanguageUnderstanding;
using COE.AI.Infra.Models.Core;
using COE.AI.Services.Azure.LanguageService.Models;
using COE.AI.Services.Azure.LanguageService.Services;
using Microsoft.Bot.Builder;
using Microsoft.Bot.Schema;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using JsonSerializer = Newtonsoft.Json.JsonSerializer;

namespace COE.AI.Services.Azure.LanguageService
{
    /// <summary>
    /// The core Language Undestanding Service. This service contains the business logic to
    /// communicate with the Azure resources related to Conversational Language Understanding.
    /// </summary>
    public class LanguageService : ILanguageService
    {
        private readonly Recognizer _recognizer;

        public LanguageService(IConfiguration configuration)
        {
            _recognizer = CreateLanguageRecognizer(configuration);
        }

        /// <summary>
        /// Creates and returns the CLU Recognizer
        /// </summary>
        /// <param name="configuration"></param>
        /// <returns></returns>
        private Recognizer CreateLanguageRecognizer(IConfiguration configuration)
        {
            var languageUnderstandingApplication = new Application(
                    configuration["LanguageServiceProjectName"],
                    configuration["LanguageServiceDeploymentName"],
                    configuration["LanguageServiceAPIKey"],
                    "https://" + configuration["LanguageServiceAPIHostName"]);
            var recognizerOptions = new Options(languageUnderstandingApplication)
            {
                Language = "en",
            };

            return new Recognizer(recognizerOptions);
        }

        /// <summary>
        /// Processes the user utterance through language understanding service
        /// </summary>
        /// <param name="turnContext">The bot's turn context</param>
        /// <param name="utterance">The utterance given by the user</param>
        /// <param name="cancellationToken">The cancellation token</param>
        /// <returns>
        /// Assistive Result which contains the language understanding service-determined intent and entities
        /// </returns>
        public async Task<AssistiveResult> GetResult(ITurnContext turnContext = null, string utterance = null, CancellationToken cancellationToken = default(CancellationToken))
        {
            var assistiveResult = new AssistiveResult();
            RecognizerResult recognizerResult = null;
            bool isLanguageUnderstandingSuccessful = false;
            int retryattempts = 3;
            do
            {
                try
                {
                    if (turnContext != null)
                    {
                        recognizerResult = await this._recognizer.RecognizeAsync(turnContext, cancellationToken);
                    }

                    if (!string.IsNullOrEmpty(utterance))
                    {
                        recognizerResult = await this._recognizer.RecognizeAsync(utterance, cancellationToken: cancellationToken);
                    }

                    isLanguageUnderstandingSuccessful = true;
                }
                catch(ErrorResponseException e)
                {
                    if (e.Message.ToLower()?.Contains("serviceunavailable") ?? false)
                    {
                        Thread.Sleep(1000);
                        isLanguageUnderstandingSuccessful = false;
                        retryattempts--;
                    }
                    else
                    {
                        throw e;
                    }
                }
                catch (Exception e)
                {
                    throw e;
                }
            } while (!isLanguageUnderstandingSuccessful && retryattempts > 0);

            var (intent, score) = recognizerResult.GetTopScoringIntent();
            assistiveResult.SentimentalAnaylysis = new SentimentalAnaylysis(intent, score);
            JsonSerializer serializer = new JsonSerializer();
            Result luResult = (Result)serializer.Deserialize(new JTokenReader(recognizerResult.Entities), typeof(Result));
            luResult.Entities = luResult.Entities.GroupBy(x => x.Category).Select(x => x.First()).ToList();
            foreach (var entity in luResult.Entities)
            {
                string normalizedEntityValue = null;
                if (entity.ExtraInformation != null && entity.ExtraInformation.Count > 0)
                {
                    foreach (var resolution in entity.ExtraInformation)
                    {
                        try
                        {
                            dynamic resolutionObject = JsonConvert.DeserializeObject(resolution.Value.ToString());
                            var resolutionValue = (string)resolutionObject[0]["key"];
                            normalizedEntityValue = resolutionValue;
                        }
                        catch (Exception)
                        {
                            // TODO: Why aren't we throwing the exception?
                            break;
                        }

                        break;
                    }
                }
                assistiveResult.Entities.Add(entity.Category, normalizedEntityValue);
            }

            // If the clu returns appropriate intents, we return those intents
            if (intent != "Yes" && intent != "No" &&
                score >= 0.6)
            {
                assistiveResult.Answer = intent;
                assistiveResult.CanAnswer = true;
                assistiveResult.Type = AssistiveType.LanguageUnderstanding;
                return assistiveResult;
            }
            // Else we assign the user question to a None Intent if neiter of the service gives us a proper response
            else
            {
                assistiveResult.Answer = "None";
                assistiveResult.CanAnswer = true;
                assistiveResult.Type = AssistiveType.LanguageUnderstanding;
                return assistiveResult;
            }
        }

        /// <summary>
        /// Gets the raw Language Understanding result.
        /// </summary>
        /// <param name="turnContext">The bot's turn context</param>
        /// <param name="cancellationToken">The cancellation token</param>
        /// <returns>The raw language understanding result.</returns>
        public async Task<RecognizerResult> GetRawResult(ITurnContext turnContext, CancellationToken cancellationToken)
        {
            var recognizerResult = await _recognizer.RecognizeAsync(turnContext, cancellationToken);
            return recognizerResult;
        }
    }
}
