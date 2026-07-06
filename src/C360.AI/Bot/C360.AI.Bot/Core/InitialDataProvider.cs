using C360.AI.Bot.Models;
using COE.AI.Common.Models;
using Microsoft.Extensions.Configuration;
using System;

namespace C360.AI.Bot.Core
{
    public class InitialDataProvider
    {
        private IConfiguration Configuration { get; set; }

        public InitialDataProvider(IConfiguration configuration)
        {
            this.Configuration = configuration;
        }

        public InitialData GetInitialData(C360UserData userData)
        {
            var accountsBaseUri = new Uri(this.Configuration["C360ApiEndpoints:Accounts"]);
            var accountServicesBaseUri = new Uri(this.Configuration["C360ApiEndpoints:AccountServices"]);
            return new InitialData
            {
                UserData = userData,
                ClaimSubmitUrl = new Uri(accountServicesBaseUri, this.Configuration["C360ApiEndpoints:ClaimSubmitPath"]).ToString(),
                RegistrationNumberFetchUrl = new Uri(accountsBaseUri, this.Configuration["C360ApiEndpoints:MotorPortfolioPath"]).ToString(),
                BaseUrl = this.Configuration["C360ApiEndpoints:BaseUrl"],
                RegistrationNumberValidationUrl = new Uri(accountsBaseUri, this.Configuration["C360ApiEndpoints:RegistrationNumberValidationPath"]).ToString(),
                SubscriptionKey = this.Configuration["C360ApiEndpoints:APIKey:Value"],
                AuxServicesUrl = this.Configuration["C360ApiEndpoints:AuxServices"],
                BlobStorageConnectionString = this.Configuration["BlobConnectionString"],
                BlobAccessTimeInDays = this.Configuration.GetValue<int>("BlobAccessTimeInDays"),
                ReCaptchaClientId = this.Configuration["ReCaptcha:ClientId"],
                ReCaptchaApiKey = this.Configuration["ReCaptcha:ApiKey"]
            };
        }
    }
}
