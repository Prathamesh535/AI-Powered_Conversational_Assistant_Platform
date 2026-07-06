using COE.AI.Flow.Models.Fields;
using COE.AI.Flow.Models.Steps;
using COE.AI.Common.Models.Infra.Persistence;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;

namespace COE.AI.Flow.Models
{
    public class ConversationFlow : IConversationFlowBase, IBasePersistable
    {
        public ConversationFlow()
        {
            this.Id = Guid.NewGuid().ToString("N");
            this.Steps = new List<Step>();
            this.Data = new List<Field>();
        }

        public string? Id { get; set; }

        public string? DefinitionId { get; set; }

        public string? ConversationId { get; set; }

        public string? UserId { get; set; }

        public List<Step> Steps { get; set; }

        public string? StepIdToExecute { get; set; }

        public string? LastExecutedStepId { get; set; }

        /// <summary>
        /// The initial data of the conversation.
        /// This is optional and hence nullable.
        /// </summary>
        public object? InitialData { get; set; }

        public bool IsInterruptInProgress { get; set; }

        public ConversationFlowTriggerType TriggerType { get; set; }

        public List<Field> Data { get; set; }

        public bool IsResumptionEnabled { get; set; } = true;

        public string? ResumptionText { get; set; }

        [JsonIgnore]
        public Step? LastExectuedStep
        {
            get
            {
                return this.Steps?.LastOrDefault(s => string.Equals(s.Id, this.LastExecutedStepId));
            }
        }

        [JsonIgnore]
        public Step? LastPendingStep
        {
            get
            {
                return this.Steps?.LastOrDefault(s => s.ExecutionStatus != StepExecutionStatus.Completed && s.Type != StepType.PendingClaimConfirmationStep);
            }
        }

        [JsonIgnore]
        public Step? StepToExecute
        {
            get
            {
                return this.Steps?.FirstOrDefault(s => string.Equals(s.Id, this.StepIdToExecute));
            }
        }

        [JsonIgnore]
        public Step? ResumptionConfirmationStep
        {
            get
            {
                // TODO VALIDATION: One flow should have only one confirmation step.
                return this.Steps?.FirstOrDefault(s => s.Type == StepType.PendingClaimConfirmationStep);
            }
        }

        [JsonIgnore]
        public Step? InterruptionConfirmationStep
        {
            get
            {
                return this.Steps?.FirstOrDefault(s => s.Type == StepType.InterruptConfirmationStep);
            }
        }

        [JsonIgnore]
        public Step? InterruptedStep
        {
            get
            {
                return this.Steps?.FirstOrDefault(s => s.ExecutionStatus == StepExecutionStatus.Interrupted);
            }
        }

        [JsonIgnore]
        public Step? LogoutNotificationStep
        {
            get
            {
                return this.Steps?.FirstOrDefault(s => s.Type == StepType.LogoutNotificationStep);
            }
        }

        public string Type => nameof(ConversationFlow);
    }
}
