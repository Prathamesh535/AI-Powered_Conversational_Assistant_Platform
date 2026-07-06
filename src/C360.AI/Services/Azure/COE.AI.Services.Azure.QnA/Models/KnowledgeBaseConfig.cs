using System.Collections.Generic;

namespace COE.AI.Services.Azure.FAQ.Models
{
    public class KnowledgeBaseConfig
    {
        public KnowledgeBaseConfig()
        {
            this.ConnectionConfig = new Dictionary<string, KnowledgeBaseConnection>();
        }

        public Dictionary<string, KnowledgeBaseConnection> ConnectionConfig { get; set; }
    }
}
