using HandlebarsDotNet;
using System;

namespace COE.AI.Flow.Steps.TemplateGeneration.Contracts.Parsers
{
    public interface ITemplateParser
    {
        string Parse(string template, object model);

        void RegisterHelper(string helperName, Func<Context, Arguments, string> helperFunction);
    }
}
