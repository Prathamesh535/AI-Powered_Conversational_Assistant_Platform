using AdaptiveCards.Templating;
using COE.AI.Common.Extensions;
using COE.AI.Common.Models.Cards;
using COE.AI.Infra.Contracts.Caching;
using COE.AI.Infra.Contracts.Core;
using COE.AI.Infra.Data.SQL;
using COE.AI.Services.Core.Configuration;
using Microsoft.Bot.Schema;
using Newtonsoft.Json;
using System.Collections.Generic;
using System.Dynamic;

namespace COE.AI.Services.Core.Cards
{
    public class BotCardAttachmentsService : BaseBotService, IBotCardAttachmentsService
    {
        protected IBotCardsService BotCardsDataService { get; private set; }

        private string _defaultLocale;

        private readonly string _cacheFolder = "Cards";

        public BotCardAttachmentsService(BotDBContext dBContext, ICacheProvider cacheProvider, IBotCardsService botCardsDataService, ConfigurationService    configurationService) : base(dBContext, cacheProvider)
        {
            this.BotCardsDataService = botCardsDataService;
            this._defaultLocale = configurationService.DefaultLocale;
        }

        public BotCardAttachment GetCachedCardAttachment(string attachmentName, string cardName, string localeCode, Dictionary<string, object> data = null, List<BotCardAction> actions = null, string lookupId = null)
        {
            localeCode = localeCode ?? this._defaultLocale;
            var cacheKey = $"{this._cacheFolder}:CardAttachment:{attachmentName}:{cardName}:{localeCode}";
            var cardAttachment = this.CacheProvider.GetAndCache(cacheKey, () => this.GetCardAttachment(attachmentName, cardName, localeCode, data, actions, lookupId));
            return cardAttachment;
        }

        public BotCardAttachment GetCardAttachment(string attachmentName, string cardName, string localeCode, Dictionary<string, object> data = null, List<BotCardAction> actions = null, string lookupId = null)
        {
            localeCode = localeCode ?? this._defaultLocale;

            var card = this.BotCardsDataService.GetCardWithActions(cardName, localeCode, data, actions, lookupId);
            AdaptiveCardTemplate template = new AdaptiveCardTemplate(card.Template);

            var cardData = new ExpandoObject();

            foreach (var entity in card.Entities)
            {
                cardData.TryAdd(entity.Key, entity.Value);
            }

            cardData.TryAdd("actions", card.Actions.ToObject());

            string cardJSON = template.Expand(cardData);

            var adaptiveCardAttachment = new Attachment()
            {
                ContentType = "application/vnd.microsoft.card.adaptive",
                Content = JsonConvert.DeserializeObject(cardJSON),
                Name = attachmentName,
            };

            var cardAttachment = new BotCardAttachment
            {
                Card = card,
                Attachment = adaptiveCardAttachment,
            };

            return cardAttachment;
        }
    }
}
