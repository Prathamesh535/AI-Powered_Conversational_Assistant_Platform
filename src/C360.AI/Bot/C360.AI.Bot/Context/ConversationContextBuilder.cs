using C360.AI.Bot.Contracts;
using COE.AI.Common.Contracts.Core;
using COE.AI.Common.Extensions;
using COE.AI.Common.Models;
using COE.AI.Common.Models.Constants;
using COE.AI.Infra.Contracts.Context;
using COE.AI.Services.Core.Configuration;
using Microsoft.Bot.Builder;
using Newtonsoft.Json;

namespace C360.AI.Bot.Context
{
    // This class builds the conversation context model with appropriate data
    public class ConversationContextBuilder : IConversationContextBuilder
    {
        public ConfigurationService ConfigurationService { get; }

        public IUsersService UsersService { get; }

        public IConversationHistoryService ConversationHistoryService { get; }

        private C360UserData _DefaultUserData
        {
            get
            {
                return new C360UserData
                {
                    Locale = ConfigurationService.DefaultLocale,
                    LocationAlpha3 = ConfigurationService.DefaultRegion,
                    CustomerId = UserConstants.DefaultCustomerId,
                };
            }
        }

        public ConversationContextBuilder(ConfigurationService configurationService, IUsersService usersService, IConversationHistoryService conversationHistoryService)
        {
            this.ConfigurationService = configurationService;
            this.UsersService = usersService;
            this.ConversationHistoryService = conversationHistoryService;
        }

        public IConversationContext Build(ITurnContext turnContext)
        {
            var conversationId = turnContext.ConversationId();
            var userData = this.UpdateAndGetUserData(turnContext);
            var conversationHistory = this.GetConversationHistory(turnContext, userData.CustomerId);

            return new ConversationContext(this)
            {
                CurrentConversationId = conversationId,
                UserData = userData,
                ConversationHistory = conversationHistory,
            };
        }

        private C360UserData UpdateAndGetUserData(ITurnContext turnContext)
        {
            var conversationId = turnContext.ConversationId();
            var cachedUserData = this.UsersService.GetUser(conversationId);

            C360UserData userData = null;

            if (turnContext != null && turnContext.Activity != null && turnContext.Activity.ChannelData != null)
            {
                if (turnContext.Activity.ChannelData != null)
                {
                    userData = JsonConvert.DeserializeObject<C360UserData>(turnContext.Activity.ChannelData.ToString());
                }

                if (
                    userData != null &&
                     (
                         cachedUserData == null ||
                         (
                            !string.IsNullOrEmpty(userData.Identifier) &&
                            !string.IsNullOrEmpty(userData.FirstName) &&
                            !string.IsNullOrEmpty(userData.LastName) &&
                            !string.IsNullOrEmpty(userData.LocationAlpha3) &&
                            !string.IsNullOrEmpty(userData.Locale) &&
                            (
                                userData.Identifier != cachedUserData.Identifier ||
                                userData.FirstName != cachedUserData.FirstName ||
                                userData.LocationAlpha3 != cachedUserData.LocationAlpha3 ||
                                userData.Locale != cachedUserData.Locale
                            )
                         )
                     )
                )
                {
                    this.UsersService.SaveUserData(conversationId, userData);
                }
                else
                {
                    userData = cachedUserData;
                }
            }

            return userData ?? this._DefaultUserData;
        }

        private ConversationHistory GetConversationHistory(ITurnContext turnContext, string userId)
        {
            return new ConversationHistory();

            // TODO: This is not necessary right now since we are relying on the front end to send the chat history.
            // However, since this is more versatile and groups users' chat at one place, this might prove to be useful.
            // Uncomment this after fleshing out server-side implementation for recodring the chat history.
            
            //var conversationId = turnContext.ConversationId();
            //if (turnContext == null && string.IsNullOrEmpty(conversationId))
            //{
            //    return new ConversationHistory();
            //}

            //// If the userId is same as the default customer ID, which means
            //// that the user is not logged in, then make the userId null
            //if (userId == Constants.DefaultCustomerId)
            //{
            //    userId = null;
            //}

            //ConversationHistory conversationHistory = this.ConversationHistoryService.GetConversationHistory(conversationId, userId);

            //if (conversationHistory == null)
            //{
            //    conversationHistory = new ConversationHistory
            //    {
            //        CustomerId = userId,
            //        Transcripts = new List<Transcript>
            //        {
            //            new Transcript
            //            {
            //                ConversationId = conversationId,
            //                StartTime = DateTime.UtcNow,
            //            }
            //        }
            //    };

            //    this.ConversationHistoryService.SaveHistory(conversationId, userId, conversationHistory);
            //}

            //return conversationHistory;
        }
    }
}
