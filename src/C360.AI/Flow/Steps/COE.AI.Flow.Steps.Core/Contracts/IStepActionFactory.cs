using COE.AI.Flow.Models;
using COE.AI.Flow.Contracts.Steps;

namespace COE.AI.Flow.Steps.Core.Contracts
{
    public interface IStepActionFactory
    {
        IStepActionExecutor GetStepActionExecutor(StepActionType actionType);
    }
}
