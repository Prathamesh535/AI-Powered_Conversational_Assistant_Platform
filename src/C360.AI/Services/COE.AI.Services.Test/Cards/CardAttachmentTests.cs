using COE.AI.Common.Models.Constants.Cards;
using COE.AI.Infra.Contracts.Caching;
using COE.AI.Infra.Data.SQL;
using COE.AI.Services.Core.Cards;
using COE.AI.Services.Core.Configuration;
using COE.AI.Services.Test.Providers;
using Microsoft.Bot.Schema;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Nodes;

namespace COE.AI.Services.Test.Cards
{
    [TestClass]
    public class CardAttachmentTests : ServicesTestBase
    {
        private ICacheProvider _cacheProvider;

        private BotDBContext _botDBContext;

        private BotCardsService _botCardService;

        private BotCardAttachmentsService _botCardAttachmentsService;

        private readonly string _defaultlocale;

        public CardAttachmentTests()
        {
            this._cacheProvider = this.GetService<ICacheProvider>();
            this._defaultlocale = this.configurationService.DefaultLocale;
            this._botDBContext = new BotDBContext(GetOptions(this.sqlConnectionString));
            this._botCardService = new BotCardsService(this._botDBContext, this._cacheProvider, this.configurationService);
            this._botCardAttachmentsService = new BotCardAttachmentsService(this._botDBContext, this._cacheProvider, this._botCardService, this.configurationService);
        }

        [TestMethod]
        public void TestCallAgentAttachment()
        {
            string locale = "en-TT";
            var cardAttachment = this._botCardAttachmentsService.GetCardAttachment(AttachmentNameConstants.InitiateAgentHandoff, CardNameConstants.GenericCard, locale, lookupId: AttachmentNameConstants.InitiateAgentHandoff);
            Assert.IsNotNull(cardAttachment);
            Assert.IsNotNull(cardAttachment.Card);
            Assert.IsNotNull(cardAttachment.Attachment);
            var cardActions = cardAttachment.Card.Actions.ToArray();
            var attachmentActions = JObject.Parse(cardAttachment.Attachment.Content.ToString());
            Assert.AreEqual(cardAttachment.Card.Actions.Count(), attachmentActions["actions"].Count());
            for (int i = 0; i <= attachmentActions["actions"].Count() - 1; i++)
            {
                Assert.AreEqual(cardActions[i].Id, attachmentActions["actions"][i]["id"]);
                Assert.AreEqual(cardActions[i].LookupId, attachmentActions["actions"][i]["lookupId"]);
                Assert.AreEqual(cardActions[i].LocaleCode, attachmentActions["actions"][i]["localeCode"]);
                if (!string.IsNullOrWhiteSpace(cardActions[i].Type))
                {
                    Assert.AreEqual(cardActions[i].Type, attachmentActions["actions"][i]["type"]);
                }
                if (!string.IsNullOrWhiteSpace(cardActions[i].Text))
                {
                    Assert.AreEqual(cardActions[i].Text, attachmentActions["actions"][i]["text"]);
                }
                if (!string.IsNullOrWhiteSpace(cardActions[i].Title))
                {
                    Assert.AreEqual(cardActions[i].Title, attachmentActions["actions"][i]["title"]);
                }
                if (!string.IsNullOrWhiteSpace(cardActions[i].Value))
                {
                    Assert.AreEqual(cardActions[i].Value, attachmentActions["actions"][i]["value"]);
                }
                if (!string.IsNullOrWhiteSpace(cardActions[i].ImageUrl))
                {
                    Assert.AreEqual(cardActions[i].ImageUrl, attachmentActions["actions"][i]["imageUrl"]);
                }
                if (!string.IsNullOrWhiteSpace(cardActions[i].DisplayText))
                {
                    Assert.AreEqual(cardActions[i].DisplayText, attachmentActions["actions"][i]["displayText"]);
                }
            }
            this._cacheProvider.RemoveAll();

            locale = "en-JM";
            cardAttachment = this._botCardAttachmentsService.GetCardAttachment(AttachmentNameConstants.InitiateAgentHandoff, CardNameConstants.GenericCard, locale, lookupId: AttachmentNameConstants.InitiateAgentHandoff);
            Assert.IsNotNull(cardAttachment);
            Assert.IsNotNull(cardAttachment.Card);
            Assert.IsNotNull(cardAttachment.Attachment);
            cardActions = cardAttachment.Card.Actions.ToArray();
            attachmentActions = JObject.Parse(cardAttachment.Attachment.Content.ToString());
            Assert.AreEqual(cardAttachment.Card.Actions.Count(), attachmentActions["actions"].Count());
            for (int i = 0; i <= attachmentActions["actions"].Count() - 1; i++)
            {
                Assert.AreEqual(cardActions[i].Id, attachmentActions["actions"][i]["id"]);
                Assert.AreEqual(cardActions[i].LookupId, attachmentActions["actions"][i]["lookupId"]);
                Assert.AreEqual(cardActions[i].LocaleCode, attachmentActions["actions"][i]["localeCode"]);
                if (!string.IsNullOrWhiteSpace(cardActions[i].Type))
                {
                    Assert.AreEqual(cardActions[i].Type, attachmentActions["actions"][i]["type"]);
                }
                if (!string.IsNullOrWhiteSpace(cardActions[i].Text))
                {
                    Assert.AreEqual(cardActions[i].Text, attachmentActions["actions"][i]["text"]);
                }
                if (!string.IsNullOrWhiteSpace(cardActions[i].Title))
                {
                    Assert.AreEqual(cardActions[i].Title, attachmentActions["actions"][i]["title"]);
                }
                if (!string.IsNullOrWhiteSpace(cardActions[i].Value))
                {
                    Assert.AreEqual(cardActions[i].Value, attachmentActions["actions"][i]["value"]);
                }
                if (!string.IsNullOrWhiteSpace(cardActions[i].ImageUrl))
                {
                    Assert.AreEqual(cardActions[i].ImageUrl, attachmentActions["actions"][i]["imageUrl"]);
                }
                if (!string.IsNullOrWhiteSpace(cardActions[i].DisplayText))
                {
                    Assert.AreEqual(cardActions[i].DisplayText, attachmentActions["actions"][i]["displayText"]);
                }
            }
            this._cacheProvider.RemoveAll();
        }

