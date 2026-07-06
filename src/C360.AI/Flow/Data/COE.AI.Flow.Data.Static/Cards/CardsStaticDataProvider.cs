using COE.AI.Common.Models;
using COE.AI.Common.Models.Cards;
using COE.AI.Common.Models.Constants;
using COE.AI.Common.Models.Constants.Cards;
using COE.AI.Infra.Models.Core;
using System.Collections.Generic;

namespace COE.AI.Flow.Data.Static.Cards
{
    public class CardsStaticDataProvider
    {
        public static List<BotCard> GetStaticCardData()
        {
            var cards = new List<BotCard>
            {
                new BotCard
                {
                    Id = 1,
                    Name = CardNameConstants.GenericCard,
                    Description = "This card is for all types of purposes such as showing FAQ result, restarting conversation, etc.",
                    Template = @"
                        {
                          'type': 'AdaptiveCard',
                          'body': [
                            {
                              'type': 'TextBlock',
                              'text': '${message}',
                              'wrap': true
                            }
                          ],
                          'actions': '${actions}',
                          '$schema': 'http://adaptivecards.io/schemas/adaptive-card.json',
                          'version': '1.1'
                        }
                    ",
                },
                new BotCard
                {
                    Id = 2,
                    Name = CardNameConstants.ConfirmLiveChatCard,
                    Description = "This card is for letting the user know that they are going to connect to an agent, as well as sending the signal to the front-end to trigger the appropriate live chat channel.",
                    Template = @"
                        {
                          'type': 'AdaptiveCard',
                          'body': [
                            {
                              'type': 'TextBlock',
                              'text': '${message}',
                              'wrap': true
                            }
                          ],
                          '$schema': 'http://adaptivecards.io/schemas/adaptive-card.json',
                          'version': '1.1',
                          'cardType': 'callingAgent',
                          'connectToAgent': true,
                          'agentType': '${agentType}'
                        }
                    ",
                },
                new BotCard
                {
                    Id = 3,
                    Name = CardNameConstants.FileUploadSuccessCard,
                    Description = "This card is for showing the user the confirmation of file upload and letting them download the attachment to preview.",
                    Template = @"
                        {
                          'type': 'AdaptiveCard',
                          'body': [
                            {
                              'type': 'TextBlock',
                              'size': 'Medium',
                              'weight': 'Bolder',
                              'text': '${message}'
                            },
                            {
                              'type': 'TextBlock',
                              'weight': 'Bolder',
                              'text': '${actionHint}',
                              'wrap': true
                            },
                            {
                              'type': 'ColumnSet',
                              'columns': [
                                {
                                  'type': 'Column',
                                  'items': [
                                    {
                                      'type': 'Image',
                                      'style': 'Person',
                                      'url': 'https://icon-library.com/images/37-512_6591.png',
                                      'size': 'Small',
                                      'selectAction': {
                                        'type': 'Action.OpenUrl',
                                        'url': '${url}'
                                      }
                                    }
                                  ],
                                  'width': 'auto'
                                },
                                {
                                  'type': 'Column',
                                  'items': [
                                    {
                                      'type': 'TextBlock',
                                      'weight': 'Lighter',
                                      'text': '${name}',
                                      'wrap': true,
                                      'selectAction': {
                                        'type': 'Action.OpenUrl',
                                        'url': '${url}'
                                      }
                                    }
                                  ],
                                  'width': 'stretch'
                                }
                              ]
                            }
                          ],
                          '$schema': 'http://adaptivecards.io/schemas/adaptive-card.json',
                          'version': '1.1',
                          'cardType': 'fileUploadSuccess',
                          'selectAction': {
                            'type': 'Action.OpenUrl',
                            'url': '${url}'
                          }
                        }
                    "
                },
                new BotCard
                {
                    Id = 4,
                    Name = CardNameConstants.StepResultCard,
                    Description = "This card is for showing the results of Steps in the ConversationFlow used for self-service workflows",
                    Template = @"
                        {
                          'type': 'AdaptiveCard',
                          'body': [
                            {
                              'type': 'TextBlock',
                              'text': '${message}',
                              'wrap': true
                            }
                          ],
                          '$schema': 'http://adaptivecards.io/schemas/adaptive-card.json',
                          'version': '1.1',
                          'cardType': '${cardType}',
                          'cardObject': '${cardObject}'
                        }
                    ",
                },
                new BotCard
                {
                    Id = 5,
                    Name = CardNameConstants.RedirectUserCard,
                    Description = "This card is used to signal the front-end to redirect the user the given URL.",
                    Template = @"
                        {
                          'type': 'AdaptiveCard',
                          'body': [
                            {
                              'type': 'TextBlock',
                              'text': '${message}',
                              'wrap': true
                            }
                          ],
                          '$schema': 'http://adaptivecards.io/schemas/adaptive-card.json',
                          'version': '1.1',
                          'cardType': 'redirectUser',
                          'route': '${route}'
                        }
                    ",
                },
            };

            return cards;
        }

