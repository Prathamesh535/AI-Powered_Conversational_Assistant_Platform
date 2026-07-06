namespace COE.AI.Infra.Models.Core.Cards
{
    public class BotCardEntityValueView : BaseEntity
    {
        public long Id { get; set; }

        public string LookupId { get; set; }

        public string Key { get; set; }

        public short Type { get; set; }

        public string LocaleCode { get; set; }

        public string Value { get; set; }
    }
}
