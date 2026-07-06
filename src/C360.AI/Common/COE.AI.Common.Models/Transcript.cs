using System;
using System.Collections.Generic;
using System.Text;

namespace COE.AI.Common.Models
{
    public class Transcript
    {
        public string ConversationId { get; set; }

        public List<Message> Messages { get; set; }

        public DateTime StartTime { get; set; }

        public DateTime EndTime { get; set; }

        public bool IsEnded { get; set; }

        public bool IsNoneIntent { get; set; }

        public Transcript()
        {
            this.Messages = new List<Message>();
        }
    }
}
