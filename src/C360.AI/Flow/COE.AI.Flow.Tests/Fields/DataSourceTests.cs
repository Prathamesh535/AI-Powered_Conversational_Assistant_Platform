using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Collections.Generic;
using System.Linq;

namespace COE.AI.Flow.Tests.Fields
{
    [TestClass]
    public class DataSourceTests : FlowTestBase
    {
        public DataSourceTests()
        {
            this.ConversationFlow = this.ConversationFlowExecutor.CreateConversationFlowFromIntent(this.ConversationId, null, "MotorClaim", this.InitialData).GetAwaiter().GetResult();
        }

        [TestMethod]
        public void TestGetSourceKeys()
        {
            var testData = FieldDataProvider.GetTestObject();

            var key1 = "payload.insuredItems.general.registrationNumber";
            var generatedKeys1 = this.FieldsResolverService.GetSourceKeys(testData, key1);
            Assert.IsTrue(generatedKeys1.Any() && generatedKeys1.Count == 5);

            var key2 = "payload.insuredItems.discounts.other";
            var generatedKeys2 = this.FieldsResolverService.GetSourceKeys(testData, key2);
            Assert.IsTrue(generatedKeys2.Any() && generatedKeys2.Count == 11);

            var testHomeClaimData = FieldDataProvider.GetTestHomeClaimResponse();
            var key3 = "payload.locations.coverages";
            var sourceKeys = this.FieldsResolverService.GetSourceKeys(testHomeClaimData, key3);
            Assert.IsNotNull(sourceKeys);
            Assert.IsTrue(sourceKeys.Any());
            Assert.IsTrue(sourceKeys.Count == 4);
            foreach (var key in sourceKeys)
            {
                var result = this.FieldsResolverService.GetValueFromObject(testHomeClaimData, key);
                Assert.IsNotNull(result);
            }
        }

        [TestMethod]
        public void TestVehicleNumberFetching()
        {
            var paramsInitStepId = "StepDefinition-VehicleNumberFetching-APIParamsInit";

            var paramsInitStep = this.ConversationFlow.Steps.FirstOrDefault(s => s.DefinitionId == paramsInitStepId);
            this.ConversationFlow.StepIdToExecute = paramsInitStep.Id;

            this.ConversationFlowExecutor.ContinueConversation(this.ConversationId, this.ConversationFlow, new Dictionary<string, string>(), "MotorClaim", null, this.InitialData, null);

            var nextStepId = this.ConversationFlow.StepIdToExecute;
        }
    }
}