        public static List<BotCardAction> GetBotCardActions()
        {
            return new List<BotCardAction>
            {
                new BotCardAction
                {
                    Id = 1,
                    LookupId = AttachmentNameConstants.InitiateAgentHandoff,
                    LocaleCode = "en-TT",
                    Title = "Contact Us: Life, Pension & Health",
                    Value = "crm_d365_tt_gloc",
                    Type = CardActionConstants.SubmitAction,
                },
                new BotCardAction
                {
                    Id = 2,
                    LookupId = AttachmentNameConstants.InitiateAgentHandoff,
                    LocaleCode = "en-TT",
                    Title = "Contact Us: Motor & Home",
                    Value = "livechat_tt_ggil",
                    Type = CardActionConstants.SubmitAction,
                },
                new BotCardAction
                {
                    Id = 3,
                    LookupId = AttachmentNameConstants.InitiateAgentHandoff,
                    LocaleCode = "en-TT",
                    Title = "Contact Us: Investment",
                    Type = CardActionConstants.SubmitAction,
                },
                new BotCardAction
                {
                    Id = 4,
                    LookupId = AttachmentNameConstants.InitiateAgentHandoff,
                    LocaleCode = "en-JM",
                    Title = "Contact Us for Claims",
                    Value = "crm_d365_jm_ggijl_claims",
                    Type = CardActionConstants.SubmitAction,
                },
                new BotCardAction
                {
                    Id = 5,
                    LookupId = AttachmentNameConstants.InitiateAgentHandoff,
                    LocaleCode = "en-JM",
                    Title = "Contact Us for Insurance",
                    Value = "crm_d365_jm_ggijl_uw",
                    Type = CardActionConstants.SubmitAction,
                },
                new BotCardAction
                {
                    Id = 6,
                    LookupId = AttachmentNameConstants.RequestFeedback,
                    LocaleCode = "en",
                    Type = CardActionConstants.SubmitAction,
                    Title = "Yes",
                    Value = "yes",
                },
                new BotCardAction
                {
                    Id = 7,
                    LookupId = AttachmentNameConstants.RequestFeedback,
                    LocaleCode = "en",
                    Type = CardActionConstants.SubmitAction,
                    Title = "No",
                    Value = "no",
                },
                new BotCardAction
                {
                    Id = 8,
                    LookupId = AttachmentNameConstants.RequestFeedback,
                    LocaleCode = "en",
                    Type = CardActionConstants.SubmitAction,
                    Title = "Start Over",
                    Value = "startOver"
                },
                new BotCardAction
                {
                    Id = 9,
                    LookupId = AttachmentNameConstants.LoginPrompt,
                    LocaleCode = "en",
                    Type = CardActionConstants.SubmitAction,
                    Title = "Login",
                    Value = "Login",
                },
                new BotCardAction 
                { 
                    Id = 10,
                    LookupId = AttachmentNameConstants.EndMessageCardWithEmailOption, 
                    LocaleCode = "en",
                    Type = CardActionConstants.SubmitAction,
                    Title =  "Email Chat History PDF",
                    Value = "EmailChatHistoryPDF"
                },
                new BotCardAction
                {
                    Id = 11,
                    LookupId = AttachmentNameConstants.EndMessageCardWithEmailOption,
                    LocaleCode = "en",
                    Type = CardActionConstants.SubmitAction,
                    Title = "No Action Required",
                    Value = "NoActionRequired"
                },
                new BotCardAction
                {
                    Id = 12,
                    LookupId = AttachmentNameConstants.EndMessageCardWithEmailOption,
                    LocaleCode = "en",
                    Type = CardActionConstants.SubmitAction,
                    Title = "Clear Chat History",
                    Value = "ClearChatHistory"
                },
                new BotCardAction
                {
                    Id = 13,
                    LookupId = AttachmentNameConstants.EndMessageCardWithOutEmailOption,
                    LocaleCode = "en",
                    Type = CardActionConstants.SubmitAction,
                    Title = "No Action Required",
                    Value = "NoActionRequired"
                },
                new BotCardAction
                {
                    Id = 14,
                    LookupId = AttachmentNameConstants.EndMessageCardWithOutEmailOption,
                    LocaleCode = "en",
                    Type = CardActionConstants.SubmitAction,
                    Title = "Clear Chat History",
                    Value = "ClearChatHistory"
                },
            };
        }
        public static List<BotResponse> GetBotResponses()
        {
            return new List<BotResponse>
            {
                new BotResponse
                {
                    Id = 1,
                    Key = BotResponseKeys.SELECT_OPTION,
                    Message = "Please select an option from above to know more.",
                    Language = "en"
                },
                new BotResponse
                {
                    Id = 2,
                    Key = BotResponseKeys.TRY_AGAIN,
                    Message = "Sorry, I didn't understand. Please try again",
                    Language = "en"
                },
                new BotResponse
                {
                    Id = 3,
                    Key = BotResponseKeys.ASK_FEEDBACK,
                    Message = "Did that help solve your query?",
                    Language = "en"
                },
                new BotResponse
                {
                    Id = 4,
                    Key = BotResponseKeys.LOGIN_PROMPT,
                    Message = "You need to log into the application to register a claim.",
                    Language = "en"
                },
                new BotResponse
                {
                    Id = 5,
                    Key = BotResponseKeys.POSITIVE_FEEDBACK,
                    Message = "Thank you for the feedback, Hope you enjoyed the conversation!",
                    Language = "en"
                },
                new BotResponse
                {
                    Id = 6,
                    Key = BotResponseKeys.NEGATIVE_FEEDBACK,
                    Message = "Thanks for sharing your feedback. We're sorry your experience didn't match your expectations.      Please feel free to reach out to our Customer Service department at the following numbers :      1. Trinidad & Tobago: 868-877-LIFE (5433) from Monday to Friday between 7:30 am - 4:30 pm      2. Barbados: 246-430-4637 from Monday to Friday between 8:15 am - 4:30 pm",
                    Language = "en"
                },
                new BotResponse
                {
                    Id = 7,
                    Key = BotResponseKeys.INVALID_ATTACHMENT,
                    Message = "Please Upload an image or a pdf file",
                    Language = "en"
                },
                new BotResponse
                {
                    Id = 8,
                    Key = BotResponseKeys.BOT_ERROR,
                    Message = "We apologize, we ran into an issue. Can you please ask again?",
                    Language = "en"
                },
                new BotResponse
                {
                    Id = 9,
                    Key = BotResponseKeys.CONNECTING_AGENT,
                    Message = "Connecting you with an agent...",
                    Language = "en"
                },
                new BotResponse
                {
                    Id = 10,
                    Key = BotResponseKeys.LIVE_CHAT_TYPE,
                    Message = "What do you want to chat about?",
                    Language = "en"
                },
                new BotResponse
                {
                    Id = 11,
                    Key = BotResponseKeys.MOTOR_CLAIM_REDIRECT,
                    Message = "Redirecting you to Motor Claim Page",
                    Language = "en"
                },
                new BotResponse
                {
                    Id = 12,
                    Key = BotResponseKeys.HEALTH_CLAIM_REDIRECT,
                    Message = "Redirecting you to Health Claim Page",
                    Language = "en"
                },
                new BotResponse
                {
                    Id = 13,
                    Key = BotResponseKeys.HOME_CLAIM_REDIRECT,
                    Message = "Redirecting you to Home Claim Page",
                    Language = "en"
                },
                new BotResponse
                {
                    Id = 14,
                    Key = BotResponseKeys.SKIP_UPLOAD_IMAGE,
                    Message = "No attachments received, proceeding with next steps.",
                    Language = "en"
                },
                new BotResponse
                {
                    Id = 15,
                    Key = BotResponseKeys.NUMBER_VALIDATION_FAIL_1_20,
                    Message = "Please make sure you entered a valid Number and within range of 1 to 20",
                    Language = "en"
                },
                new BotResponse
                {
                    Id = 16,
                    Key = BotResponseKeys.EMAIL_VALIDATION_FAIL,
                    Message = "The email you entered is not valid, please enter a valid email.",
                    Language = "en"
                },
                new BotResponse
                {
                    Id = 17,
                    Key = BotResponseKeys.CONVERSATION_TIMEOUT,
                    Message = "Your chat session has expired. Please refresh the page and start again.",
                    Language = "en"
                },
                new BotResponse
                {
                    Id = 18,
                    Key = BotResponseKeys.CHAT_HISTORY_CLEARED,
                    Message = "The chat history has been successfully deleted.",
                    Language = "en"
                },
                new BotResponse
                {
                    Id = 19,
                    Key = BotResponseKeys.EMAIL_SENT,
                    Message = "The chat history PDF has been successfully sent to the email.",
                    Language = "en"
                }
            };
        }
        public static List<BotCardEntity> GetBotCardEntities()
        {
            return new List<BotCardEntity>
            {
                new BotCardEntity
                {
                    Id = 1,
                    LocaleCode= "en-TT",
                    LookupId = $"{AttachmentNameConstants.RestartConversation}.Yes",
                    Key = "message",
                    Value = "Thank you for the feedback, hope you enjoyed the conversation!",
                    Type = CardEntityType.Predefined,
                },
                new BotCardEntity
                {
                    Id = 2,
                    LocaleCode= "en-TT",
                    LookupId = $"{AttachmentNameConstants.RestartConversation}.No",
                    Key = "message",
                    Value = "Thanks for sharing your feedback. We're sorry your experience didn't match your expectations.  \r\n  Please feel free to reach out to our Customer Service department at the following numbers :  \r\n  1. Trinidad & Tobago: 868-877-LIFE (5433) from Monday to Friday between 7:30 am - 4:30 pm  \r\n  2. Barbados: 246-430-4637 from Monday to Friday between 8:15 am - 4:30 pm",
                    Type = CardEntityType.Predefined,
                },
                new BotCardEntity
                {
                    Id = 3,
                    LocaleCode = "en-TT",
                    LookupId = AttachmentNameConstants.InitiateAgentHandoff,
                    Key = "message",
                    Type = CardEntityType.Predefined,
                    Value = "What do you want to chat about?",
                },
                new BotCardEntity
                {
                    Id = 4,
                    LocaleCode = "en-JM",
                    LookupId = AttachmentNameConstants.InitiateAgentHandoff,
                    Key = "message",
                    Type = CardEntityType.Predefined,
                    Value = "What do you want to chat about?",
                },
                new BotCardEntity
                {
                    Id = 5,
                    LocaleCode = "en-TT",
                    LookupId = CardNameConstants.ConfirmLiveChatCard,
                    Key = "message",
                    Type = CardEntityType.Predefined,
                    Value = "Connecting you with an agent...",
                },
                new BotCardEntity
                {
                    Id = 6,
                    LocaleCode = "en-JM",
                    LookupId = CardNameConstants.ConfirmLiveChatCard,
                    Key = "message",
                    Type = CardEntityType.Predefined,
                    Value = "Connecting you with an agent...",
                },
                new BotCardEntity
                {
                    Id = 7,
                    LookupId = AttachmentNameConstants.RequestFeedback,
                    Value = "Did that help solve your query?",
                    LocaleCode = "en",
                    Key = "message",
                    Type = CardEntityType.Predefined,
                },
                new BotCardEntity
                {
                    Id = 8,
                    LookupId = AttachmentNameConstants.LoginPrompt,
                    Value = "You need to log into the application to register a claim.",
                    LocaleCode = "en",
                    Key = "message",
                    Type = CardEntityType.Predefined,
                },
                new BotCardEntity
                {
                    Id = 9,
                    LookupId = AttachmentNameConstants.ConversationTimeout,
                    Value = "Your chat session has expired. Please refresh the page and start again.",
                    LocaleCode = "en",
                    Key = "message",
                    Type = CardEntityType.Predefined,
                },
                new BotCardEntity
                {
                    Id = 10,
                    LookupId = AttachmentNameConstants.FileUploadSuccess,
                    Value = "Upload successful",
                    LocaleCode = "en",
                    Key = "message",
                    Type = CardEntityType.Predefined,
                },
                new BotCardEntity
                {
                    Id = 11,
                    LookupId = AttachmentNameConstants.FileUploadSuccess,
                    Value = "Click on the file to download",
                    LocaleCode = "en",
                    Key = "actionHint",
                    Type = CardEntityType.Predefined,
                },
                new BotCardEntity
                {
                    Id = 12,
                    LookupId = AttachmentNameConstants.EndMessageCardWithEmailOption,
                    Value = "Please choose an option from the list below.",
                    LocaleCode = "en",
                    Key = "message",
                    Type = CardEntityType.Predefined,
                },
                new BotCardEntity
                {
                    Id = 13,
                    LookupId = AttachmentNameConstants.EndMessageCardWithOutEmailOption,
                    Value = "Please choose an option from the list below.",
                    LocaleCode = "en",
                    Key = "message",
                    Type = CardEntityType.Predefined,
                },

            };
        }
    }
}