        [TestMethod]
        public void TestFeedbackRequestAttachment()
        {
            string locale = "en-TT";
            var cardAttachment = this._botCardAttachmentsService.GetCardAttachment(AttachmentNameConstants.RequestFeedback, CardNameConstants.GenericCard, locale, lookupId: AttachmentNameConstants.RequestFeedback);
            Assert.IsNotNull(cardAttachment);
            Assert.IsNotNull(cardAttachment.Card);
            Assert.IsNotNull(cardAttachment.Attachment);
            var cardActions = cardAttachment.Card.Actions.ToArray();
            var attachmentActions = JObject.Parse(cardAttachment.Attachment.Content.ToString());
            Assert.AreEqual(cardAttachment.Card.Actions.Count(), attachmentActions["actions"].Count());
            for (int i = 0; i <= attachmentActions["actions"].Count() - 1; i++)
            {
                Assert.AreEqual(cardActions[i].Id, attachmentActions["actions"][i]["id"]);
                Assert.AreEqual(cardActions[i].LookupId, attachmentActions["actions"][i]["lookupId"]);
                Assert.AreEqual(cardActions[i].LocaleCode, attachmentActions["actions"][i]["localeCode"]);
                if (!string.IsNullOrWhiteSpace(cardActions[i].Type))
                {
                    Assert.AreEqual(cardActions[i].Type, attachmentActions["actions"][i]["type"]);
                }
                if (!string.IsNullOrWhiteSpace(cardActions[i].Text))
                {
                    Assert.AreEqual(cardActions[i].Text, attachmentActions["actions"][i]["text"]);
                }
                if (!string.IsNullOrWhiteSpace(cardActions[i].Title))
                {
                    Assert.AreEqual(cardActions[i].Title, attachmentActions["actions"][i]["title"]);
                }
                if (!string.IsNullOrWhiteSpace(cardActions[i].Value))
                {
                    Assert.AreEqual(cardActions[i].Value, attachmentActions["actions"][i]["value"]);
                }
                if (!string.IsNullOrWhiteSpace(cardActions[i].ImageUrl))
                {
                    Assert.AreEqual(cardActions[i].ImageUrl, attachmentActions["actions"][i]["imageUrl"]);
                }
                if (!string.IsNullOrWhiteSpace(cardActions[i].DisplayText))
                {
                    Assert.AreEqual(cardActions[i].DisplayText, attachmentActions["actions"][i]["displayText"]);
                }
            }
            this._cacheProvider.RemoveAll();

            locale = "en-JM";
            cardAttachment = this._botCardAttachmentsService.GetCardAttachment(AttachmentNameConstants.RequestFeedback, CardNameConstants.GenericCard, locale, lookupId: AttachmentNameConstants.RequestFeedback);
            Assert.IsNotNull(cardAttachment);
            Assert.IsNotNull(cardAttachment.Card);
            Assert.IsNotNull(cardAttachment.Attachment);
            cardActions = cardAttachment.Card.Actions.ToArray();
            attachmentActions = JObject.Parse(cardAttachment.Attachment.Content.ToString());
            Assert.AreEqual(cardAttachment.Card.Actions.Count(), attachmentActions["actions"].Count());
            for (int i = 0; i <= attachmentActions["actions"].Count() - 1; i++)
            {
                Assert.AreEqual(cardActions[i].Id, attachmentActions["actions"][i]["id"]);
                Assert.AreEqual(cardActions[i].LookupId, attachmentActions["actions"][i]["lookupId"]);
                Assert.AreEqual(cardActions[i].LocaleCode, attachmentActions["actions"][i]["localeCode"]);
                if (!string.IsNullOrWhiteSpace(cardActions[i].Type))
                {
                    Assert.AreEqual(cardActions[i].Type, attachmentActions["actions"][i]["type"]);
                }
                if (!string.IsNullOrWhiteSpace(cardActions[i].Text))
                {
                    Assert.AreEqual(cardActions[i].Text, attachmentActions["actions"][i]["text"]);
                }
                if (!string.IsNullOrWhiteSpace(cardActions[i].Title))
                {
                    Assert.AreEqual(cardActions[i].Title, attachmentActions["actions"][i]["title"]);
                }
                if (!string.IsNullOrWhiteSpace(cardActions[i].Value))
                {
                    Assert.AreEqual(cardActions[i].Value, attachmentActions["actions"][i]["value"]);
                }
                if (!string.IsNullOrWhiteSpace(cardActions[i].ImageUrl))
                {
                    Assert.AreEqual(cardActions[i].ImageUrl, attachmentActions["actions"][i]["imageUrl"]);
                }
                if (!string.IsNullOrWhiteSpace(cardActions[i].DisplayText))
                {
                    Assert.AreEqual(cardActions[i].DisplayText, attachmentActions["actions"][i]["displayText"]);
                }
            }
            this._cacheProvider.RemoveAll();
        }

