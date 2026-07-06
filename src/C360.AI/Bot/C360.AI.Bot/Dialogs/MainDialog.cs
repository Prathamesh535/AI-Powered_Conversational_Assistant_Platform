 using C360.AI.Bot.Models;
using Castle.Core.Internal;
using COE.AI.Common.Extensions;
using COE.AI.Common.Models;
using COE.AI.Common.Models.Cards;
using COE.AI.Common.Models.Constants;
using COE.AI.Common.Models.Constants.Cards;
using COE.AI.Flow.Contracts.Intents;
using COE.AI.Flow.Models;
using COE.AI.Infra.Contracts.Context;
using COE.AI.Infra.Contracts.Core;
using COE.AI.Infra.Data.Repositories;
using COE.AI.Infra.Data.SQL;
using COE.AI.Infra.Models.Core;
using COE.AI.Services.Azure.LanguageService.Models;
using COE.AI.Services.Logging;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Azure.Cosmos.Serialization.HybridRow;
using Microsoft.Bot.Builder;
using Microsoft.Bot.Builder.Dialogs;
using Microsoft.Bot.Builder.Dialogs.Debugging;
using Microsoft.Bot.Schema;
using Microsoft.Recognizers.Text.InternalCache;
using Newtonsoft.Json;
using NUnit.Framework.Interfaces;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Xunit.Sdk;
using Role = COE.AI.Common.Models.Role;

namespace C360.AI.Bot.Dialogs
{
    public class MainDialog : CancelAndHelpDialog
    {
        public IAttachmentService AttachmentService { get; set; }

        public BotDBContext DBContext { get; private set; }

        private string userName = "";

        public IChatDataRepository ChatDataRepository { get; set; }

        public INoneIntentChatDataRepository NoneIntentChatDataRepository { get; set; }

        public IIntentService IntentService { get; set; }

        // Dependency injection uses this constructor to instantiate MainDialog
        public MainDialog(ILogger logger, IBotService botService,
            IBotResponsesService botResponsesService, IAttachmentService attachmentService, IChatDataRepository chatDataRepository,
            SelfServiceDialog selfServiceDialog, BotDBContext botResponsesDBContext,
            IIntentService intentService, INoneIntentChatDataRepository noneIntentChatDataRepository, IBotCardAttachmentsService botCardsService)
            : base(nameof(MainDialog), botService, botResponsesService, botCardsService, logger)
        {
            AddDialog(new TextPrompt(nameof(TextPrompt)));
            AddDialog(selfServiceDialog);
            // The entire flow of the dialog is depicted by the sequence of the waterfall steps listed below
            AddDialog(new WaterfallDialog(nameof(WaterfallDialog), new WaterfallStep[]
            {
                IntroStepAsync,
                FaqStepAsync,
                //EmailStepAsync,
                FeedbackStepAsync,
                RestartConversationStepAsync,
                RestartOrEndStepAsync
            }));
            

            // The initial child Dialog to run.
            InitialDialogId = nameof(WaterfallDialog);
            this.AttachmentService = attachmentService;
            this.ChatDataRepository = chatDataRepository;
            this.IntentService = intentService;
            this.NoneIntentChatDataRepository = noneIntentChatDataRepository;
            this.DBContext = botResponsesDBContext;
        }

        private async Task<DialogTurnResult> IntroStepAsync(WaterfallStepContext stepContext, CancellationToken cancellationToken)
        {
            if (stepContext.Options != null)
            {
                if (!string.Equals(stepContext.Options.ToString(), string.Empty))
                {
                    var reply = MessageFactory.Text(stepContext.Options.ToString());
                    await stepContext.Context.SendActivityAsync(reply, cancellationToken);
                }
                return new DialogTurnResult(DialogTurnStatus.Waiting);
            }
            else
            {
                return await stepContext.NextAsync(stepContext, cancellationToken);
            }
        }

