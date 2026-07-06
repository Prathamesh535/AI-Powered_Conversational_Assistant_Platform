using COE.AI.Common.Models;
using COE.AI.Common.Models.Cards;
using COE.AI.Infra.Contracts.Caching;
using COE.AI.Infra.Contracts.Core;
using COE.AI.Infra.Data.SQL;
using COE.AI.Services.Core.Configuration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;

namespace COE.AI.Services.Core.Cards
{
    public class BotCardsService : BaseBotService, IBotCardsService
    {
        private readonly string _defaultLocale;

        private readonly string _defaultLanguageCode;

        private readonly string _cacheFolder = "Cards";

        public BotCardsService(BotDBContext dBContext, ICacheProvider cacheProvider, ConfigurationService configurationService) : base(dBContext, cacheProvider)
        {
            this._defaultLocale = configurationService.DefaultLocale;
            this._defaultLanguageCode = this._defaultLocale.Split('-')[0];
        }

        public BotCard GetCardByName(string cardName)
        {
            var botCard = this.DBContext.BotCard.FirstOrDefault(c => c.Name == cardName && !c.IsDeleted);
            var card = new BotCard
            {
                Id = botCard.Id,
                Name = botCard.Name,
                Description = botCard.Description,
                Subtitle = botCard.Subtitle,
                Template = botCard.Template,
                Title = botCard.Title,
                Text = botCard.Text,
            };

            return card;
        }

        public BotCard GetCachedCardByName(string cardName)
        {
            string cacheKey = $"{this._cacheFolder}:Card:{cardName}";
            var card = this.CacheProvider.GetAndCache(cacheKey, () => this.GetCardByName(cardName));
            return card;
        }

        public BotCard GetCardWithActions(string cardName, string localeCode, Dictionary<string, object> data = null, List<BotCardAction> actions = null, string lookupId = null, bool useCachedCard = true)
        {
            // Get the card details
            // Get the card actions
            // Get the card text
            // ... as per localeCode
            // Create a card object with the given actions and text

            // TODO: Add comments
            lookupId = lookupId ?? cardName;

            var languageCode = localeCode.Split('-').First();

            var card = useCachedCard ? this.GetCachedCardByName(cardName) : this.GetCardByName(cardName);
            if (card != null)
            {
                // Predefined entities are those that are defined by the content managers and reside in the database.
                var predefinedEntities = this.GetCachedEntites(lookupId, localeCode, languageCode) ?? new List<BotCardEntity>();

                // Dynamic entities are created on the fly using various ways like user inputs, responses from external services like Language Studio, etc.
                // They also do not have any language or locale associated with them since they are not defined by the content managers. Hence, the user's
                // locale is used to initialize dynamic entities.
                var dynamicEntities = this.GetDynamicEntities(lookupId, localeCode, data) ?? new List<BotCardEntity>();

                var entityValues = new List<BotCardEntity>();
                entityValues.AddRange(predefinedEntities);
                entityValues.AddRange(dynamicEntities);

                if (actions == null)
                {
                    actions = new List<BotCardAction>();
                }

                var cachedActions = this.GetCachedActions(lookupId, localeCode, languageCode);
                actions.AddRange(cachedActions);

                card.Entities = entityValues;
                card.Actions = actions;
            }

            return card;
        }

        private Tuple<string, List<BotCardAction>> GetLocaleActions(string lookupId, string localeCode, string languageCode)
        {
            var cardActions = this.DBContext.BotCardAction.Where(c => c.LookupId == lookupId && !c.IsDeleted && (c.LocaleCode == localeCode || c.LocaleCode == languageCode)).ToList(); // ToList() is required to convert IQueryable to an in-memroy list to prevent multiple DB calls.

            var actions = new List<BotCardAction>();

            var languageOrLocale = cardActions.Any(c => c.LocaleCode == localeCode) ? localeCode : languageCode;
            cardActions = cardActions.Where(a => a.LocaleCode == languageOrLocale).ToList();

            foreach (var cardAction in cardActions)
            {
                var action = new BotCardAction
                {
                    Id = cardAction.Id,
                    LookupId = cardAction.LookupId,
                    ImageUrl = cardAction.ImageUrl,
                    DisplayText = cardAction.DisplayText,
                    LocaleCode = cardAction.LocaleCode,
                    Title = cardAction.Title,
                    Type = cardAction.Type,
                    Value = cardAction.Value,
                    Text = cardAction.Text ?? cardAction.Value, // If the text is null on the card action, use the value as the text.
                };

                actions.Add(action);
            }

            return new Tuple<string, List<BotCardAction>>(languageOrLocale, actions);
        }

        private Tuple<string, List<BotCardAction>> GetDefaultLocaleActions(string lookupId)
        {
            return this.GetLocaleActions(lookupId, this._defaultLocale, this._defaultLanguageCode);
        }

        private Tuple<string, List<BotCardAction>> GetAllActionsWithMatchingLocale(string lookupId, string localeCode, string languageCode)
        {
            var localeAndActions = this.GetLocaleActions(lookupId, localeCode, languageCode);
            var actions = localeAndActions.Item2;

            if (!actions.Any())
            {
                localeAndActions = this.GetDefaultLocaleActions(lookupId);
            }

            return localeAndActions;
        }

