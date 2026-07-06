using Microsoft.Bot.Schema;

namespace COE.AI.Common.Models.Cards
{
    public class BotCardAttachment
    {
        public BotCard Card { get; set; }

        public Attachment Attachment { get; set; }
    }
}