        [TestMethod]
        public void TestRestartConversationAttachment()
        {
            string locale = "en-TT";
            var cardAttachment = this._botCardAttachmentsService.GetCardAttachment(AttachmentNameConstants.RestartConversation, CardNameConstants.GenericCard, locale, lookupId: AttachmentNameConstants.RestartConversation);
            Assert.IsNotNull(cardAttachment);
            Assert.IsNotNull(cardAttachment.Card);
            Assert.IsNotNull(cardAttachment.Attachment);
            var attachmentActions = JObject.Parse(cardAttachment.Attachment.Content.ToString());
            Assert.AreEqual(cardAttachment.Card.Actions.Count(), attachmentActions["actions"].Count());
            this._cacheProvider.RemoveAll();

            locale = "en-JM";
            cardAttachment = this._botCardAttachmentsService.GetCardAttachment(AttachmentNameConstants.RestartConversation, CardNameConstants.GenericCard, locale, lookupId: AttachmentNameConstants.RestartConversation);
            Assert.IsNotNull(cardAttachment);
            Assert.IsNotNull(cardAttachment.Card);
            Assert.IsNotNull(cardAttachment.Attachment);
            attachmentActions = JObject.Parse(cardAttachment.Attachment.Content.ToString());
            Assert.AreEqual(cardAttachment.Card.Actions.Count(), attachmentActions["actions"].Count());
            this._cacheProvider.RemoveAll();
        }

