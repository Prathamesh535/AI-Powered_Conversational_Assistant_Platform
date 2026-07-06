using COE.AI.Common.Models;
using COE.AI.Common.Models.Constants.Cards;
using COE.AI.Flow.Data.Static.Cards;
using COE.AI.Flow.Tests;
using COE.AI.Infra.Contracts.Caching;
using COE.AI.Infra.Contracts.Context;
using COE.AI.Infra.Data.SQL;
using COE.AI.Infra.Models.Core.Cards;
using COE.AI.Services.Core.Cards;
using COE.AI.Services.Test.Providers;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Collections.Generic;
using System.Linq;

namespace COE.AI.Services.Test.Cards
{
    [TestClass]
    public class BotCardsServiceTests : ServicesTestBase
    {
        private ICacheProvider _cacheProvider;

        private BotDBContext _botDbContext;

        private BotCardsService _botCardsService;

        private readonly string _defaultLocale;

        private readonly bool _useDb = false;

        public BotCardsServiceTests()
        {
            this._cacheProvider= this.GetService<ICacheProvider>();
            this._defaultLocale = this.configurationService.DefaultLocale;
            if (this._useDb)
            {
                this._botDbContext = new BotDBContext(GetOptions(this.sqlConnectionString), true);
            }
            else
            {
                this.SetupMockDBContext();
                this._botDbContext = this.MockDbContext.Object;
            }

            this._botCardsService = new BotCardsService(this._botDbContext, this._cacheProvider, this.configurationService);
        }

        [TestMethod]
        public void TestAgentCallInitiationCard()
        {
            var card = this._botCardsService.GetCardWithActions(CardNameConstants.GenericCard, "en-TT", lookupId: AttachmentNameConstants.InitiateAgentHandoff);

            Assert.IsNotNull(card);
            Assert.IsNotNull(card.Actions);
            Assert.IsNotNull(card.Entities);
            Assert.IsTrue(card.Actions.Count == 3);
            Assert.IsTrue(card.Entities.Count == 1);
            Assert.IsTrue((string)card.Entities[0].Value == "What do you want to chat about?");
            Assert.IsTrue(card.Actions[0].Title == "Contact Us: Life, Pension & Health");
            Assert.IsTrue(card.Actions[0].Value == "crm_d365_tt_gloc");
            Assert.IsTrue(card.Actions[1].Title == "Contact Us: Motor & Home");
            Assert.IsTrue(card.Actions[1].Value == "livechat_tt_ggil");
            Assert.IsTrue(card.Actions[2].Title == "Contact Us: Investment");
            Assert.IsNull(card.Actions[2].Value);

            this._cacheProvider.RemoveAll();

            card = this._botCardsService.GetCardWithActions(CardNameConstants.GenericCard, "en-JM", lookupId: AttachmentNameConstants.InitiateAgentHandoff);

            Assert.IsNotNull(card);
            Assert.IsNotNull(card.Actions);
            Assert.IsNotNull(card.Entities);
            Assert.IsTrue(card.Actions.Count == 2);
            Assert.IsTrue(card.Entities.Count == 1);
            Assert.IsTrue((string)card.Entities[0].Value == "What do you want to chat about?");
            Assert.IsTrue(card.Actions[0].Title == "Contact Us for Claims");
            Assert.IsTrue(card.Actions[0].Value == "crm_d365_jm_ggijl_claims");
            Assert.IsTrue(card.Actions[1].Title == "Contact Us for Insurance");
            Assert.IsTrue(card.Actions[1].Value == "crm_d365_jm_ggijl_uw");

            this._cacheProvider.RemoveAll();
        }

