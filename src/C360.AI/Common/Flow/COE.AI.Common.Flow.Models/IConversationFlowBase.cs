namespace COE.AI.Flow.Models
{
    public interface IConversationFlowBase
    {
        string? Id { get; set; }

        ConversationFlowTriggerType TriggerType { get; set; }

        bool IsResumptionEnabled { get; set; }
    }
}
