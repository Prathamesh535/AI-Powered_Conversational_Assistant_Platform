using COE.AI.Flow.Models;
using COE.AI.Flow.Models.Steps;
using COE.AI.Flow.Models.Steps.Actions;
using COE.AI.Flow.Models.Steps.Actions.TemplateGeneration;
using COE.AI.Flow.Contracts.Fields;
using COE.AI.Flow.Contracts.Steps;
using COE.AI.Flow.Steps.TemplateGeneration.Contracts;
using COE.AI.Flow.Steps.TemplateGeneration.Contracts.Parsers;
using COE.AI.Flow.Steps.TemplateGeneration.Extensions;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Dynamic;
using System.Threading.Tasks;

namespace COE.AI.Flow.Steps.TemplateGeneration
{
    public class TemplateGenerationActionExecutor : IStepActionExecutor, ITemplateGenerationActionExecutor
    {
        public IFieldsResolver FieldResolverService { get; }

        public ITemplateParser TemplateParser { get; }

        public TemplateGenerationActionExecutor(IFieldsResolver fieldResolverService, ITemplateParser templateParser)
        {
            this.FieldResolverService = fieldResolverService;
            this.TemplateParser = templateParser;
            this.TemplateParser.RegisterHelpers();
        }

        public async Task<ActionExecutionResult> ExecuteAction(ConversationFlow conversationFlow, Step step)
        {
            var model = new ExpandoObject() as IDictionary<string, object>;
            var templateAction = (TemplateGenerationAction)step.Action;
            var executionResult = new ActionExecutionResult();

            var sources = templateAction.Configuration.DataSources;

            try
            {
                foreach (var source in sources)
                {
                    var value = this.FieldResolverService.GetValueFromSource(source.DataSource, conversationFlow, step);
                    if (value != null)
                    {
                        model.Add(source.TemplateKey, value);
                    }
                }

                if (string.IsNullOrEmpty(templateAction.Configuration.Template))
                {
                    throw new InvalidOperationException("A template string is required for parsing and generating objects");
                }

                // Parse using handlebars
                var substitutedTemplate = this.TemplateParser.Parse(templateAction.Configuration.Template, model);

                if (templateAction.Configuration.ShouldGenerateObject)
                {
                    // Convert the string to object.
                    executionResult.Data = JObject.Parse(substitutedTemplate);
                }
                else
                {
                    executionResult.Data = substitutedTemplate;
                }

                executionResult.Status = StepActionStatus.CompletedSuccessfully;
            }
            catch (Exception e)
            {
                executionResult.Error = e;
                executionResult.Status = StepActionStatus.Aborted;
            }

            return executionResult;
        }
    }
}