        [TestMethod]
        public void TestFeedbackRequestCard()
        {
            var card = this._botCardsService.GetCardWithActions(CardNameConstants.GenericCard, "en-TT", lookupId: AttachmentNameConstants.RequestFeedback);

            Assert.IsNotNull(card);
            Assert.IsNotNull(card.Actions);
            Assert.IsNotNull(card.Entities);
            Assert.IsTrue(card.Actions.Count == 3);
            Assert.IsTrue(card.Entities.Count == 1);
            Assert.IsTrue((string)card.Entities[0].Value == "Did that help solve your query?");
            Assert.IsTrue(card.Actions[0].Title == "Yes");
            Assert.IsTrue(card.Actions[0].Value == "yes");
            Assert.IsTrue(card.Actions[1].Title == "No");
            Assert.IsTrue(card.Actions[1].Value == "no");
            Assert.IsTrue(card.Actions[0].LocaleCode == "en");
            Assert.IsTrue(card.Entities[0].LocaleCode == "en");

            this._cacheProvider.RemoveAll();

            card = this._botCardsService.GetCardWithActions(CardNameConstants.GenericCard, "en-JM", lookupId: AttachmentNameConstants.RequestFeedback);

            Assert.IsNotNull(card);
            Assert.IsNotNull(card.Actions);
            Assert.IsNotNull(card.Entities);
            Assert.IsTrue(card.Actions.Count == 3);
            Assert.IsTrue(card.Entities.Count == 1);
            Assert.IsTrue((string)card.Entities[0].Value == "Did that help solve your query?");
            Assert.IsTrue(card.Actions[0].Title == "Yes");
            Assert.IsTrue(card.Actions[0].Value == "yes");
            Assert.IsTrue(card.Actions[1].Title == "No");
            Assert.IsTrue(card.Actions[1].Value == "no");
            Assert.IsTrue(card.Actions[0].LocaleCode == "en");
            Assert.IsTrue(card.Entities[0].LocaleCode == "en");

            this._cacheProvider.RemoveAll();
        }

        [TestMethod]
        public void TestRestartConversationCard()
        {
            var locale = "en-TT";

            var lookupKey = $"{AttachmentNameConstants.RestartConversation}.Yes";
            var card = this._botCardsService.GetCardWithActions(CardNameConstants.GenericCard, locale, lookupId: lookupKey);

            Assert.IsNotNull(card);
            Assert.IsNotNull(card.Actions);
            Assert.IsNotNull(card.Entities);
            Assert.IsTrue(!card.Actions.Any());
            Assert.IsTrue(card.Entities.Count == 1);
            Assert.IsTrue((string)card.Entities[0].Value == "Thank you for the feedback, hope you enjoyed the conversation!");
            Assert.IsTrue(card.Entities[0].LocaleCode == locale);
            
            this._cacheProvider.RemoveAll();

            locale = "en-JM";
            lookupKey = $"{AttachmentNameConstants.RestartConversation}.No";

            card = this._botCardsService.GetCardWithActions(CardNameConstants.GenericCard, locale, lookupId: lookupKey);

            // Testing falling back to DefaultLocale when content with the user locale is not found.
            Assert.IsNotNull(card);
            Assert.IsNotNull(card.Actions);
            Assert.IsNotNull(card.Entities);
            Assert.IsTrue(!card.Actions.Any());
            Assert.IsTrue(card.Entities.Count == 1);
            Assert.IsTrue((string)card.Entities[0].Value == "Thanks for sharing your feedback. We're sorry your experience didn't match your expectations.  \r\n  Please feel free to reach out to our Customer Service department at the following numbers :  \r\n  1. Trinidad & Tobago: 868-877-LIFE (5433) from Monday to Friday between 7:30 am - 4:30 pm  \r\n  2. Barbados: 246-430-4637 from Monday to Friday between 8:15 am - 4:30 pm");
            Assert.IsTrue(card.Entities[0].LocaleCode == this._defaultLocale);

            this._cacheProvider.RemoveAll();
        }

        [TestMethod]
        public void TestLoginPromptCard()
        {
            var locale = "en-TT";
            var languageCode = "en";

            var lookupKey = AttachmentNameConstants.LoginPrompt;
            var card = this._botCardsService.GetCardWithActions(CardNameConstants.GenericCard, locale, lookupId: lookupKey);

            Assert.IsNotNull(card);
            Assert.IsNotNull(card.Actions);
            Assert.IsNotNull(card.Entities);
            Assert.IsTrue(card.Actions.Count == 1);
            Assert.IsTrue(card.Entities.Count == 1);
            Assert.IsTrue(card.Actions[0].Title == "Login");
            Assert.IsTrue(card.Actions[0].Value == "Login");
            Assert.IsTrue((string)card.Entities[0].Value == "You need to log into the application to register a claim.");
            Assert.IsTrue(card.Actions[0].LocaleCode == languageCode);
            Assert.IsTrue(card.Entities[0].LocaleCode == languageCode);

            this._cacheProvider.RemoveAll();

            locale = "en-JM";

            card = this._botCardsService.GetCardWithActions(CardNameConstants.GenericCard, locale, lookupId: lookupKey);
            
            Assert.IsNotNull(card);
            Assert.IsNotNull(card.Actions);
            Assert.IsNotNull(card.Entities);
            Assert.IsTrue(card.Actions.Count == 1);
            Assert.IsTrue(card.Entities.Count == 1);
            Assert.IsTrue(card.Actions[0].Title == "Login");
            Assert.IsTrue(card.Actions[0].Value == "Login");
            Assert.IsTrue((string)card.Entities[0].Value == "You need to log into the application to register a claim.");
            Assert.IsTrue(card.Actions[0].LocaleCode == languageCode);
            Assert.IsTrue(card.Entities[0].LocaleCode == languageCode);

            this._cacheProvider.RemoveAll();

            locale = "hi-IN"; // Testing language unknown to the system. The idea is that the system will fallback to default language.

            card = this._botCardsService.GetCardWithActions(CardNameConstants.GenericCard, locale, lookupId: lookupKey);
            
            Assert.IsNotNull(card);
            Assert.IsNotNull(card.Actions);
            Assert.IsNotNull(card.Entities);
            Assert.IsTrue(card.Actions.Count == 1);
            Assert.IsTrue(card.Entities.Count == 1);
            Assert.IsTrue(card.Actions[0].Title == "Login");
            Assert.IsTrue(card.Actions[0].Value == "Login");
            Assert.IsTrue((string)card.Entities[0].Value == "You need to log into the application to register a claim.");
            Assert.IsTrue(card.Actions[0].LocaleCode == languageCode);
            Assert.IsTrue(card.Entities[0].LocaleCode == languageCode);

            this._cacheProvider.RemoveAll();
        }

