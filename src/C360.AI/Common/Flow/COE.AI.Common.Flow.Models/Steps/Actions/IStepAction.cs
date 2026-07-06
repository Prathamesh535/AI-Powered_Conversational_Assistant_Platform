using COE.AI.Flow.Models.Converters;
using Newtonsoft.Json;

namespace COE.AI.Flow.Models.Steps.Actions
{
    [JsonConverter(typeof(StepActionConverter))]
    public interface IStepAction
    {
        StepActionType Type { get; set; }

        /// <summary>
        /// This object contains the result of the action performed by the step.
        /// For example, if the action is an API call, this object will contain
        /// the response of the API call.
        /// </summary>
        object? Result { get; set; }

        StepActionStatus Status { get; set; }

        bool ShouldExecuteInBackground { get; set; }

        void Reset();
    }

    [JsonConverter(typeof(StepActionConverter))]
    public interface IStepAction<T> : IStepAction where T : class
    {
        T Configuration { get; set; }
    }
}
