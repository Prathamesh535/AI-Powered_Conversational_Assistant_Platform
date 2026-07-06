using COE.AI.Flow.Models;
using COE.AI.Flow.Models.Steps;
using System;
using System.Collections.Generic;
using System.Text;

namespace COE.AI.Flow.Contracts.Steps
{
    public interface IStepConditionResolver
    {
        bool Resolve(ConversationFlow conversationFlow, Step step, StepFieldCondition condition);
    }
}
