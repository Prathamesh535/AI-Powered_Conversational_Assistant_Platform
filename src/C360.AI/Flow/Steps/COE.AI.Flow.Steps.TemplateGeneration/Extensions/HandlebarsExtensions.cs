using COE.AI.Flow.Steps.TemplateGeneration.Contracts.Parsers;
using Newtonsoft.Json;
using System;
using System.IO;
using System.Text;

namespace COE.AI.Flow.Steps.TemplateGeneration.Extensions
{
    public static class HandlebarsExtensions
    {
        public static void RegisterHelpers(this ITemplateParser templateParser)
        {
            templateParser.RegisterHelper("JSON", (context, parameters) =>
            {
                var defaultValue = "{}";
                try
                {
                    var currentValue = parameters[0];
                    if (currentValue == null || currentValue.GetType().Name == "UndefinedBindingResult")
                    {
                        return defaultValue;
                    }

                    StringBuilder builder = new StringBuilder();
                    using (StringWriter stringWriter = new StringWriter(builder))
                    {
                        using (JsonTextWriter jsonWriter = new JsonTextWriter(stringWriter))
                        {
                            jsonWriter.QuoteChar = '\'';

                            JsonSerializer serializer = new JsonSerializer();
                            serializer.Serialize(jsonWriter, currentValue);
                        }
                    }

                    return builder.ToString();
                }
                catch (Exception)
                {
                    return defaultValue;
                }
            });
        }
    }
}