        private async Task<DialogTurnResult> FaqStepAsync(WaterfallStepContext stepContext, CancellationToken cancellationToken)
        {
            var conversationId = stepContext.Context.Activity.Conversation.Id;
            var userData = stepContext.Context.GetConversationContext()?.UserData;
            var userMessage = stepContext.Context.Activity.Text;
            var userLocale = userData.Locale;
            bool isOptionsAvailable = false;

            if (userMessage?.ToLower() == ControlResponses.LogoutSignal.ToLower())
            {
                return await stepContext.CancelAllDialogsAsync(cancellationToken);
            }

            if (!string.IsNullOrEmpty(userMessage))
            {
                // Adding data to history cache
                this.BotResponsesService.CacheMessageInHistory(conversationId, userData, Role.User, userMessage);
            }

            var promptMessage = string.Empty;

            if (userMessage is Constants.LiveChatEndKey)
            {
                return await stepContext.NextAsync(null, cancellationToken);
            }
            // This is a predefined constant that needs to be in the same form in the Value field in the BotCardAction table for InitiateAgentHandoff LookupId.
            else if (userMessage is not null && (userMessage.StartsWith("crm_") || userMessage.StartsWith("livechat_")))
            {
                var data = new Dictionary<string, object>
                {
                    { "agentType", userMessage }
                };

                var cardAttachment = this.BotCardsService.GetCardAttachment(AttachmentNameConstants.ConfirmLiveChat, CardNameConstants.ConfirmLiveChatCard, userLocale, data);

                // Adding data to history cache
                this.BotResponsesService.CacheMessageInHistory(conversationId, userData, Role.Bot, null, cardAttachment);

                await stepContext.Context.SendActivityAsync(MessageFactory.Attachment(cardAttachment.Attachment), cancellationToken);
                return await stepContext.ReplaceDialogAsync(InitialDialogId, promptMessage, cancellationToken);
            }
            //else if(userMessage is Constants.SendChatHistoryPDF|| userMessage is Constants.DoNothing  || userMessage is Constants.DeleteChatHistory)
            //{
            //    return await stepContext.NextAsync(stepContext, cancellationToken);
            //}

            if (stepContext.Context.Activity.Attachments != null)
            {
                List<Attachment> attachments = (List<Attachment>)stepContext.Context.Activity.Attachments;
                string replyText = string.Empty;

                List<string> attachmentNames = new();

                List<Attachment> cards = new();

                foreach (var attachment in attachments)
                {
                    if (!AttachmentService.IsAttachmentTypeValid(attachment.ContentType))
                    {
                        var responseMessage = this.BotResponsesService.FetchCachedResponseMessage(BotResponseKeys.INVALID_ATTACHMENT).Message;
                        attachmentNames.Add(responseMessage);
                        await stepContext.Context.SendActivityAsync(responseMessage);
                    }
                    else
                    {
                        var containerName = userData.CustomerId;
                        await this.AttachmentService.UploadAttachment(attachment, containerName);

                        attachmentNames.Add(attachment.Name);

                        var data = new Dictionary<string, object>
                        {
                            { "url", attachment.ContentUrl },
                            { "name", attachment.Name },
                        };

                        var cardAttachment = this.BotCardsService.GetCardAttachment(AttachmentNameConstants.FileUploadSuccess, CardNameConstants.FileUploadSuccessCard, userLocale, data);

                        await stepContext.Context.SendActivityAsync(MessageFactory.Attachment(cardAttachment.Attachment), cancellationToken);
                    }
                }

                // Adding data to history cache
                this.BotResponsesService.CacheMessageInHistory(conversationId, userData, Role.Bot, attachmentNames: attachmentNames);
            }
            else
            {
                var result = await this.BotService.GetResult(stepContext.Context, cancellationToken);
                if (result.CanAnswer)
                {
                    if (result.Type == AssistiveType.FAQ)
                    {
                        if (!string.IsNullOrEmpty(stepContext.Context.Activity.Text))
                        {
                            // Logging the FAQ response object
                            Dictionary<string, string> dictTrace = new()
                            {
                                { Constants.UserQuestion, stepContext.Context.Activity.Text },
                                { Constants.AnswerType, ServiceTypeConstants.FAQService },
                                { Constants.FaqAnswer, (result.Answer.ToString()) },
                                { Constants.FaqScore, (result.Confidence.ToString()) }
                            };

                            this.Logger.LogTrace(ServiceTypeConstants.FAQService, dictTrace);
                        }

                        var results = result.FaqResult;
                        if (results.Any() || !string.IsNullOrEmpty(result.Answer))
                        {
                            promptMessage = this.BotResponsesService.FetchCachedResponseMessage(BotResponseKeys.SELECT_OPTION).Message;
                        }

                        BotCardAction[] actions = new BotCardAction[results.Count];
                        for (int i = 0; i < results.Count; i++)
                        {
                            BotCardAction card = new()
                            {
                                Type = CardActionConstants.SubmitAction,
                                Title = results[i].DisplayText,
                                Value = results[i].DisplayText,
                            };
                            actions[i] = card;
                        }
                        if(results.Count > 0)
                        {
                            isOptionsAvailable = true;
                        }

                        // Greeting logged in user with their UserName
                        // TODO: Change "there" to locale-based text.
                        userName = userData is null || string.IsNullOrEmpty(userData.FirstName) ? "there" : userData.FirstName;
                        result.Answer = string.Format(result.Answer, userName);

                        var data = new Dictionary<string, object>
                        {
                            { "message", result.Answer },
                        };

                        var cardAttachment = this.BotCardsService.GetCardAttachment(AttachmentNameConstants.FaqResultCard, CardNameConstants.GenericCard, userLocale, data, actions?.ToList());

                        // Adding data to history cache
                        this.BotResponsesService.CacheMessageInHistory(conversationId, userData, Role.Bot, null, cardAttachment);

                        await stepContext.Context.SendActivityAsync(MessageFactory.Attachment(cardAttachment.Attachment, inputHint: ServiceTypeConstants.FAQService), cancellationToken);
                    }
                    else if (result.Type == AssistiveType.LanguageUnderstanding)
                    {
                        List<Intent> intents = this.IntentService.GetAllIntents();
                        if (intents.Any(intent => string.Equals(intent.Key, result.Answer)))
                        {
                            this.BotResponsesService.CacheObject(Constants.UserQuestion, conversationId, stepContext.Context.Activity.Text);
                            return await stepContext.ReplaceDialogAsync(nameof(SelfServiceDialog), result, cancellationToken);
                        }
                        switch (result.Answer)
                        {
                            case Constants.CallAgentIntent:

                                //Depends on the region here it will create live chat Hero Card.

                                var cardAttachment = this.BotCardsService.GetCardAttachment(AttachmentNameConstants.InitiateAgentHandoff, CardNameConstants.GenericCard, userLocale, lookupId: AttachmentNameConstants.InitiateAgentHandoff);

                                var response = MessageFactory.Attachment(cardAttachment.Attachment, ssml: AttachmentNameConstants.InitiateAgentHandoff);
                                await stepContext.Context.SendActivityAsync(response, cancellationToken);

                                // Adding data to history cache
                                this.BotResponsesService.CacheMessageInHistory(conversationId, userData, Role.Bot, cardAttachment: cardAttachment);

                                return await stepContext.ReplaceDialogAsync(InitialDialogId, promptMessage, cancellationToken);


                            default:
                                // Adding data to history cache and storing the none intent conversation in Cosmos DB
                                promptMessage = this.BotResponsesService.FetchCachedResponseMessage(BotResponseKeys.TRY_AGAIN).Message;
                                this.BotResponsesService.CacheMessageInHistory(conversationId, userData, Role.Bot, botMessage: promptMessage);
                                Conversation conversation = new();
                                conversation = this.BotResponsesService.GetCachedConversation(conversationId);

                                NoneIntents noneIntents = new()
                                {
                                    NoneIntentQuestion = conversation.ChatHistory.FirstOrDefault(chat => chat.Text == stepContext.Context.Activity.Text).Text,
                                    NoneIntentTimeStamp = conversation.ChatHistory.FirstOrDefault(chat => chat.Text == stepContext.Context.Activity.Text).TimeStamp,
                                    UserName = conversation.UserId,
                                    ConversationId = conversation.ConversationId,
                                    UserChatHistory = JsonConvert.SerializeObject(conversation.ChatHistory),
                                    SentimentLabel = result.SentimentalAnaylysis.Label,
                                    SentimentScore = result.SentimentalAnaylysis.Score
                                };

                                var intentResult = this.DBContext.NoneIntents.Add(noneIntents);
                                this.DBContext.SaveChanges();

                                break;
                        }
                    }
                }
            }

            if ((!string.IsNullOrEmpty(promptMessage) || string.IsNullOrEmpty(stepContext.Context.Activity.Text)) && isOptionsAvailable)
            {
                if (!string.IsNullOrEmpty(promptMessage))
                {
                    // Adding data to history cache
                    this.BotResponsesService.CacheMessageInHistory(conversationId, userData, Role.Bot, botMessage: promptMessage);
                }

                return await stepContext.ReplaceDialogAsync(InitialDialogId, promptMessage, cancellationToken);
            }
            else
            {
                return await stepContext.NextAsync(stepContext, cancellationToken);
            }
        }
        private async Task<DialogTurnResult> EmailStepAsync(WaterfallStepContext stepContext, CancellationToken cancellationToken)
        {

            var conversationId = stepContext.Context.Activity.Conversation.Id;
            var userData = stepContext.Context.GetConversationContext()?.UserData;
            if (userData.Email.IsNullOrEmpty())
            {
                var cardAttachment = this.BotCardsService.GetCardAttachment(AttachmentNameConstants.EndMessageCardWithOutEmailOption, CardNameConstants.GenericCard, userData.Locale, lookupId: AttachmentNameConstants.EndMessageCardWithOutEmailOption);

                var response = MessageFactory.Attachment(cardAttachment.Attachment, ssml: "EndMessage", inputHint: "endmessage");

                // Adding data to history cache
                this.BotResponsesService.CacheMessageInHistory(conversationId, userData, Role.Bot, cardAttachment: cardAttachment);

                //Adding User Question to Cache
                this.BotResponsesService.CacheObject(Constants.UserQuestion, conversationId, stepContext.Context.Activity.Text);

                await stepContext.Context.SendActivityAsync(response, cancellationToken);
                return new DialogTurnResult(DialogTurnStatus.Waiting);
            }
            else
            {
                // Getting Bot Response from Sql Database
                var cardAttachment = this.BotCardsService.GetCardAttachment(AttachmentNameConstants.EndMessageCardWithEmailOption, CardNameConstants.GenericCard, userData.Locale, lookupId: AttachmentNameConstants.EndMessageCardWithEmailOption);

                var response = MessageFactory.Attachment(cardAttachment.Attachment, ssml: "EndMessage", inputHint: "endmessage");

                // Adding data to history cache
                this.BotResponsesService.CacheMessageInHistory(conversationId, userData, Role.Bot, cardAttachment: cardAttachment);

                //Adding User Question to Cache
                this.BotResponsesService.CacheObject(Constants.UserQuestion, conversationId, stepContext.Context.Activity.Text);

                await stepContext.Context.SendActivityAsync(response, cancellationToken);
                return new DialogTurnResult(DialogTurnStatus.Waiting);
            }
        }
        public async Task<DialogTurnResult> RestartOrEndStepAsync(WaterfallStepContext stepContext, CancellationToken cancellationToken)
        {
            var response = stepContext.Context.Activity.Text;
            if (response is null || !string.Equals(response, Constants.EndConversationKey))
            {
                return await stepContext.ReplaceDialogAsync(InitialDialogId, null, cancellationToken);
            }

            return await stepContext.CancelAllDialogsAsync(cancellationToken);
        }
    }
}
