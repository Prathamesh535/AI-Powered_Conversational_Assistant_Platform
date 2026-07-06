using COE.AI.Common.Exceptions.Conversation;
using COE.AI.Common.Exceptions.Steps;
using COE.AI.Common.Models.Constants;
using COE.AI.Flow.Contracts.Conversation;
using COE.AI.Flow.Contracts.MessageResolver;
using COE.AI.Flow.Models;
using COE.AI.Flow.Models.Steps.Results.ButtonMenu;
using COE.AI.Flow.Models.Steps.Results.FileUpload;
using COE.AI.Infra.Contracts.Caching;
using COE.AI.Infra.Contracts.LanguageUnderstanding;
using COE.AI.Infra.Models.Core;
using COE.AI.Services.Core.Configuration;
using COE.AI.Services.Logging;
using Microsoft.Bot.Builder.Dialogs;
using Microsoft.Bot.Schema;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace COE.AI.Flow.Core.MessageResolver
{
    public class MessageResolverService : BaseFlowService, IMessageResolverService
    {
        protected ConfigurationService ConfigurationService { get; }

        private IConversationFlowDataProvider ConversationFlowDataProvider { get; set; }

        private IConversationFlowManager ConversationFlowExecutor { get; set; }

        private ILanguageService LanguageService { get; set; }

        public string[] ControlSignals
        {
            get
            {
                return new string[] { ControlResponses.UserLoggedIn, ControlResponses.LogoutSignal };
            }
        }

        public MessageResolverService(IConversationFlowManager conversationFlowExecutor, IConversationFlowDataProvider conversationFlowService,
            ILanguageService languageService, ILogger logger, ICacheProvider cacheProvider, ConfigurationService configurationService) : base(logger, cacheProvider)
        {
            this.ConversationFlowExecutor = conversationFlowExecutor;
            this.ConversationFlowDataProvider = conversationFlowService;
            this.LanguageService = languageService;
            this.ConfigurationService = configurationService;
        }

        public async Task<FlowExecutionResult?> ResolveMessage(WaterfallStepContext stepContext, CancellationToken cancellationToken, object initialData, string? userIdentifier)
        {
            var userInputText = stepContext.Context.Activity.Text;
            var conversationId = stepContext.Context.Activity.Conversation.Id;

            if (string.Equals(userInputText, ControlResponses.UserLoggedIn, StringComparison.InvariantCultureIgnoreCase))
            {
                var history = this.ConversationFlowDataProvider.GetUtteranceHistory(conversationId);
                if (history == null || !history.Any())
                {
                    userInputText = string.Empty;
                }
                else
                {
                    userInputText = history?.TakeLast(1)?.First();
                }
            }

            ConversationFlow? conversationFlow = null;
            ConversationFlow pendingConversationFlow = new ConversationFlow();
            ConversationResult conversationResult = new ConversationResult();
            // Use the Langyage Service Extractor to get the intent and entities
            AssistiveResult result = !string.IsNullOrEmpty(userInputText) ?
                await this.LanguageService.GetResult(utterance: userInputText, cancellationToken: cancellationToken)
                :
                new AssistiveResult();

            var entities = result.Entities;

            var intent = result.Answer;

            this.AddUtterance(conversationId, userInputText);


            try
            {
                // Check Pending Conversation Flow
                if (string.IsNullOrEmpty(userIdentifier))
                {
                    // Get the conversation using the conversation ID.
                    conversationFlow = this.ConversationFlowDataProvider.GetCachedConversationFlow(conversationId)
                                        ?? await this.ConversationFlowExecutor.CreateConversationFlowFromIntent(conversationId, userIdentifier, intent, initialData);

                    // If there is no cached conversation with the given ID and a new one couldn't be created
                    // for the given intent, it most likely means that the user's conversation session has expired
                    if (conversationFlow == null)
                    {
                        return new FlowExecutionResult
                        {
                            IsSessionExpired = true,
                        };
                    }
                }
                else
                {
                    // Get the conversation using the user ID.
                    FlowExecutionResult? executionResult = null;
                    string? lastUtterance = null;
                    conversationFlow = this._GetUserConversationFlow(userIdentifier, conversationId, userInputText, out executionResult, out lastUtterance);

                    if (executionResult != null)
                    {
                        if (conversationFlow != null)
                        {
                            this.ConversationFlowDataProvider.CacheConversationFlow(conversationId, userIdentifier, conversationFlow);
                        }

                        return executionResult;
                    }

                    if (conversationFlow == null)
                    {
                        if (!string.IsNullOrEmpty(lastUtterance))
                        {
                            result = await this.LanguageService.GetResult(utterance: lastUtterance, cancellationToken: cancellationToken);
                            intent = result.Answer;
                            entities = result.Entities;
                            this.ConversationFlowDataProvider.ClearUtteranceHistory(conversationId);
                            this.AddUtterance(conversationId, lastUtterance);
                        }

                        conversationFlow = await this.ConversationFlowExecutor.CreateConversationFlowFromIntent(conversationId, userIdentifier, intent, initialData);
                    }
                }

                if (conversationFlow == null)
                {
                    throw new ConversationFlowNotFoundException("Cannot find a conversation flow to execute.");
                }

                if (string.Equals(userInputText?.ToLower(), ControlResponses.LogoutSignal.ToLower()))
                {
                    return new FlowExecutionResult
                    {
                        IsUserInputRequired = true,
                        Type = StepType.LogoutNotificationStep,
                        Result = conversationFlow.LogoutNotificationStep?.Result,
                        WasExecutionSuccessful = true,
                    };
                }

                if (string.Equals(stepContext.Context.Activity.Text, ControlResponses.UserLoggedIn, System.StringComparison.InvariantCultureIgnoreCase)
                    && conversationFlow.StepToExecute?.Result?.Type != StepResultType.Login)
                {
                    return new FlowExecutionResult
                    {
                        IsUserInputRequired = conversationFlow.StepToExecute?.Result?.IsUserInputRequired ?? false,
                        Type = conversationFlow.StepToExecute?.Type ?? StepType.Unknown,
                        Result = conversationFlow.StepToExecute?.Result,
                        WasExecutionSuccessful = true,
                    };
                }

                var uploadedAttachments = (List<Attachment>)stepContext.Context.Activity.Attachments;
                List<FileAttachment>? attachments = null;

                if (uploadedAttachments != null && uploadedAttachments.Any())
                {
                    attachments = new List<FileAttachment>();
                    foreach (var attachment in uploadedAttachments)
                    {
                        attachments.Add(new FileAttachment
                        {
                            Content = attachment.Content,
                            ContentType = attachment.ContentType,
                            ContentUrl = attachment.ContentUrl,
                            Name = attachment.Name,
                            Properties = attachment.Properties,
                            ThumbnailUrl = attachment.ThumbnailUrl,
                        });
                    }
                }

                var selectedBooleanValue = stepContext.Options?.GetType() == typeof(bool) ? stepContext.Options : null;

                object? selectedButtonValue = null;
                var stepResult = conversationFlow.Steps.Find(s => string.Equals(s.Id, conversationFlow.StepIdToExecute))?.Result;
                if (stepResult != null && stepResult.GetType() == typeof(ButtonMenuResult))
                {
                    selectedButtonValue = ((ButtonMenuResult)stepResult)?.GetButtonValue(this.ConfigurationService.DefaultLocale, userInputText);
                }

                var inputTypes = new List<object?>() { selectedButtonValue, selectedBooleanValue, userInputText, attachments };
                var userInput = inputTypes.Find(x => x != null);

                conversationResult = this.ConversationFlowExecutor.ContinueConversation(conversationId, conversationFlow, entities, intent, userInput, initialData, userIdentifier);
                if (conversationResult != null)
                {
                    var response = new FlowExecutionResult()
                    {
                        IsTerminated = conversationResult.IsTerminated,
                    };

                    if (conversationResult.ExecutionException != null)
                    {
                        response.ExecutionException = conversationResult.ExecutionException;
                    }
                    else
                    {
                        response.IsUserInputRequired = conversationResult.StepResult?.ExecutedStep?.Result?.IsUserInputRequired ?? true;
                        response.Type = conversationResult?.StepResult?.ExecutedStep?.Type ?? StepType.Unknown;
                        response.Result = conversationResult?.StepResult?.ExecutedStep.Result;
                        response.WasExecutionSuccessful = conversationResult?.IsLastExecutionSuccessful ?? false;
                        response.ResumptionText = conversationFlow.ResumptionText;
                    }

                    return response;
                }

                return null;
            }
            catch (Exception e)
            {
                this.LogFlowError(this.GetType().Name, conversationId, e, conversationFlow, conversationFlow?.StepIdToExecute, userIdentifier, userInputText, initialData);
                throw;
            }
        }

        private ConversationFlow? _GetUserConversationFlow(string userIdentifier, string conversationId, string? userInputText, out FlowExecutionResult? executionResult, out string? lastUtterance)
        {
            lastUtterance = null;
            var conversationFlow = this.ConversationFlowDataProvider.GetCachedConversationFlow(userIdentifier, true);
            var history = this.ConversationFlowDataProvider.GetUtteranceHistory(conversationId);
            executionResult = null;
            if (conversationFlow != null)
            {
                if (string.IsNullOrEmpty(conversationFlow.UserId) && !string.IsNullOrEmpty(userIdentifier))
                {
                    conversationFlow.UserId = userIdentifier;
                }

                var resumptionStep = conversationFlow.ResumptionConfirmationStep;
                var shouldDeleteConversation = false;
                if (resumptionStep == null || !conversationFlow.IsResumptionEnabled)
                {
                    shouldDeleteConversation = true;
                }
                else
                {
                    var buttonResult = (ButtonMenuResult?)resumptionStep.Result;
                    var buttonValue = !string.IsNullOrEmpty(userInputText) ? buttonResult?.GetButtonValue(this.ConfigurationService.DefaultLocale, userInputText) : null;
                    if (!string.Equals(conversationFlow.ConversationId, conversationId) || string.Equals(userInputText?.ToLower(), ControlResponses.UserLoggedIn.ToLower()) || buttonValue != null)
                    {
                        conversationFlow.ConversationId = conversationId;
                        // TODO VALIDATION: The result of a confirmation step should always be a ButtonMenuResult.
                        if (buttonValue == null)
                        {
                            executionResult = new FlowExecutionResult
                            {
                                IsUserInputRequired = true,
                                Type = resumptionStep.Type,
                                Result = resumptionStep.Result,
                                WasExecutionSuccessful = true
                            };

                            return null;
                        }
                        else if (!(bool)buttonValue)
                        {
                            shouldDeleteConversation = true;
                            lastUtterance = history?.TakeLast(2)?.First();
                        }
                        else
                        {
                            var stepToExecute = conversationFlow.StepToExecute;
                            if (stepToExecute != null)
                            {
                                executionResult = new FlowExecutionResult
                                {
                                    IsUserInputRequired = stepToExecute.Result.IsUserInputRequired,
                                    Type = stepToExecute.Type,
                                    Result = stepToExecute.Result,
                                };
                            }
                            else
                            {
                                throw new StepNotFoundException("Cannot resume conversation since last pending step not found");
                            }
                        }
                    }
                }

                if (shouldDeleteConversation)
                {
                    // Delete the existing flow.
                    this.ConversationFlowDataProvider.DeleteCachedConversation(conversationId, userIdentifier);
                    if (!string.IsNullOrEmpty(userIdentifier))
                    {
                        this.ConversationFlowDataProvider.DeleteCachedFormData(userIdentifier);
                    }

                    conversationFlow = null;
                }
            }

            return conversationFlow;
        }

        private void AddUtterance(string conversationId, string? utterance)
        {
            if (!this.ControlSignals.Any(c => string.Equals(c.ToLower(), utterance?.ToLower())))
            {
                var history = this.ConversationFlowDataProvider.GetUtteranceHistory(conversationId);
                if (history == null || !history.Any() || !string.Equals(history.Last(), utterance, StringComparison.InvariantCultureIgnoreCase))
                {
                    this.ConversationFlowDataProvider.AddUtteranceToHistory(conversationId, utterance);
                }
            }
        }
    }
}
