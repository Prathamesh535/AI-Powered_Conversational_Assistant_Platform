// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using Azure;
using Azure.AI.Language.Conversations;
using Azure.Core;
using COE.AI.Infra.Contracts.LanguageUnderstanding;
using COE.AI.Services.Azure.LanguageService.Models;
using Microsoft.Bot.Builder;
using Microsoft.Bot.Builder.TraceExtensions;
using Newtonsoft.Json.Linq;

namespace COE.AI.Services.Azure.LanguageService.Services
{
    /// <summary>
    /// Class for a recognizer that utilizes the Language Understanding Service.
    /// </summary>
    public class Recognizer : IRecognizer
    {
        /// <summary>
        /// The context label for a Language Understanding Service trace activity.
        /// </summary>
        private const string LanguageServiceTraceLabel = "Language Understanding Service Trace";

        /// <summary>
        /// Key used when adding Question Answering into to  <see cref="RecognizerResult"/> intents collection.
        /// </summary>
        public const string QuestionAnsweringMatchIntent = "QuestionAnsweringMatch";

        /// <summary>
        /// The Conversation Analysis Client instance that handles calls to the service.
        /// </summary>
        private readonly ConversationAnalysisClient _conversationsClient;

        private readonly IRecognizerResultBuilder _recognizerResultBuilder;

        /// <summary>
        /// Language Understanding Service Recognizer Options
        /// </summary>
        private readonly Options _options;
        
        public Recognizer(Options options, ConversationAnalysisClient conversationAnalysisClient = default)
        {
            _conversationsClient = conversationAnalysisClient ?? new ConversationAnalysisClient(
               new Uri(options.Application.Endpoint),
               new AzureKeyCredential(options.Application.EndpointKey));
            _options = options;
            _recognizerResultBuilder = new RecognizerResultBuilder();
        }

        /// <summary>
        /// The RecognizeAsync function used to recognize the intents and entities in the utterance present in the turn context. 
        /// The function uses the options provided in the constructor of the Language Understanding Recognizer object.
        /// </summary>
        public async Task<RecognizerResult> RecognizeAsync(ITurnContext turnContext, CancellationToken cancellationToken)
        {
            return await RecognizeInternalAsync(turnContext?.Activity?.AsMessageActivity()?.Text, turnContext, cancellationToken);
        }

        public async Task<RecognizerResult> RecognizeAsync(string utterance, CancellationToken cancellationToken)
        {
            return await RecognizeInternalAsync(utterance, null, cancellationToken);
        }

        /// <summary>
        /// The RecognizeAsync overload of template type T that allows the user to define their own implementation of the IRecognizerConvert class.
        /// </summary>
        public async Task<T> RecognizeAsync<T>(ITurnContext turnContext, CancellationToken cancellationToken)
            where T : IRecognizerConvert, new()
        {
            var result1 = new T();
            var result = await RecognizeInternalAsync(turnContext?.Activity?.AsMessageActivity()?.Text, turnContext, cancellationToken);
            result1.Convert(result);
            return result1;
        }

        private async Task<RecognizerResult> RecognizeInternalAsync(string utterance, ITurnContext turnContext, CancellationToken cancellationToken)
        {

            var request = new
            {
                analysisInput = new
                {
                    conversationItem = new
                    {
                        text = utterance,
                        id = "1",
                        participantId = "1",
                    }
                },
                parameters = new
                {
                    projectName = _options.Application.ProjectName,
                    deploymentName = _options.Application.DeploymentName,

                    // Use Utf16CodeUnit for strings in .NET.
                    stringIndexType = "Utf16CodeUnit",
                },
                kind = "Conversation",
            };


            var languageResponse = await _conversationsClient.AnalyzeConversationAsync(RequestContent.Create(request));
            using JsonDocument result = JsonDocument.Parse(languageResponse.ContentStream);
            var recognizerResult = _recognizerResultBuilder.BuildRecognizerResult(result, utterance);

            var traceInfo = JObject.FromObject(
                new
                {
                    response = result,
                    recognizerResult,
                });
            if (turnContext!=null)
            {
                await turnContext.TraceActivityAsync("Language Understanding Service Recognizer", traceInfo, nameof(Recognizer), LanguageServiceTraceLabel, cancellationToken);
            }

            return recognizerResult;
        }
    }
}
