namespace COE.AI.Infra.Models.Core.Cards
{
    public class BotCardEntity : BaseEntity
    {
        public int Id { get; set; }

        public string Key { get; set; }

        public short Type { get; set; }
    }
}
