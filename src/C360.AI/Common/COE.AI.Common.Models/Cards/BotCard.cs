using System.Collections.Generic;

namespace COE.AI.Common.Models.Cards
{
    public class BotCard
    {
        public BotCard()
        {
            this.Entities = new List<BotCardEntity>();
            this.Actions = new List<BotCardAction>();
        }

        public int Id { get; set; }

        public string Name { get; set; }

        public string Description { get; set; }

        public string Template { get; set; }

        public string Title { get; set; }

        public string Subtitle { get; set; }

        public string Text { get; set; }

        public List<BotCardEntity> Entities { get; set; }

        public List<BotCardAction> Actions { get; set; }
    }
}
