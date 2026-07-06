using COE.AI.Flow.Models;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Linq;

namespace COE.AI.Flow.Tests
{
    [TestClass]
    public class ConversationFlowValidationTest
    {
        [TestMethod]
        public void TestConversationFlow()
        {
        }

        public void TestConversationModel()
        {
            // Assume we already have the conversation ID (provided by the DirectLine API)
            // 
            var conversation = new ConversationFlow();

            // Data setup start
            conversation.StepIdToExecute = conversation.Steps.First().Id;
            conversation.Steps.First().ExecutionStatus = StepExecutionStatus.WaitingOnUserInput;
            // Data setup end

            // We're here now
            // 1. Get all the entities from Language Understanding (or a similar language parsing service) based on the user's utterance.
            // 2. Set all the values in the conversation.data object using entity names. Important thing is the name of the 
            // entity should match the key in the conversation data.
        }
    }
}
