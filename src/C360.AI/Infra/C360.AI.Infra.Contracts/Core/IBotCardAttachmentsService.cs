using COE.AI.Common.Models.Cards;
using System.Collections.Generic;

namespace COE.AI.Infra.Contracts.Core
{
    public interface IBotCardAttachmentsService
    {
        BotCardAttachment GetCachedCardAttachment(string attachmentName, string cardName, string localeCode, Dictionary<string, object> data = null, List<BotCardAction> actions = null, string lookupId = null);

        BotCardAttachment GetCardAttachment(string attachmentName, string cardName, string localeCode, Dictionary<string, object> data = null, List<BotCardAction> actions = null, string lookupId = null);
    }
}
