using COE.AI.Infra.Data.Contracts;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;
using System.Text;

namespace COE.AI.Flow.Tests.Data
{
    [TestClass]
    public class ConversationFlowDataTests : FlowTestBase
    {
        IConversationFlowDefinitionRepository ConversationFlowDefinitionRepository { get; set; }

        public ConversationFlowDataTests()
        {
            this.ConversationFlowDefinitionRepository = this.GetService<IConversationFlowDefinitionRepository>();
        }

        [TestMethod]
        public void TestDefinitionDataRetrieval()
        {
            try
            {
                string id = "c812e88c-e02d-4e57-a297-45eb27d8ced2";
                var flowDefinition = this.ConversationFlowDefinitionRepository.GetByIdAsync(id).GetAwaiter().GetResult();
                Assert.IsNotNull(flowDefinition);
                Assert.AreEqual(id, flowDefinition.Id);
            }
            catch (Exception e)
            {
                throw e;
            }
        }
    }
}
