using System;
using System.Collections.Generic;
using System.Text;

namespace COE.AI.Common.Models
{
    public class Message
    {
        public string MessageText { get; set; }

        public DateTime Timestamp { get; set; }

        public Member Sender { get; set; }

        public Member Recepient { get; set; }

        public Message()
        {
            this.Sender = new Member();
            this.Recepient = new Member();
        }
    }
}
