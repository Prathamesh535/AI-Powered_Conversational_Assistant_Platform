namespace COE.AI.Services.Azure.FAQ.Models
{
    public class KnowledgeBaseConnection
    {
        public KnowledgeBaseConnection()
        {
            this.Locale = string.Empty;
            this.EndpointHostname = string.Empty;
            this.AuthKey= string.Empty;
            this.ProjectName= string.Empty;
            this.Deployment = string.Empty;
        }

        public string Locale { get; set; }

        public string EndpointHostname { get; set; }

        public string AuthKey { get; set; }

        public string ProjectName { get; set; }

        public string Deployment { get; set; }
    }
}
