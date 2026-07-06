using Microsoft.Extensions.Configuration;

namespace COE.AI.Services.Core.Configuration
{
    public class ConfigurationService
    {
        public string DefaultRegion { get; set; }

        public string DefaultLocale { get; set; }

        public ConfigurationService(IConfiguration configuration)
        {
            this.DefaultRegion = configuration["DefaultRegion"];
            this.DefaultLocale = configuration["DefaultLocale"];
        }
    }
}