        [TestMethod]
        public void TestFileUploadSuccessCard()
        {
            var locale = "en-TT";
            var languageCode = "en";

            var attachmentAndData = MockDataProvider.GetMockAttachmentData();
            var data = attachmentAndData.Item2;

            var card = this._botCardsService.GetCardWithActions(CardNameConstants.FileUploadSuccessCard, locale, data);

            Assert.IsNotNull(card);
            Assert.IsNotNull(card.Entities);
            Assert.IsTrue(!card.Actions.Any());
            Assert.IsTrue(card.Entities.Count == 4);
            Assert.IsTrue(card.Entities.Where(c => c.Type == CardEntityType.Predefined).Count() == 2);
            Assert.IsTrue(card.Entities.Where(c => c.Type == CardEntityType.Dynamic).Count() == 2);
            Assert.IsTrue(card.Entities.Where(c => c.Type == CardEntityType.Predefined).Any(c => c.Key == "message"));
            Assert.IsTrue(card.Entities.Where(c => c.Type == CardEntityType.Predefined).Any(c => c.Key == "actionHint"));
            Assert.IsTrue(card.Entities.Where(c => c.Type == CardEntityType.Dynamic).Any(c => c.Key == "url"));
            Assert.IsTrue(card.Entities.Where(c => c.Type == CardEntityType.Dynamic).Any(c => c.Key == "name"));
            Assert.IsTrue(card.Entities.Where(c => c.Type == CardEntityType.Predefined).All(c => c.LocaleCode == languageCode));
            Assert.IsTrue(card.Entities.Where(c => c.Type == CardEntityType.Dynamic).All(c => c.LocaleCode == locale));
            
            this._cacheProvider.RemoveAll();

            locale = "en-JM";

            card = this._botCardsService.GetCardWithActions(CardNameConstants.FileUploadSuccessCard, locale, data);

            Assert.IsNotNull(card);
            Assert.IsNotNull(card.Entities);

            Assert.IsTrue(!card.Actions.Any());
            Assert.IsTrue(card.Entities.Count == 4);
            Assert.IsTrue(card.Entities.Where(c => c.Type == CardEntityType.Predefined).Count() == 2);
            Assert.IsTrue(card.Entities.Where(c => c.Type == CardEntityType.Dynamic).Count() == 2);
            Assert.IsTrue(card.Entities.Where(c => c.Type == CardEntityType.Predefined).Any(c => c.Key == "message"));
            Assert.IsTrue(card.Entities.Where(c => c.Type == CardEntityType.Predefined).Any(c => c.Key == "actionHint"));
            Assert.IsTrue(card.Entities.Where(c => c.Type == CardEntityType.Dynamic).Any(c => c.Key == "url"));
            Assert.IsTrue(card.Entities.Where(c => c.Type == CardEntityType.Dynamic).Any(c => c.Key == "name"));
            Assert.IsTrue(card.Entities.Where(c => c.Type == CardEntityType.Predefined).All(c => c.LocaleCode == languageCode));
            Assert.IsTrue(card.Entities.Where(c => c.Type == CardEntityType.Dynamic).All(c => c.LocaleCode == locale));
            
            this._cacheProvider.RemoveAll();
        }

