using System;
using System.Collections.Generic;
using System.Text;

namespace COE.AI.Common.Models
{
    public abstract class UserData
    {
        public string Id { get; set; }

        public string Email { get; set; }

        public string FirstName { get; set; }

        public string MiddleName { get; set; }

        public string LastName { get; set; }

        public string Title { get; set; }

        public string Gender { get; set; }
    }
}
