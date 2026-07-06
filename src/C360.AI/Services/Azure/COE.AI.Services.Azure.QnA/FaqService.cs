using Azure;
using Azure.AI.Language.QuestionAnswering;
using COE.AI.Common.Extensions;
using COE.AI.Infra.Contracts.FAQ;
using COE.AI.Infra.Contracts.FAQ.Factories;
using COE.AI.Infra.Models.Core;
using COE.AI.Services.Core.Configuration;
using Microsoft.Bot.Builder;
using Microsoft.Bot.Schema;
using System;
using System.Threading;

namespace COE.AI.Services.Azure.FAQ
{
    /// <summary>
    /// The core FAQ service. This communicates with the knowledge bases
    /// defined in the Cutom Question Answering resources in Azure.
    /// </summary>
    public class FaqService : IFaqService
    {
        protected IQuestionAnsweringFactory QuestionAnsweringFactory { get; private set; }

        protected ConfigurationService ConfigurationService { get; private set; }

        public FaqService(IQuestionAnsweringFactory questionAnsweringFactory, ConfigurationService configurationService)
        {
            this.QuestionAnsweringFactory = questionAnsweringFactory;
            this.ConfigurationService= configurationService;
        }

        /// <summary>
        /// Get the result from the FAQ knowledge base.
        /// </summary>
        /// <param name="turnContext">The bot's turn context</param>
        /// <param name="cancellationToken">The cancellation token</param>
        /// <returns>
        /// The result from the FAQ service.
        /// </returns>
        public AssistiveResult GetResult(ITurnContext turnContext, CancellationToken cancellationToken)
        {
            var assistiveResult = new AssistiveResult();
            bool isFaqResultSuccessful = false;
            int retryattempts = 3;
            do
            {
                try
                {
                    var conversationId = turnContext.Activity.Conversation.Id;
                    var userData = turnContext.GetConversationContext()?.UserData;
                    var regionCode = userData.LocationAlpha3 ?? this.ConfigurationService.DefaultRegion; 
                    var localeCode = userData.Locale ?? this.ConfigurationService.DefaultLocale;

                    var project = this.QuestionAnsweringFactory.GetQuestionAnsweringProject(localeCode);
                    var client = this.QuestionAnsweringFactory.GetQuestionAnsweringClient(localeCode);

                    Response<AnswersResult> response = client.GetAnswers(turnContext.Activity.Text, project);
                    
                    if (response != null && response.Value.Answers.Count > 0)
                    {
                        isFaqResultSuccessful = true;
                        KnowledgeBaseAnswer topFaqResult = response.Value.Answers[0];
                        // The current threshold for Question Answering service answers is 0.97, higher score = better accuracy which in turn equals to better
                        // matching answers for user asked questions
                        if (topFaqResult.Confidence >= 0.97)
                        {
                            assistiveResult.Answer = topFaqResult.Answer;
                            assistiveResult.CanAnswer = true;
                            assistiveResult.Type = AssistiveType.FAQ;
                            assistiveResult.Confidence = topFaqResult.Confidence;
                            assistiveResult.FaqResult = topFaqResult.Dialog.Prompts;
                            return assistiveResult;
                        }
                        
                    }

                }
                catch (ErrorResponseException e)
                {
                    if (e.Message.ToLower()?.Contains("serviceunavailable") ?? false)
                    {
                        Thread.Sleep(1000);
                        isFaqResultSuccessful = false;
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
            } while (!isFaqResultSuccessful && retryattempts > 0);
            
            return assistiveResult;
        }
    }
}