        [TestMethod]
        public void TestConfirmLiveChatCard()
        {
            var locale = "en-TT";

            var previousCard = this._botCardsService.GetCardWithActions(CardNameConstants.GenericCard, locale, lookupId: AttachmentNameConstants.InitiateAgentHandoff);
            var previousValue = previousCard.Actions[0].Value;

            var data = new Dictionary<string, object>
            {
                { "agentType", previousValue },
            };

            var card = this._botCardsService.GetCardWithActions(CardNameConstants.ConfirmLiveChatCard, locale, data);
            Assert.IsNotNull(card);
            Assert.IsNotNull(card.Entities);
            Assert.IsTrue(!card.Actions.Any());
            Assert.IsTrue(card.Entities.Count == 2);
            Assert.IsTrue(card.Entities.Where(c => c.Type == CardEntityType.Predefined).Count() == 1);
            Assert.IsTrue(card.Entities.Where(c => c.Type == CardEntityType.Dynamic).Count() == 1);
            Assert.IsTrue(card.Entities.Where(c => c.Type == CardEntityType.Predefined).First()?.Key == "message");
            Assert.IsTrue(card.Entities.Where(c => c.Type == CardEntityType.Dynamic).First()?.Key == "agentType");
            Assert.IsTrue((string)card.Entities.Where(c => c.Type == CardEntityType.Predefined).First()?.Value == "Connecting you with an agent...");
            Assert.IsTrue((string)card.Entities.Where(c => c.Type == CardEntityType.Dynamic).First()?.Value == "crm_d365_tt_gloc");

            this._cacheProvider.RemoveAll();
            
            locale = "en-JM";

            previousCard = this._botCardsService.GetCardWithActions(CardNameConstants.GenericCard, locale, lookupId: AttachmentNameConstants.InitiateAgentHandoff);
            previousValue = previousCard.Actions[0].Value;

            data = new Dictionary<string, object>
            {
                { "agentType", previousValue },
            };

            card = this._botCardsService.GetCardWithActions(CardNameConstants.ConfirmLiveChatCard, locale, data);
            Assert.IsNotNull(card);
            Assert.IsNotNull(card.Entities);
            Assert.IsTrue(!card.Actions.Any());
            Assert.IsTrue(card.Entities.Count == 2);
            Assert.IsTrue(card.Entities.Where(c => c.Type == CardEntityType.Predefined).Count() == 1);
            Assert.IsTrue(card.Entities.Where(c => c.Type == CardEntityType.Dynamic).Count() == 1);
            Assert.IsTrue(card.Entities.Where(c => c.Type == CardEntityType.Predefined).First()?.Key == "message");
            Assert.IsTrue(card.Entities.Where(c => c.Type == CardEntityType.Dynamic).First()?.Key == "agentType");
            Assert.IsTrue((string)card.Entities.Where(c => c.Type == CardEntityType.Predefined).First()?.Value == "Connecting you with an agent...");
            Assert.IsTrue((string)card.Entities.Where(c => c.Type == CardEntityType.Dynamic).First()?.Value == "crm_d365_jm_ggijl_claims");
         
            this._cacheProvider.RemoveAll();
        }

        [TestMethod]
        public void TestStepResultCard()
        {
            var locale = "en-TT";
            var data = MockDataProvider.GetMockStepResultData();
            var card = this._botCardsService.GetCardWithActions(CardNameConstants.StepResultCard, locale, data);
            
            Assert.IsNotNull(card);
            Assert.IsNotNull(card.Entities);
            Assert.IsTrue(!card.Actions.Any());
            Assert.IsTrue(card.Entities.Count == 3);
            Assert.IsTrue(card.Entities.All(c => c.Type == CardEntityType.Dynamic));
            Assert.IsTrue(card.Entities.All(c => c.LocaleCode == locale));
            Assert.IsTrue(card.Entities.Any(c => c.Key == "message"));
            Assert.IsTrue(card.Entities.Any(c => c.Key == "cardType"));
            Assert.IsTrue(card.Entities.Any(c => c.Key == "cardObject"));
            Assert.IsTrue(card.Entities.Any(c => (string)c.Value == "This is a test card"));
            Assert.IsTrue(card.Entities.Any(c => (string)c.Value == "InterruptionCard"));

            this._cacheProvider.RemoveAll();
            
            locale = "en-JM";
            card = this._botCardsService.GetCardWithActions(CardNameConstants.StepResultCard, locale, data);
            
            Assert.IsNotNull(card);
            Assert.IsNotNull(card.Entities);
            Assert.IsTrue(!card.Actions.Any());
            Assert.IsTrue(card.Entities.Count == 3);
            Assert.IsTrue(card.Entities.All(c => c.Type == CardEntityType.Dynamic));
            Assert.IsTrue(card.Entities.All(c => c.LocaleCode == locale));
            Assert.IsTrue(card.Entities.Any(c => c.Key == "message"));
            Assert.IsTrue(card.Entities.Any(c => c.Key == "cardType"));
            Assert.IsTrue(card.Entities.Any(c => c.Key == "cardObject"));
            Assert.IsTrue(card.Entities.Any(c => (string)c.Value == "This is a test card"));
            Assert.IsTrue(card.Entities.Any(c => (string)c.Value == "InterruptionCard"));
            
            this._cacheProvider.RemoveAll();
        }

