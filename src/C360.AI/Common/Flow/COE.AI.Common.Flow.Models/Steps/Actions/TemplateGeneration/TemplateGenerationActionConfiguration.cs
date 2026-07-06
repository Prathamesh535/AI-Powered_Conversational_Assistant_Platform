using COE.AI.Flow.Models.Data;
using System.Collections.Generic;

namespace COE.AI.Flow.Models.Steps.Actions.TemplateGeneration
{
    public class TemplateGenerationActionConfiguration
    {
        public TemplateGenerationActionConfiguration()
        {
            this.Template = string.Empty;
            this.DataSources = new List<TemplateDataSource>();
        }

        public string Template { get; set; }

        public List<TemplateDataSource> DataSources { get; set; }

        public bool ShouldGenerateObject { get; set; }
    }
}
