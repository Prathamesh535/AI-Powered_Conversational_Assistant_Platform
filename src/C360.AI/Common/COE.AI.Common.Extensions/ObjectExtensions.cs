using Newtonsoft.Json;
using Newtonsoft.Json.Serialization;

namespace COE.AI.Common.Extensions
{
    public static class ObjectExtensions
    {
        public static object ToObject(this object obj, bool isCamelCase = true)
        {
            if (obj == null)
            {
                return null;
            }

            var serializerSettigs = new JsonSerializerSettings();

            if (isCamelCase)
            {
                serializerSettigs.ContractResolver = new CamelCasePropertyNamesContractResolver();
            }

            var jsonString = JsonConvert.SerializeObject(obj, Formatting.Indented, serializerSettigs);
            var jsonObj = JsonConvert.DeserializeObject<object>(jsonString);

            return jsonObj;
        }
    }
}