        private List<BotCardAction> GetCachedActions(string lookupId, string localeCode, string languageCode)
        {
            var cacheKeyPrefix = $"{this._cacheFolder}:CardActions:{lookupId}";
            var cacheKey = $"{cacheKeyPrefix}:{localeCode}";

            // Check for the cached actions using the locale code in the cache key.
            var cachedActions = this.CacheProvider.Get<List<BotCardAction>>(cacheKey);
            if (cachedActions == null)
            {
                // If no entires are found, try getting using the language code
                cacheKey = $"{cacheKeyPrefix}:{languageCode}";
                cachedActions = this.CacheProvider.Get<List<BotCardAction>>(cacheKey);
            }

            // If still no actions are found, get from the database.
            if (cachedActions == null)
            {
                var localeWithActions = this.GetAllActionsWithMatchingLocale(lookupId, localeCode, languageCode);
                var matchingLocaleOrLanguage = localeWithActions.Item1;
                var actions = localeWithActions.Item2;

                cacheKey = $"{cacheKeyPrefix}:{matchingLocaleOrLanguage}";
                if (actions != null && actions.Any())
                {
                    // Cache the actions with matching locale or language.
                    this.CacheProvider.AddOrUpdate(cacheKey, () => actions);
                }

                return actions ?? new List<BotCardAction>();
            }

            return cachedActions ?? new List<BotCardAction>();
        }

        private BotCardEntity GetEntity(string lookupId, string key, string localeCode, CardEntityType cardEntityType, object value, int entityId = 0)
        {
            return new BotCardEntity
            {
                Id = entityId,
                LookupId = lookupId,
                Key = key,
                LocaleCode = localeCode,
                Type = cardEntityType,
                Value = value,
            };
        }

        private List<BotCardEntity> GetDynamicEntities(string lookupId, string localeCode, Dictionary<string, object> data)
        {
            var entities = new List<BotCardEntity>();

            if (data != null)
            {
                foreach (var item in data)
                {
                    entities.Add(this.GetEntity(lookupId, item.Key, localeCode, CardEntityType.Dynamic, item.Value));
                }
            }

            return entities;
        }

        private Tuple<string, List<BotCardEntity>> GetLocaleEntities(string lookupId, string localeCode, string languageCode)
        {
            // Fetch all the entities that match the lookupId and either the localeCode or the languageCode.
            var cardEntityValues = this.DBContext.BotCardEntityValueView.Where(v => v.LookupId == lookupId && !v.IsDeleted && (v.LocaleCode == localeCode || v.LocaleCode == languageCode)).ToList(); // ToList() is required to convert IQueryable to an in-memroy list to prevent multiple DB calls.
            
            var entityValues = new List<BotCardEntity>();

            // If there are any entries that match the exact locale code, then use those entires. Else, use the entires that match the languageCode.
            var languageOrLocale = cardEntityValues.Any(c => c.LocaleCode == localeCode) ? localeCode : languageCode;
            cardEntityValues = cardEntityValues.Where(a => a.LocaleCode == languageOrLocale).ToList();

            foreach (var entity in cardEntityValues)
            {
                var value = entity.Value;
                if (value != null && value.GetType() == typeof(string))
                {
                    // Replacing special control characters to remove escape sequences added by SQL server.
                    value = Regex.Replace((string)value, @"\\r", "\r");
                    value = Regex.Replace((string)value, @"\\n", "\n");
                    value = Regex.Replace((string)value, @"\\t", "\t");
                    value = Regex.Replace((string)value, @"\\b", "\b");
                }

                var entityValue = this.GetEntity(lookupId, entity.Key, entity.LocaleCode, CardEntityType.Predefined, value, (int)entity.Id);
                entityValues.Add(entityValue);
            }

            return new Tuple<string, List<BotCardEntity>>(languageOrLocale, entityValues);
        }

        private Tuple<string, List<BotCardEntity>> GetDefaultLocaleEntities(string lookupId)
        {
            return this.GetLocaleEntities(lookupId, this._defaultLocale, this._defaultLanguageCode);
        }

        private Tuple<string, List<BotCardEntity>> GetAllEntitesWithMatchingLocale(string lookupId, string localeCode, string languageCode)
        {
            var localeAndEntities = this.GetLocaleEntities(lookupId, localeCode, languageCode);
            var entities = localeAndEntities.Item2;

            if (!entities.Any())
            {
                localeAndEntities = this.GetDefaultLocaleEntities(lookupId);
            }

            return localeAndEntities;
        }

        private List<BotCardEntity> GetCachedEntites(string lookupId, string localeCode, string languageCode)
        {
            var cacheKeyPrefix = $"{this._cacheFolder}:CardEntities:{CardEntityType.Predefined}:{lookupId}";
            var cacheKey = $"{cacheKeyPrefix}:{localeCode}";

            // Check for the cached entires using the locale code in the cache key.
            var cachedEntities = this.CacheProvider.Get<List<BotCardEntity>>(cacheKey);
            if (cachedEntities == null)
            {
                // If no entires are found, try getting using the language code
                cacheKey = $"{cacheKeyPrefix}:{languageCode}";
                cachedEntities = this.CacheProvider.Get<List<BotCardEntity>>(cacheKey);
            }

            // If still no entries are found, get from the database.
            if (cachedEntities == null)
            {
                var localeWithEntities = this.GetAllEntitesWithMatchingLocale(lookupId, localeCode, languageCode);
                var matchingLocaleOrLanguage = localeWithEntities.Item1;
                var entities = localeWithEntities.Item2;

                cacheKey = $"{cacheKeyPrefix}:{matchingLocaleOrLanguage}";
                if (entities != null && entities.Any())
                {
                    // Cache the entities with matching locale or language.
                    this.CacheProvider.AddOrUpdate(cacheKey, () => entities);
                }

                return entities ?? new List<BotCardEntity>();
            }

            return cachedEntities ?? new List<BotCardEntity>();
        }
    }
}
