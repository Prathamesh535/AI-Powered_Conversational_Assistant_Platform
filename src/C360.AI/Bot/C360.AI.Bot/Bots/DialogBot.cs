using C360.AI.Bot.Models;
using COE.AI.Common.Contracts.Core;
using COE.AI.Common.Extensions;
using COE.AI.Common.Models;
using COE.AI.Infra.Contracts.Core;
using Microsoft.Bot.Builder;
using Microsoft.Bot.Builder.Dialogs;
using Microsoft.Bot.Schema;
using Microsoft.Extensions.Logging;
using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace C360.AI.Bot.Bots
{
    // This IBot implementation can run any type of Dialog. The use of type parameterization is to allows multiple different bots
    // to be run at different endpoints within the same project. This can be achieved by defining distinct Controller types
    // each with dependency on distinct IBot types, this way ASP Dependency Injection can glue everything together without ambiguity.
    // The ConversationState is used by the Dialog system. The UserState isn't, however, it might have been used in a Dialog implementation,
    // and the requirement is that all BotState objects are saved at the end of a turn.
    public class DialogBot<T> : ActivityHandler
        where T : Dialog
    {
        protected readonly Dialog Dialog;
        protected readonly BotState ConversationState;
        protected readonly BotState UserState;
        protected readonly ILogger Logger;

        public IBotResponsesService BotResponsesService { get; set; }

        public IConversationHistoryService ConversationHistoryService { get; }

        public DialogBot(ConversationState conversationState, UserState userState, T dialog, ILogger<DialogBot<T>> logger,
            IBotResponsesService botResponsesService, IConversationHistoryService conversationHistoryService)
        {
            ConversationState = conversationState;
            UserState = userState;
            Dialog = dialog;
            Logger = logger;
            this.BotResponsesService = botResponsesService;
            this.ConversationHistoryService = conversationHistoryService;
        }

        // All the activities that comes to the bot are passed through this method
        public override async Task OnTurnAsync(ITurnContext turnContext, CancellationToken cancellationToken = default(CancellationToken))
        {
            await base.OnTurnAsync(turnContext, cancellationToken);

            // Save any state changes that might have occurred during the turn.
            await ConversationState.SaveChangesAsync(turnContext, false, cancellationToken);
            await UserState.SaveChangesAsync(turnContext, false, cancellationToken);
        }

        // All the message activities coming to the bot are handled in this method
        protected override async Task OnMessageActivityAsync(ITurnContext<IMessageActivity> turnContext, CancellationToken cancellationToken)
        {
            // turnContext contains all the details of the conversation sent to the bot from user
            var conversationId = turnContext.ConversationId();
            var message = turnContext.Activity.Text;
            var userData = turnContext.GetConversationContext()?.UserData;
            var userId = userData?.Identifier;

            string liveChatRequest = null;
            string[] crmKeyWords = new[] {""};
            crmKeyWords = Constants.CrmKeyWords.Split(' ');
            string[] brightPatternKeywords = new[] {""};
            brightPatternKeywords = Constants.BrightPatternKeyWords.Split(' ');

            // The condition below is used to determine the live chat service requested by the user via speech functionality or via text message
            // TODO: Refactor this to connect to CRM seamlessly.
            if (!string.IsNullOrEmpty(message))
            {
                liveChatRequest = crmKeyWords.All( word => message.ToUpperInvariant().Contains(word.ToUpperInvariant())) ?
                    "CRM"
                    :
                    brightPatternKeywords.All(word => message.ToUpperInvariant().Contains(word.ToUpperInvariant())) ?
                        "BrightPattern"
                        :
                        null;
            }

            // TODO: Test this part thoroughly.
            //if (!string.IsNullOrEmpty(liveChatRequest))
            //{
            //    turnContext.Activity.Text = liveChatRequest == "CRM" ?
            //        Constants.CrmChatRequest
            //        :
            //        Constants.BrightPatternChatRequest;
            //}

            // TODO: Figure out a way to deduce the sender and recipient.
            Message response = new Message
            {
                MessageText = message ?? "File Uploaded",
                Timestamp = DateTime.UtcNow,
            };

            // TODO: This is not necessary right now since we are relying on the front end to send the chat history.
            // However, since this is more versatile and groups users' chat at one place, this might prove to be useful.
            // Uncomment this after fleshing out server-side implementation for recodring the chat history.
            ////this.ConversationHistoryService.AddTranscript(conversationId, userId, response);

            Logger.LogInformation("Running dialog with Message Activity.");

            // Run the Dialog with the new message Activity.
            await Dialog.RunAsync(turnContext, ConversationState.CreateProperty<DialogState>("DialogState"), cancellationToken);
        }
    }
}
