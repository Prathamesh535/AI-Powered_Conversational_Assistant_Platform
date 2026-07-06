// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using COE.AI.Infra.Contracts.LanguageUnderstanding;
using Microsoft.Bot.Builder;
using Newtonsoft.Json.Linq;
using System.Collections.Generic;
using System.Text.Json;

namespace COE.AI.Services.Azure.LanguageService.Services
{
    /// <summary>
    /// A helper class that creates and populate <see cref="RecognizerResult"/> from a <see cref="AnalyzeConversationResult"/> instance.
    /// </summary>
    public class RecognizerResultBuilder: IRecognizerResultBuilder
    {
        public RecognizerResult BuildRecognizerResult(JsonDocument languageResult, string utterance)
        {

            JsonElement conversationalTaskResult = languageResult.RootElement;
            JsonElement conversationPrediction = conversationalTaskResult.GetProperty("result").GetProperty("prediction");


            var recognizerResult = new RecognizerResult
            {
                Text = utterance,
                AlteredText = conversationalTaskResult.GetProperty("result").GetProperty("query").GetString()
            };

            UpdateRecognizerResultFromConversations(conversationPrediction, recognizerResult);
            

            AddProperties(conversationPrediction, recognizerResult);

            return recognizerResult;
        }

        /// <summary>
        /// Returns a RecognizerResult from a conversations project response.
        /// 
        /// Intents: List of Intents with their confidence scores.
        /// Entities: has the object: { "entities" : [{entity1}, {entity2}] }
        /// Properties: Additional information returned by the service.
        /// 
        /// </summary>
        private void UpdateRecognizerResultFromConversations(JsonElement conversationPrediction, RecognizerResult recognizerResult)
        {
            recognizerResult.Intents = GetIntents(conversationPrediction);
            recognizerResult.Entities = ExtractEntitiesAndMetadata(conversationPrediction);
        }

        /// <summary>
        /// Returns the Intent and the Intent score from a conversations project response.
        /// </summary>
        private IDictionary<string, IntentScore> GetIntents(JsonElement prediction)
        {
            var result = new Dictionary<string, IntentScore>();
            foreach (var intent in prediction.GetProperty("intents").EnumerateArray())
            {
                result.Add(intent.GetProperty("category").GetString(), new IntentScore {Score = intent.GetProperty("confidenceScore").GetSingle()});
            }

            return result;
        }

        /// <summary>
        /// Extracts and returns the entities of the top scoring intent
        /// </summary>
        private JObject ExtractEntitiesAndMetadata(JsonElement prediction)
        {
            var entities = prediction.GetProperty("entities").GetRawText(); // Requires refactoring
            var jsonArray = JArray.Parse(entities);
            var returnedObject = new JObject { {"entities", jsonArray } };

            return returnedObject;
        }

        /// <summary>
        /// Adding of the TopIntent and ProjectKind Property in the Recognizer result
        /// </summary>
        private void AddProperties(JsonElement conversationPrediction, RecognizerResult result)
        {
            var topIntent = conversationPrediction.GetProperty("topIntent").GetString();
            var projectKind = conversationPrediction.GetProperty("projectKind").GetString();

            result.Properties.Add("projectKind", projectKind.ToString());

            if (topIntent != null)
            {
                result.Properties.Add("topIntent", topIntent);
            }
        }
    }
}
