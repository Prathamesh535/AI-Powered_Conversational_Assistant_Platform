using C360.AI.Bot.Models;
using C360.AI.Bot.Models.AdaptiveCards;
using COE.AI.Common.Extensions;
using COE.AI.Common.Models;
using COE.AI.Common.Models.Cards;
using COE.AI.Common.Models.Constants;
using COE.AI.Common.Models.Constants.Cards;
using COE.AI.Infra.Contracts.Core;
using COE.AI.Services.Azure.LanguageService.Models;
using COE.AI.Services.Logging;
using Microsoft.AspNetCore.Http;
using Microsoft.Azure.Cosmos.Serialization.HybridRow;
using Microsoft.Bot.Builder;
using Microsoft.Bot.Builder.Dialogs;
using Microsoft.Bot.Schema;
using Newtonsoft.Json;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace C360.AI.Bot.Dialogs
{
    // This Dialog handles the interruption in the middle of a conversation, we can modify how we want to handle the interruptions, 
    // current bot handles the interruption of quitting the chat
    public class CancelAndHelpDialog : ComponentDialog
    {
        private const string CancelMsgText = "Thank you for contacting us, Have a great day!!";

        protected IBotService BotService { get; set; }

        protected IBotResponsesService BotResponsesService { get; set; }

        protected readonly ILogger Logger;

        protected IBotCardAttachmentsService BotCardsService { get; set; }

        public CancelAndHelpDialog(string id, IBotService botService, IBotResponsesService botResponsesService, IBotCardAttachmentsService botCardsService, ILogger logger)
            : base(id)
        {
            this.BotService = botService;
            this.BotResponsesService = botResponsesService;
            this.BotCardsService = botCardsService;
            this.Logger = logger;
        }

        protected override async Task<DialogTurnResult> OnContinueDialogAsync(DialogContext innerDc, CancellationToken cancellationToken = default)
        {
            var result = await InterruptAsync(innerDc, cancellationToken);
            if (result != null)
            {
                return result;
            }
            return await base.OnContinueDialogAsync(innerDc, cancellationToken);
        }

        protected Dictionary<string, string> GetLogTrace(string conversationId, C360UserData userData, Dictionary<string, double> feedbackResult, WaterfallStepContext stepContext)
        {
            if (feedbackResult.First().Key == Constants.YesIntent || feedbackResult.First().Key == Constants.NoIntent)
            {
                // Retreiving Data from Cache
                var userQuestion = this.BotResponsesService.GetCacheObject<string>(Constants.UserQuestion, conversationId);
                var timestamp = this.BotResponsesService.GetCachedConversation(conversationId).ChatHistory
                                    .FirstOrDefault(chat => chat.Text == stepContext.Context.Activity.Text).TimeStamp.ToString();
                Dictionary<string, string> logTrace = new()
                {
                    { Constants.UserEmail, userData?.Email },
                    { Constants.UserQuestion, userQuestion },
                    { Constants.AnswerType, ServiceTypeConstants.LanguageService },
                    { Constants.UserSatisfied, feedbackResult.First().Key },
                    { Constants.DateTime, timestamp },
                };

                return logTrace;
            }

            return null;
        }

        protected void LogTrace(string conversationId, C360UserData userData, Dictionary<string, double> feedbackResult, WaterfallStepContext stepContext)
        {
            var logTrace = this.GetLogTrace(conversationId, userData, feedbackResult, stepContext);
            if (logTrace != null)
            {
                this.Logger.LogTrace("Feedback", logTrace);
            }
        }

        private async Task<DialogTurnResult> InterruptAsync(DialogContext innerDc, CancellationToken cancellationToken)
        {
            if (innerDc.Context.Activity.Type == ActivityTypes.Message)
            {
                var text = innerDc.Context.Activity.Text is null ? "File Uploaded" : innerDc.Context.Activity.Text.ToLowerInvariant();
                text = innerDc.Context.Activity.Text == "HI" ? "HI" : text;
                text = innerDc.Context.Activity.Text == Constants.EmailChatHistoryPDF ? Constants.EmailChatHistoryPDF : text;
                text = innerDc.Context.Activity.Text == Constants.NoActionRequired ? Constants.NoActionRequired : text;
                text = innerDc.Context.Activity.Text == Constants.ClearChatHistory ? Constants.ClearChatHistory : text;
                var userData = innerDc.Context.GetConversationContext()?.UserData;
                var userLocale = userData.Locale;
                // Multiple custom cases for interruptions can be added along with the desired actions to perform for them
                switch (text)
                {
                    case "No, End Chat":
                        var cancelMessage = MessageFactory.Text(CancelMsgText, CancelMsgText, InputHints.IgnoringInput);
                        await innerDc.Context.SendActivityAsync(cancelMessage, cancellationToken);
                        return await innerDc.CancelAllDialogsAsync(cancellationToken);

                    case ControlResponses.LogoutSignal:
                        if (string.Equals(innerDc.ActiveDialog.Id, nameof(SelfServiceDialog)))
                        {
                            return await innerDc.ReplaceDialogAsync(nameof(SelfServiceDialog), null, cancellationToken);
                        }

                        break;

                    case "HI":
                        return await innerDc.ReplaceDialogAsync(nameof(MainDialog), null, cancellationToken);

                    case "start over":
                        innerDc.Context.Activity.Text = "HI";
                        return await innerDc.ReplaceDialogAsync(nameof(MainDialog), null, cancellationToken);
                    case Constants.ClearChatHistory:
                        // Logic to Clear the Chat History
                        return await innerDc.ContinueDialogAsync(cancellationToken);
                    case Constants.NoActionRequired:
                        // No Action Required
                        return await innerDc.ContinueDialogAsync(cancellationToken);
                    case Constants.EmailChatHistoryPDF:
                        //Write the logic to send chat history pdf to email
                        //Send the End message card without the SendChatHistoryPDF value or title
                        
                        return new DialogTurnResult(DialogTurnStatus.Waiting);
                }

            }

            return null;
        }

        protected async Task<DialogTurnResult> FeedbackStepAsync(WaterfallStepContext stepContext, CancellationToken cancellationToken)
        {
            var conversationId = stepContext.Context.Activity.Conversation.Id;
            var userData = stepContext.Context.GetConversationContext()?.UserData;

            // Getting Bot Response from Sql Database
            var cardAttachment = this.BotCardsService.GetCardAttachment(AttachmentNameConstants.RequestFeedback, CardNameConstants.GenericCard, userData.Locale, lookupId: AttachmentNameConstants.RequestFeedback);

            var response = MessageFactory.Attachment(cardAttachment.Attachment, ssml: "Feedback", inputHint: "feedback");
            
            
            // Adding data to history cache
            this.BotResponsesService.CacheMessageInHistory(conversationId, userData, Role.Bot, cardAttachment: cardAttachment);

            //Adding User Question to Cache
            this.BotResponsesService.CacheObject(Constants.UserQuestion, conversationId, stepContext.Context.Activity.Text);

            await stepContext.Context.SendActivityAsync(response, cancellationToken);
            return new DialogTurnResult(DialogTurnStatus.Waiting);
        }

        protected async Task<DialogTurnResult> RestartConversationStepAsync(WaterfallStepContext stepContext, CancellationToken cancellationToken)
        {
            var conversationId = stepContext.Context.Activity.Conversation.Id;
            var userData = stepContext.Context.GetConversationContext()?.UserData;
            var message = stepContext.Context.Activity.Text;

            // Add to history cache
            this.BotResponsesService.CacheMessageInHistory(conversationId, userData, Role.User, message);

            Dictionary<string, double> feedbackResult = await this.BotService.GetFeedbackResult(stepContext.Context, cancellationToken);
            this.LogTrace(conversationId, userData, feedbackResult, stepContext);

            var userResponse = feedbackResult.First().Key;

            var lookupKey = $"{AttachmentNameConstants.RestartConversation}.{userResponse}";

            var cardAttachment = this.BotCardsService.GetCardAttachment(AttachmentNameConstants.RestartConversation, CardNameConstants.GenericCard, userData?.Locale, lookupId: lookupKey);

            // Adding data to history cache
            this.BotResponsesService.CacheMessageInHistory(conversationId, userData, Role.Bot, cardAttachment: cardAttachment);

            var response = MessageFactory.Attachment(cardAttachment.Attachment, ssml: Constants.RestartConversation);

            var responseCard = JsonConvert.DeserializeObject<AdaptiveCard>(response.Attachments[0].Content.ToString());

            if (!string.IsNullOrEmpty(responseCard.Text))
            {
                stepContext.Context.Activity.Text = Constants.EndConversationKey;
                await stepContext.Context.SendActivityAsync(response, cancellationToken);
            }

            return await stepContext.NextAsync(stepContext, cancellationToken);
        }
    }
}
