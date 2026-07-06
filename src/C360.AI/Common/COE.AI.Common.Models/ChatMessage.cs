using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace COE.AI.Common.Models
{
    public class ChatMessage
    {
        public ChatMessage()
        {
            this.Actions = new List<string>();
        }

        public string Text { get; set; }

        public List<string> Actions { get; set; }

        public string Role { get; set; }

        public string SenderName { get; set; }

        public DateTime TimeStamp { get; set; }

        public DataType[] Media { get; set; }
    }
}
