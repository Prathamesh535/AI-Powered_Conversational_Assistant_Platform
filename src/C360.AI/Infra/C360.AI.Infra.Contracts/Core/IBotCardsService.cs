using COE.AI.Common.Models.Cards;
using System.Collections.Generic;

namespace COE.AI.Infra.Contracts.Core
{
    public interface IBotCardsService
    {
        public BotCard GetCardByName(string cardName);

        public BotCard GetCachedCardByName(string cardName);

        public BotCard GetCardWithActions(string cardName, string localeCode, Dictionary<string, object> data = null, List<BotCardAction> actions = null, string lookupId = null, bool useCachedCard = true);
    }
}
