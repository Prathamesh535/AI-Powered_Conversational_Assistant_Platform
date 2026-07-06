using COE.AI.Flow.Models.Steps.Results;
using COE.AI.Flow.Models.Steps.Results.Boolean;
using COE.AI.Flow.Models.Steps.Results.ButtonMenu;
using COE.AI.Flow.Models.Steps.Results.DateTime;
using COE.AI.Flow.Models.Steps.Results.Email;
using COE.AI.Flow.Models.Steps.Results.FileUpload;
using COE.AI.Flow.Models.Steps.Results.Interruption;
using COE.AI.Flow.Models.Steps.Results.Location;
using COE.AI.Flow.Models.Steps.Results.Login;
using COE.AI.Flow.Models.Steps.Results.None;
using COE.AI.Flow.Models.Steps.Results.Number;
using COE.AI.Flow.Models.Steps.Results.Object;
using COE.AI.Flow.Models.Steps.Results.Termination;
using COE.AI.Flow.Models.Steps.Results.Text;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;

namespace COE.AI.Flow.Models.Converters
{
    public class StepResultConverter : JsonConverter
    {
        public override bool CanRead => true;

        public override bool CanWrite => false;

        public override bool CanConvert(Type objectType)
        {
            return objectType == typeof(IStepResult);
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
                var stepResultType = (StepResultType)(jsonObject["Type"]?.Value<int>() ?? jsonObject["type"]?.Value<int>() ?? 0);

                IStepResult? stepResult = stepResultType switch
                {
                    StepResultType.Text => new TextResult(),
                    StepResultType.Number => new NumberResult(),
                    StepResultType.Boolean => new BooleanResult(),
                    StepResultType.Email => new EmailResult(),
                    StepResultType.ButtonSelect => new ButtonMenuResult(),
                    StepResultType.DateTime => new DateTimeResult(),
                    StepResultType.FileUpload => new FileUploadResult(),
                    StepResultType.LocationSelect => new LocationResult(),
                    StepResultType.None => new NoneResult(),
                    StepResultType.Object => new ObjectResult(),
                    StepResultType.Login => new LoginResult(),
                    StepResultType.Termination => new TerminationResult(),
                    StepResultType.Interruption => new InterruptionResult(),
                    _ => throw new NotImplementedException("Result type could not be found for deserialization"),
                };

                serializer.Populate(jsonObject.CreateReader(), stepResult);
                return stepResult;
            }
            catch (Exception)
            {
                return null;
            }
        }
    }
}
