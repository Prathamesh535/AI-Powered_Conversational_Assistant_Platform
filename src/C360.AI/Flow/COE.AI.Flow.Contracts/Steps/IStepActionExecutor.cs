using COE.AI.Flow.Models;
using COE.AI.Flow.Models.Steps;
using COE.AI.Flow.Models.Steps.Actions;
using System.Threading.Tasks;

namespace COE.AI.Flow.Contracts.Steps
{
    public interface IStepActionExecutor
    {
        Task<ActionExecutionResult> ExecuteAction(ConversationFlow conversationFlow, Step step);
    }
}
