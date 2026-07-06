namespace COE.AI.Flow.Models
{
    public class Reply
    {
        public string? Id { get; set; }

        public LocaleText? Text { get; set; }

        public string? ConversationFlowDefinitionId { get; set; }

        public string? StepDefinitionId { get; set; }
    }
}
