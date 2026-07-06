using COE.AI.Flow.Steps.TemplateGeneration.Contracts.Parsers;
using HandlebarsDotNet;
using System;

namespace COE.AI.Flow.Steps.TemplateGeneration.Parsers
{
    public class TemplateParser : ITemplateParser
    {
        public string Parse(string template, object model)
        {
            return Handlebars.Compile(template).Invoke(model);
        }

        public void RegisterHelper(string helperName, Func<Context, Arguments, string> helperFunction)
        {
            Handlebars.RegisterHelper(
                helperName,
                (writer, context, parameters) =>
                {
                    string result = helperFunction.Invoke(context, parameters);
                    writer.WriteSafeString(result);
                });
        }
    }
}
