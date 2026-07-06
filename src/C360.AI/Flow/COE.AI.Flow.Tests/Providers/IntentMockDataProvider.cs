using COE.AI.Flow.Models;
using System.Collections.Generic;

namespace COE.AI.Flow.Tests.Providers
{
    public class IntentMockDataProvider
    {
        public static List<Intent> GetMockIntents()
        {
            return new List<Intent>
            {
                new Intent
                {
                    Id = "1",
                    Key = "MotorClaim",
                    ConversationFlowDefinitionId = "ConversationFlowDefinition-1",
                    StepDefinitionId = "StepDefinition-1.2",
                },
                new Intent
                {
                    Id = "2",
                    Key = "Claim.General",
                    ConversationFlowDefinitionId = "ConversationFlowDefinition-1",
                    StepDefinitionId = "StepDefinition-1.1",
                },
                new Intent
                {
                    Id = "3",
                    Key = "MotorClaim.Accident",
                    ConversationFlowDefinitionId = "ConversationFlowDefinition-1",
                    StepDefinitionId = "StepDefinition-2.1",
                },
                new Intent
                {
                    Id = "4",
                    Key = "MotorClaim.Windscreen",
                    ConversationFlowDefinitionId = "ConversationFlowDefinition-1",
                    StepDefinitionId = "StepDefinition-Windscreen-SubTypeDefinition",
                },
                new Intent
                {
                    Id = "5",
                    Key = "HomeClaim",
                    ConversationFlowDefinitionId = "ConversationFlowDefinition-1",
                    StepDefinitionId = "StepDefinition-HomeClaim-TypeMapping",
                },
            };
        }
    }
}
