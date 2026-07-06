using COE.AI.Common.Models.Cards;

namespace COE.AI.Infra.Models.Core
{
    public class AnswerWithActions
    {
        public string Answer { get; set; }

        public BotCardAction[] Actions { get; set; }
    }
}
