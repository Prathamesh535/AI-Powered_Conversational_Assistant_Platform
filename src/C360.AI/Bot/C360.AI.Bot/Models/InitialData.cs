using COE.AI.Common.Models;

namespace C360.AI.Bot.Models
{
    public class InitialData
    {
        public InitialData()
        {
            this.UserData = new C360UserData();
        }

        public C360UserData UserData { get; set; }

        // TODO: These properties should be within the flow, specific to each environment
        public string ClaimSubmitUrl { get; set; }

        public string RegistrationNumberValidationUrl { get; set; }

        public string RegistrationNumberFetchUrl { get; set; }

        public string BaseUrl { get; set; }

        public string AuxServicesUrl { get; set; }

        public string SubscriptionKey { get; set; }

        public string BlobStorageConnectionString { get; set; }

        public int BlobAccessTimeInDays { get; set; }
        public string ReCaptchaClientId { get; set; }
        public string ReCaptchaApiKey { get; set; }
        // END TODO
    }
}
