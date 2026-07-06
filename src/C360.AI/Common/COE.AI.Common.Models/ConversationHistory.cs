using COE.AI.Common.Models.Infra.Persistence;
using Newtonsoft.Json;
using System.Collections.Generic;
using System.Linq;

namespace COE.AI.Common.Models
{
    public class ConversationHistory : IBasePersistable
    {
        public string CustomerId { get; set; }

        public List<Transcript> Transcripts { get; set; }

        [JsonIgnore]
        public bool IsActive
        {
            get
            {
                return this.Transcripts.Any(t => !t.IsEnded);
            }
        }

        [JsonIgnore]
        public Transcript CurrentTranscript
        {
            get
            {
                return this.Transcripts.FirstOrDefault(t => !t.IsEnded);
            }
        }

        public string Type => "ConversationHistory";

        public string Id { get; set; }

        public ConversationHistory()
        {
            this.Transcripts = new List<Transcript>();
        }
    }
}
