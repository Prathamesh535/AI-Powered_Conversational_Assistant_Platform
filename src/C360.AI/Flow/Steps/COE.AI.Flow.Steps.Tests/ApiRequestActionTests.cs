using COE.AI.Flow.Contracts.Conversation;
using COE.AI.Flow.Contracts.Fields;
using COE.AI.Flow.Core.Fields;
using COE.AI.Flow.Data.Static.ConversationFlow;
using COE.AI.Flow.Models;
using COE.AI.Flow.Steps.ApiRequest.Contracts;
using COE.AI.Flow.Steps.ApiRequest.Extensions;
using COE.AI.Flow.Tests;
using COE.AI.Infra.Models.API;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Linq;

namespace COE.AI.Flow.Steps.Tests
{
    [TestClass]
    public class ApiRequestActionTests : FlowTestBase
    {
        public IApiRequestActionExecutor Executor { get; private set; }

        public IConversationFlowDataProvider ConversationFlowDataProvider { get; private set; }

        private string _clientId;

        private string _apiKey;

        private string _baseUrl;

        private string _subscriptionKeyName;

        private string _subscriptionKeyValue;

        public ApiRequestActionTests()
        {
            var services = new ServiceCollection();
            services.AddApiRequestAction();
            services.AddScoped<IFieldsResolver, FieldsResolver>();
            services.AddScoped<IMappingService, MappingService>();
            var provider = services.BuildServiceProvider();
            this.Executor = provider.GetRequiredService<IApiRequestActionExecutor>();

            var definitions = ConversationFlowStaticDataProvider.CreateStaticDataSchema();
            var conversationFlowDefinition = ConversationFlowStaticDataProvider.CreateStaticConversationFlowDefinitions().First();
            conversationFlowDefinition.DataSchema = definitions;
            this.ConversationFlow = this.ConversationFlowExecutor.CreateConversationFlow("test-conversation", this.InitialData.UserData.CustomerId, conversationFlowDefinition, this.InitialData);

            // Manually execute the steps for headers generation and URL init.
            var urlsInitStep = this.ConversationFlow.Steps.FirstOrDefault(s => s.DefinitionId == "StepDefinition-Urls-Init");
            var headersGenerationStep = this.ConversationFlow.Steps.FirstOrDefault(s => s.DefinitionId == "StepDefinition-HeadersGeneration");

            this.StepExecutor.Execute(urlsInitStep, this.ConversationFlow, null);
            this.StepExecutor.Execute(headersGenerationStep, this.ConversationFlow, null);

            this._clientId = this.Configuration["ReCaptcha:ClientId"];
            this._apiKey = this.Configuration["ReCaptcha:ApiKey"];

            this._baseUrl = this.Configuration["C360ApiEndpoints:BaseUrl"];
            this._subscriptionKeyName = this.Configuration["C360ApiEndpoints:APIKey:Name"];
            this._subscriptionKeyValue = this.Configuration["C360ApiEndpoints:APIKey:Value"];
        }