        [TestMethod]
        public void TestRedirectUserCard()
        {
            var data = MockDataProvider.GetMockRedirectUserStepData();

            var locale = "en-TT";
            var card = this._botCardsService.GetCardWithActions(CardNameConstants.RedirectUserCard, locale, data);

            Assert.IsNotNull(card);
            Assert.IsNotNull(card.Entities);
            Assert.IsTrue(!card.Actions.Any());
            Assert.IsTrue(card.Entities.Count == 2);
            Assert.IsTrue(card.Entities.All(c => c.Type == CardEntityType.Dynamic));
            Assert.IsTrue(card.Entities.All(c => c.LocaleCode == locale));
            Assert.IsTrue(card.Entities.Any(c => c.Key == "message"));
            Assert.IsTrue(card.Entities.Any(c => c.Key == "route"));
            Assert.IsTrue(card.Entities.Any(c => (string)c.Value == "Click here to navigate"));
            Assert.IsTrue(card.Entities.Any(c => (string)c.Value == "https://www.example.com"));

            this._cacheProvider.RemoveAll();

            locale = "en-JM";
            card = this._botCardsService.GetCardWithActions(CardNameConstants.RedirectUserCard, locale, data);

            Assert.IsNotNull(card);
            Assert.IsNotNull(card.Entities);
            Assert.IsTrue(!card.Actions.Any());
            Assert.IsTrue(card.Entities.Count == 2);
            Assert.IsTrue(card.Entities.All(c => c.Type == CardEntityType.Dynamic));
            Assert.IsTrue(card.Entities.All(c => c.LocaleCode == locale));
            Assert.IsTrue(card.Entities.Any(c => c.Key == "message"));
            Assert.IsTrue(card.Entities.Any(c => c.Key == "route"));
            Assert.IsTrue(card.Entities.Any(c => (string)c.Value == "Click here to navigate"));
            Assert.IsTrue(card.Entities.Any(c => (string)c.Value == "https://www.example.com"));

            this._cacheProvider.RemoveAll();
        }

        private void SetupMockDBContext()
        {
            var mockCards = CardsStaticDataProvider.GetStaticCardData()
                .Select(c => new BotCard
                    {
                        Id = c.Id,
                        Name = c.Name,
                        Description = c.Description,
                        Template = c.Template,
                        Subtitle = c.Subtitle,
                        Text = c.Text,
                        Title = c.Title,
                    })
                .ToList();

            var mockActions = CardsStaticDataProvider.GetBotCardActions()
                .Select(c => new BotCardAction
                {
                    Id = c.Id,
                    DisplayText = c.DisplayText,
                    ImageUrl = c.ImageUrl,
                    LocaleCode = c.LocaleCode,
                    Text = c.Text,
                    Title = c.Title,
                    Type = c.Type,
                    Value = c.Value,
                    LookupId = c.LookupId,
                }).ToList();

            var mockEntities = CardsStaticDataProvider.GetBotCardEntities()
                .Select(e => new BotCardEntityValueView
                {
                    Id = e.Id,
                    LookupId= e.LookupId,
                    Key= e.Key,
                    Value = (string) e.Value,
                    LocaleCode= e.LocaleCode,
                    Type = (short) e.Type,
                }).ToList();

            var mockCardsDbSet = MockDataService.GetQueryableAsMockDbSet(mockCards);
            var mockActionsDbSet = MockDataService.GetQueryableAsMockDbSet(mockActions);
            var mockEntitiesDbSet = MockDataService.GetQueryableAsMockDbSet(mockEntities);

            this.MockDbContext.Setup(m => m.BotCard).Returns(mockCardsDbSet.Object);
            this.MockDbContext.Setup(m => m.BotCardAction).Returns(mockActionsDbSet.Object);
            this.MockDbContext.Setup(m => m.BotCardEntityValueView).Returns(mockEntitiesDbSet.Object);
        }
    }
}
