using System;

namespace COE.AI.Infra.Models.Core.Cards
{
    public class BotCardAction : BaseEntity
    {
        public int Id { get; set; }

        public string LookupId { get; set; }

        public string Type { get; set; }

        public string Text { get; set; }

        public string Title { get; set; }

        public string Value { get; set; }

        public string ImageUrl { get; set; }

        public string DisplayText { get; set; }

        public string LocaleCode { get; set; }
    }
}