        [TestMethod]
        public void TestApiRequest()
        {
            // StepDefinition-Accident-VehicleNumberFetching
            var apiStep = this.ConversationFlow.Steps.FirstOrDefault(s => s.DefinitionId == "StepDefinition-Accident-VehicleNumberFetching");
            var apiRequest = this.Executor.GetApiRequestFromStep(this.ConversationFlow, apiStep);
            var policyRisksUrl = $"{_baseUrl}/webstar/getPolicyRisks";

            Assert.IsNotNull(apiRequest);
            Assert.IsNotNull(apiRequest.Headers);
            Assert.IsNotNull(apiRequest.QueryParams);

            Assert.IsNull(apiRequest.Body);

            Assert.AreEqual(apiRequest.Headers.Count, 6);
            Assert.AreEqual(apiRequest.Url, policyRisksUrl);
            Assert.AreEqual(apiRequest.Method, HttpMethod.GET);

            Assert.IsTrue(apiRequest.Headers.Any(h => h.Key == "Content-Type" && h.Value == "application/json"));
            Assert.IsTrue(apiRequest.Headers.Any(h => h.Key == "usertype" && h.Value == this.InitialData.UserData.UserType));
            Assert.IsTrue(apiRequest.Headers.Any(h => h.Key == "client-id" && h.Value == _clientId));
            Assert.IsTrue(apiRequest.Headers.Any(h => h.Key == "api-key" && h.Value == _apiKey));
            Assert.IsTrue(apiRequest.Headers.Any(h => h.Key == "accesstoken" && h.Value == this.InitialData.UserData.AccessToken));
            Assert.IsTrue(apiRequest.Headers.Any(h => h.Key == _subscriptionKeyName && h.Value == _subscriptionKeyValue));
            Assert.IsTrue(!apiRequest.QueryParams.Any());

            // StepDefinition-Windscreen-VehicleNumberFetching
            apiStep = this.ConversationFlow.Steps.FirstOrDefault(s => s.DefinitionId == "StepDefinition-Windscreen-VehicleNumberFetching");
            apiRequest = this.Executor.GetApiRequestFromStep(this.ConversationFlow, apiStep);

            Assert.IsNotNull(apiRequest);
            Assert.IsNotNull(apiRequest.Headers);
            Assert.IsNotNull(apiRequest.QueryParams);

            Assert.IsNull(apiRequest.Body);

            Assert.AreEqual(apiRequest.Headers.Count, 6);
            Assert.AreEqual(apiRequest.Url, policyRisksUrl);
            Assert.AreEqual(apiRequest.Method, HttpMethod.GET);

            Assert.IsTrue(apiRequest.Headers.Any(h => h.Key == "Content-Type" && h.Value == "application/json"));
            Assert.IsTrue(apiRequest.Headers.Any(h => h.Key == "usertype" && h.Value == this.InitialData.UserData.UserType));
            Assert.IsTrue(apiRequest.Headers.Any(h => h.Key == "client-id" && h.Value == _clientId));
            Assert.IsTrue(apiRequest.Headers.Any(h => h.Key == "api-key" && h.Value == _apiKey));
            Assert.IsTrue(apiRequest.Headers.Any(h => h.Key == "accesstoken" && h.Value == this.InitialData.UserData.AccessToken));
            Assert.IsTrue(apiRequest.Headers.Any(h => h.Key == _subscriptionKeyName && h.Value == _subscriptionKeyValue));

            // StepDefinition-HomeClaim-LocationFetching
            var dateOfLoss = new DateTime(2023, 4, 10, 10, 2, 3);
            var policyNumber = "XXFHO1234567";

            // Execute the required steps to initialize the data.
            var dateTimeInputStep = this.ConversationFlow.Steps.FirstOrDefault(s => s.DefinitionId == "StepDefinition-HomeClaim-DateTimeOfLoss");
            dateTimeInputStep.ExecutionStatus = StepExecutionStatus.WaitingOnUserInput;
            this.StepExecutor.Execute(dateTimeInputStep, this.ConversationFlow, dateOfLoss);

            var policyNumberInputStep = this.ConversationFlow.Steps.FirstOrDefault(s => s.DefinitionId == "StepDefinition-HomeClaim-PolicyNumberInput");
            policyNumberInputStep.ExecutionStatus = StepExecutionStatus.WaitingOnUserInput;
            this.StepExecutor.Execute(policyNumberInputStep, this.ConversationFlow, policyNumber);

            var homeClaimApiDataInit = this.ConversationFlow.Steps.FirstOrDefault(s => s.DefinitionId == "StepDefinition-HomeClaim-LocationFetching-APIParamsInit");
            this.StepExecutor.Execute(homeClaimApiDataInit, this.ConversationFlow, null);

            apiStep = this.ConversationFlow.Steps.FirstOrDefault(s => s.DefinitionId == "StepDefinition-HomeClaim-LocationFetching");
            apiRequest = this.Executor.GetApiRequestFromStep(this.ConversationFlow, apiStep);
            var locationUrl = $"{this._baseUrl}/account-services/policies/home/{policyNumber}/insured-properties";

            Assert.IsNotNull(apiRequest);
            Assert.IsNotNull(apiRequest.Headers);
            Assert.IsNotNull(apiRequest.QueryParams);

            Assert.IsNull(apiRequest.Body);

            Assert.AreEqual(apiRequest.Headers.Count, 4);
            Assert.AreEqual(apiRequest.QueryParams.Count, 1);
            Assert.AreEqual(apiRequest.Url, locationUrl);
            Assert.AreEqual(apiRequest.Method, HttpMethod.GET);

            Assert.IsTrue(apiRequest.Headers.Any(h => h.Key == "Content-Type" && h.Value == "application/json"));
            Assert.IsTrue(apiRequest.Headers.Any(h => h.Key == "client-id" && h.Value == _clientId));
            Assert.IsTrue(apiRequest.Headers.Any(h => h.Key == "api-key" && h.Value == _apiKey));
            Assert.IsTrue(apiRequest.Headers.Any(h => h.Key == _subscriptionKeyName && h.Value == _subscriptionKeyValue));
        }

        [TestMethod]
        public void TestGet()
        {
            var apiStep = this.ConversationFlow.Steps.FirstOrDefault(s => s.DefinitionId == "StepDefinition-Accident-VehicleNumberFetching");
            var result = this.Executor.ExecuteAction(this.ConversationFlow, apiStep).GetAwaiter().GetResult();

            Assert.IsNotNull(result);

            // TODO: Finish this test after the gateway is up.
        }

        [TestMethod]
        public void TestPost()
        {
        }

        [TestMethod]
        public void TestPut()
        {
        }

        [TestMethod]
        public void TestDelete()
        {
        }
    }
}
