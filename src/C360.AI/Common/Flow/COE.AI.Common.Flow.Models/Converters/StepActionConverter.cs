using COE.AI.Flow.Models.Steps.Actions;
using COE.AI.Flow.Models.Steps.Actions.ApiRequest;
using COE.AI.Flow.Models.Steps.Actions.FileUpload;
using COE.AI.Flow.Models.Steps.Actions.TemplateGeneration;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;

namespace COE.AI.Flow.Models.Converters
{
    public class StepActionConverter : JsonConverter
    {
        public override bool CanRead => true;

        public override bool CanWrite => false;

        public override bool CanConvert(Type objectType)
        {
            return objectType == typeof(IStepAction);
        }

        public override void WriteJson(JsonWriter writer, object? value, JsonSerializer serializer)
        {
            throw new InvalidOperationException("Use the default serialization method for this");
        }

        public override object? ReadJson(JsonReader reader, Type objectType, object? existingValue, JsonSerializer serializer)
        {
            try
            {
                var jsonObject = JObject.Load(reader);
                var stepActionType = (StepActionType)(jsonObject["Type"]?.Value<int>() ?? jsonObject["type"]?.Value<int>() ?? 0);

                IStepAction? action = stepActionType switch
                {
                    StepActionType.HttpRequest => new ApiRequestAction(),
                    StepActionType.TemplateGeneration => new TemplateGenerationAction(),
                    StepActionType.FileUpload => new FileUploadAction(),
                    _ => throw new NotImplementedException("Action type could not be found for deserialization"),
                };

                serializer.Populate(jsonObject.CreateReader(), action);
                return action;
            }
            catch (Exception)
            {
                return null;
            }
        }
    }
}
