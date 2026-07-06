using COE.AI.Common.Models.Constants;
using Newtonsoft.Json;
using System;

namespace COE.AI.Common.Models
{
    public class C360UserData : UserData
    {
        public string AccessToken { get; set; }

        public string AuthId { get; set; }

        public string CustomerId { get; set; }

        public string SessionId { get; set; }

        public string UserType { get; set; }

        public string FullName { get; set; }

        public string RefreshToken { get; set; }

        public DateTime DateOfBirth { get; set; }

        public string LoginEmail { get; set; }

        public string Phone { get; set; }

        public string State { get; set; }

        public string LoginUrl { get; set; }

        public bool IsVerified { get; set; }

        public string LocationAlpha3 { get; set; }

        public string LocationAlpha2 { get; set; }

        public string Locale { get; set; }

        public bool IsAgent
        {
            get
            {
                return this.UserType?.ToLower() == "agent";
            }
        }

        public string IsAgentString
        {
            get
            {
                return this.IsAgent.ToString().ToLower();
            }
        }

        [JsonIgnore]
        public string Identifier
        {
            get
            {
                return !string.IsNullOrEmpty(this.CustomerId) && this.CustomerId != UserConstants.DefaultCustomerId ? this.CustomerId : this.SessionId ?? UserConstants.DefaultCustomerId;
            }
        }
    }
}
