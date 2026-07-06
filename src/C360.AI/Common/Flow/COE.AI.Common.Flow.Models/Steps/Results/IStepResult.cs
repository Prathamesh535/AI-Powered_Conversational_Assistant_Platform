using COE.AI.Flow.Models.Converters;
using Newtonsoft.Json;

namespace COE.AI.Flow.Models.Steps.Results
{
    [JsonConverter(typeof(StepResultConverter))]
    public interface IStepResult
    {
        StepResultType Type { get; }

        object? Value { get; set; }

        bool IsUserInputRequired { get; set; }
    }
}
