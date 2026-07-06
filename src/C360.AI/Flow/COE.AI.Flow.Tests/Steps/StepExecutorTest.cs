using COE.AI.Flow.Models;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Linq;

namespace COE.AI.Flow.Tests.Steps
{
    [TestClass]
    public class StepExecutorTest : FlowTestBase
    {
        public StepExecutorTest()
        {
            this.ConversationFlow = this.ConversationFlowExecutor.CreateConversationFlowFromIntent(this.ConversationId, null, "MotorClaim", this.InitialData).GetAwaiter().GetResult();
        }

        [TestMethod]
        public void TestGettingNextStep()
        {
            this.ConversationFlow.Data.Find(d => d.Key == "PolicyNo").Value = "TTFHO08617AB"; // Wrong Policy Number
            this.ConversationFlow.Data.Find(d => d.Key == "DateTimeOfLoss").Value = new DateTime(2021, 05, 12);

            var policyNumberStep = this.ConversationFlow.Steps.SingleOrDefault(s => s.DefinitionId == "StepDefinition-HomeClaim-PolicyNumberInput");
            policyNumberStep.ExecutionStatus = StepExecutionStatus.Completed;

            var dateOfLossStep = this.ConversationFlow.Steps.SingleOrDefault(s => s.DefinitionId == "StepDefinition-HomeClaim-DateTimeOfLoss");
            dateOfLossStep.ExecutionStatus = StepExecutionStatus.Completed;

            var policyNumberStepName = "StepDefinition-HomeClaim-PolicyNumberInput";
            var apiCallStepName = "StepDefinition-HomeClaim-LocationFetching";
            var validationStepName = "StepDefinition-HomeClaim-LocationValidation";
            var apiParamsInitStep = this.ConversationFlow.Steps.SingleOrDefault(s => s.DefinitionId == "StepDefinition-HomeClaim-LocationFetching-APIParamsInit");

            var apiParamsStepResult = this.StepExecutor.Execute(apiParamsInitStep, this.ConversationFlow, null);

            Assert.AreEqual(apiParamsInitStep.ExecutionStatus, StepExecutionStatus.Completed);
            Assert.AreEqual(apiParamsInitStep.Action.Status, StepActionStatus.CompletedSuccessfully);

            var apiCallStep = this.StepExecutor.GetNextStepToExecute(this.ConversationFlow, apiParamsInitStep);
            Assert.AreEqual(apiCallStep.DefinitionId, apiCallStepName);

            var apiCallStepResult = this.StepExecutor.Execute(apiCallStep, ConversationFlow, null);

            Assert.AreEqual(apiCallStep.ExecutionStatus, StepExecutionStatus.Completed);
            Assert.AreEqual(apiCallStep.Action.Status, StepActionStatus.CompletedUnsuccessfully);

            var validationStep = this.StepExecutor.GetNextStepToExecute(this.ConversationFlow, apiCallStep);
            Assert.AreEqual(validationStep.DefinitionId, validationStepName);

            var nextStep = this.StepExecutor.GetNextStepToExecute(this.ConversationFlow, validationStep);

            Assert.AreEqual(nextStep.DefinitionId, policyNumberStepName);

            Assert.AreEqual(apiCallStep.ExecutionStatus, StepExecutionStatus.NotStarted);
            Assert.AreEqual(apiCallStep.Action.Status, StepActionStatus.NotStarted);
        }

        [TestMethod]
        public void TestResettingOfSteps()
        {
            var policyNumberStep = this.ConversationFlow.Steps.SingleOrDefault(s => s.DefinitionId == "StepDefinition-HomeClaim-PolicyNumberInput");
            var dateOfLossStep = this.ConversationFlow.Steps.SingleOrDefault(s => s.DefinitionId == "StepDefinition-HomeClaim-DateTimeOfLoss");
            var apiParamsInitStep = this.ConversationFlow.Steps.SingleOrDefault(s => s.DefinitionId == "StepDefinition-HomeClaim-LocationFetching-APIParamsInit");
            var apiCallStep = this.ConversationFlow.Steps.SingleOrDefault(s => s.DefinitionId == "StepDefinition-HomeClaim-LocationFetching");
            var validationStep = this.ConversationFlow.Steps.SingleOrDefault(s => s.DefinitionId == "StepDefinition-HomeClaim-LocationValidation");

            this.ConversationFlow.Data.Find(d => d.Key == "PolicyNo").Value = "TTFHO0861783";
            policyNumberStep.ExecutionStatus = StepExecutionStatus.Completed;

            this.ConversationFlow.Data.Find(d => d.Key == "DateTimeOfLoss").Value = new DateTime(2021, 05, 12);
            dateOfLossStep.ExecutionStatus = StepExecutionStatus.Completed;

            this.StepExecutor.Execute(apiParamsInitStep, this.ConversationFlow, null);

            this.StepExecutor.Execute(apiCallStep, ConversationFlow, null);

            validationStep.ExecutionStatus = StepExecutionStatus.Completed;

            Assert.AreEqual(apiParamsInitStep.ExecutionStatus, StepExecutionStatus.Completed);
            Assert.IsNotNull(apiParamsInitStep.Action.Result);
            Assert.AreEqual(apiParamsInitStep.Action.Status, StepActionStatus.CompletedSuccessfully);

            Assert.AreEqual(apiCallStep.ExecutionStatus, StepExecutionStatus.Completed);
            Assert.IsNotNull(apiCallStep.Action.Result);
            Assert.AreEqual(apiCallStep.Action.Status, StepActionStatus.CompletedSuccessfully);

            this.StepExecutor.ResetCompletedSteps(validationStep, ConversationFlow);

            Assert.AreEqual(policyNumberStep.ExecutionStatus, StepExecutionStatus.NotStarted);

            Assert.AreEqual(dateOfLossStep.ExecutionStatus, StepExecutionStatus.NotStarted);

            Assert.AreEqual(apiParamsInitStep.ExecutionStatus, StepExecutionStatus.NotStarted);
            Assert.IsNull(apiParamsInitStep.Action.Result);
            Assert.AreEqual(apiParamsInitStep.Action.Status, StepActionStatus.NotStarted);

            Assert.AreEqual(apiCallStep.ExecutionStatus, StepExecutionStatus.NotStarted);
            Assert.IsNull(apiCallStep.Action.Result);
            Assert.AreEqual(apiCallStep.Action.Status, StepActionStatus.NotStarted);

            Assert.AreEqual(validationStep.ExecutionStatus, StepExecutionStatus.NotStarted);
        }
    }
}