        [TestMethod]
        public void TestConfirmLiveChatAttachment()
        {
            string locale = "en-TT";
            var cardAttachment = this._botCardAttachmentsService.GetCardAttachment(AttachmentNameConstants.ConfirmLiveChat, CardNameConstants.ConfirmLiveChatCard, locale, lookupId: AttachmentNameConstants.ConfirmLiveChat);
            Assert.IsNotNull(cardAttachment);
            Assert.IsNotNull(cardAttachment.Card);
            Assert.IsNotNull(cardAttachment.Attachment);
            var attachmentActions = JObject.Parse(cardAttachment.Attachment.Content.ToString());
            Assert.AreEqual("Connecting you with an agent...", attachmentActions["body"][0]["text"]);
            this._cacheProvider.RemoveAll();

            locale = "en-JM";
            cardAttachment = this._botCardAttachmentsService.GetCardAttachment(AttachmentNameConstants.ConfirmLiveChat, CardNameConstants.ConfirmLiveChatCard, locale, lookupId: AttachmentNameConstants.ConfirmLiveChat);
            Assert.IsNotNull(cardAttachment);
            Assert.IsNotNull(cardAttachment.Card);
            Assert.IsNotNull(cardAttachment.Attachment);
            attachmentActions = JObject.Parse(cardAttachment.Attachment.Content.ToString());
            Assert.AreEqual("Connecting you with an agent...", attachmentActions["body"][0]["text"]);
            this._cacheProvider.RemoveAll();
        }

        [TestMethod]
        public void TestFileUploadSuccessAttachment()
        {
            var attachmentAndData = MockDataProvider.GetMockAttachmentData();
            var data = attachmentAndData.Item2;

            string locale = "en-TT";
            var cardAttachment = this._botCardAttachmentsService.GetCardAttachment(AttachmentNameConstants.FileUploadSuccess, CardNameConstants.FileUploadSuccessCard, locale, data, lookupId: AttachmentNameConstants.FileUploadSuccess);
            Assert.IsNotNull(cardAttachment);
            Assert.IsNotNull(cardAttachment.Card);
            Assert.IsNotNull(cardAttachment.Attachment);
            var attachmentActions = JObject.Parse(cardAttachment.Attachment.Content.ToString());
            var attachmentActionsBody = attachmentActions["body"][2]["columns"][0]["items"][0]["selectAction"]["url"];
            Assert.AreEqual(cardAttachment.Card.Entities[2].Value, attachmentActionsBody.ToString());
            this._cacheProvider.RemoveAll();

            locale = "en-JM";
            cardAttachment = this._botCardAttachmentsService.GetCardAttachment(AttachmentNameConstants.FileUploadSuccess, CardNameConstants.FileUploadSuccessCard, locale, data, lookupId: AttachmentNameConstants.FileUploadSuccess);
            Assert.IsNotNull(cardAttachment);
            Assert.IsNotNull(cardAttachment.Card);
            Assert.IsNotNull(cardAttachment.Attachment);
            attachmentActions = JObject.Parse(cardAttachment.Attachment.Content.ToString());
            attachmentActionsBody = attachmentActions["body"][2]["columns"][0]["items"][0]["selectAction"]["url"];
            Assert.AreEqual(cardAttachment.Card.Entities[2].Value, attachmentActionsBody.ToString());
            this._cacheProvider.RemoveAll();
        }

