namespace COE.AI.Common.Models.Cards
{
    public class BotCardEntity
    {
        public int Id { get; set; }

        public string LookupId { get; set; }

        public string LocaleCode { get; set; }

        public string Key { get; set; }

        public object Value { get; set; }

        public CardEntityType Type { get; set; }
    }
}
