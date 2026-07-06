using COE.AI.Flow.Models.Steps.Actions;
using COE.AI.Flow.Models.Steps.Results;
using System.Collections.Generic;

namespace COE.AI.Flow.Models.Steps
{
    public interface IStepBase
    {
        string Id { get; set; }

        List<NextStepConfiguration> NextStepConfiguration { get; set; }

        StepType Type { get; set; }

        IStepResult Result { get; set; }

        List<StepDataMap> DataMaps { get; set; }

        StepSkipConfiguration SkipConfiguration { get; set; }

        StepCompletionConfiguration CompletionConfiguration { get; set; }

        IStepAction Action { get; set; }
    }
}