        [TestMethod]
        public void TestLoginPromptAttachment()
        {
            string locale = "en-TT";
            var cardAttachment = this._botCardAttachmentsService.GetCardAttachment(AttachmentNameConstants.LoginPrompt, CardNameConstants.GenericCard, locale, lookupId: AttachmentNameConstants.LoginPrompt);
            Assert.IsNotNull(cardAttachment);
            Assert.IsNotNull(cardAttachment.Card);
            Assert.IsNotNull(cardAttachment.Attachment);
            var cardActions = cardAttachment.Card.Actions.ToArray();
            var attachmentActions = JObject.Parse(cardAttachment.Attachment.Content.ToString());
            Assert.AreEqual(cardAttachment.Card.Actions.Count(), attachmentActions["actions"].Count());
            Assert.AreEqual(cardActions[0].Id, attachmentActions["actions"][0]["id"]);
            Assert.AreEqual(cardActions[0].LookupId, attachmentActions["actions"][0]["lookupId"]);
            Assert.AreEqual(cardActions[0].LocaleCode, attachmentActions["actions"][0]["localeCode"]);
            if (!string.IsNullOrWhiteSpace(cardActions[0].Type))
            {
                Assert.AreEqual(cardActions[0].Type, attachmentActions["actions"][0]["type"]);
            }
            if (!string.IsNullOrWhiteSpace(cardActions[0].Text))
            {
                Assert.AreEqual(cardActions[0].Text, attachmentActions["actions"][0]["text"]);
            }
            if (!string.IsNullOrWhiteSpace(cardActions[0].Title))
            {
                Assert.AreEqual(cardActions[0].Title, attachmentActions["actions"][0]["title"]);
            }
            if (!string.IsNullOrWhiteSpace(cardActions[0].Value))
            {
                Assert.AreEqual(cardActions[0].Value, attachmentActions["actions"][0]["value"]);
            }
            if (!string.IsNullOrWhiteSpace(cardActions[0].ImageUrl))
            {
                Assert.AreEqual(cardActions[0].ImageUrl, attachmentActions["actions"][0]["imageUrl"]);
            }
            if (!string.IsNullOrWhiteSpace(cardActions[0].DisplayText))
            {
                Assert.AreEqual(cardActions[0].DisplayText, attachmentActions["actions"][0]["displayText"]);
            }
            this._cacheProvider.RemoveAll();

            locale = "en-JM";
            cardAttachment = this._botCardAttachmentsService.GetCardAttachment(AttachmentNameConstants.LoginPrompt, CardNameConstants.GenericCard, locale, lookupId: AttachmentNameConstants.LoginPrompt);
            Assert.IsNotNull(cardAttachment);
            Assert.IsNotNull(cardAttachment.Card);
            Assert.IsNotNull(cardAttachment.Attachment);
            cardActions = cardAttachment.Card.Actions.ToArray();
            attachmentActions = JObject.Parse(cardAttachment.Attachment.Content.ToString());
            Assert.AreEqual(cardAttachment.Card.Actions.Count(), attachmentActions["actions"].Count());
            Assert.AreEqual(cardActions[0].Id, attachmentActions["actions"][0]["id"]);
            Assert.AreEqual(cardActions[0].LookupId, attachmentActions["actions"][0]["lookupId"]);
            Assert.AreEqual(cardActions[0].LocaleCode, attachmentActions["actions"][0]["localeCode"]);
            if (!string.IsNullOrWhiteSpace(cardActions[0].Type))
            {
                Assert.AreEqual(cardActions[0].Type, attachmentActions["actions"][0]["type"]);
            }
            if (!string.IsNullOrWhiteSpace(cardActions[0].Text))
            {
                Assert.AreEqual(cardActions[0].Text, attachmentActions["actions"][0]["text"]);
            }
            if (!string.IsNullOrWhiteSpace(cardActions[0].Title))
            {
                Assert.AreEqual(cardActions[0].Title, attachmentActions["actions"][0]["title"]);
            }
            if (!string.IsNullOrWhiteSpace(cardActions[0].Value))
            {
                Assert.AreEqual(cardActions[0].Value, attachmentActions["actions"][0]["value"]);
            }
            if (!string.IsNullOrWhiteSpace(cardActions[0].ImageUrl))
            {
                Assert.AreEqual(cardActions[0].ImageUrl, attachmentActions["actions"][0]["imageUrl"]);
            }
            if (!string.IsNullOrWhiteSpace(cardActions[0].DisplayText))
            {
                Assert.AreEqual(cardActions[0].DisplayText, attachmentActions["actions"][0]["displayText"]);
            }
            this._cacheProvider.RemoveAll();
        }

        [TestMethod]
        public void TestStepResultAttachment()
        {
            string locale = "en-TT";
            var cardAttachment = this._botCardAttachmentsService.GetCardAttachment(AttachmentNameConstants.StepResult, CardNameConstants.StepResultCard, locale, lookupId: AttachmentNameConstants.StepResult);
            Assert.IsNotNull(cardAttachment);
            Assert.IsNotNull(cardAttachment.Card);
            Assert.IsNotNull(cardAttachment.Attachment);

            var attachment = cardAttachment.Attachment;
            this._cacheProvider.RemoveAll();

            locale = "en-JM";
            cardAttachment = this._botCardAttachmentsService.GetCardAttachment(AttachmentNameConstants.StepResult, CardNameConstants.StepResultCard, locale, lookupId: AttachmentNameConstants.StepResult);
            Assert.IsNotNull(cardAttachment);
            Assert.IsNotNull(cardAttachment.Card);
            Assert.IsNotNull(cardAttachment.Attachment);

            attachment = cardAttachment.Attachment;
            this._cacheProvider.RemoveAll();
        }
    }
}
