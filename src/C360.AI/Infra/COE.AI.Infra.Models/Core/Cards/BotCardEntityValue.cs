namespace COE.AI.Infra.Models.Core.Cards
{
    public class BotCardEntityValue : BaseEntity
    {
        public int Id { get; set; }

        public int EntityId { get; set; }

        public string LookupId { get; set; }

        public string LocaleCode { get; set; }

        public string Value { get; set; }
    }
}
