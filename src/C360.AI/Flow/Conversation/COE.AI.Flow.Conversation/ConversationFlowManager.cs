using COE.AI.Common.Exceptions;
using COE.AI.Common.Exceptions.Steps;
using COE.AI.Flow.Contracts.Conversation;
using COE.AI.Flow.Contracts.Fields;
using COE.AI.Flow.Contracts.Intents;
using COE.AI.Flow.Contracts.Steps;
using COE.AI.Flow.Core;
using COE.AI.Flow.Models;
using COE.AI.Flow.Models.Steps;
using COE.AI.Infra.Contracts.Caching;
using COE.AI.Services.Logging;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace COE.AI.Flow.Conversation
{
    public class ConversationFlowManager : BaseFlowService, IConversationFlowManager
    {
        public IIntentService IntentService { get; private set; }

        public IFieldsResolver FieldResolverService { get; private set; }

        public IConversationFlowDataProvider ConversationFlowDataProvider { get; private set; }

        public IStepExecutor StepExecutor { get; private set; }

        public ConversationFlowManager(IIntentService intentService, IFieldsResolver fieldsResolverService, 
            IConversationFlowDataProvider conversationFlowDataProvider, IStepExecutor stepExecutor, ILogger logger, ICacheProvider cacheProvider) : base(logger, cacheProvider)
        {
            this.IntentService = intentService;
            this.FieldResolverService = fieldsResolverService;
            this.ConversationFlowDataProvider = conversationFlowDataProvider;
            this.StepExecutor = stepExecutor;
        }

        public ConversationResult ContinueConversation(string conversationId, ConversationFlow conversationFlow, Dictionary<string, string> entities, string intentName, object? userInput, object? initialData, string? userIdentifier)
        {
            // Get the step id to execute using the index step id from cache
            // Get the step and get the skip configuration to see the next step id 
            // assign that next step id to the StepIdToExecute property of flow

            /*
             * 1. Validate if the given intent belongs to the current conversation
             *      1. a. If it doesn't, handle interruptions
             *      1. b. If does, go to 2.
             *      
             *  2. Map entities to the conversation data fields which are empty. (those that are null)
             *      What if they are not null? Not sure. Need to think.
             *      
             *  3. Get the step to execute using the StepIdToExecute property.
             *      3. a. The step is not started (initial step, e.g.)
             *      3. b. The step is waiting for user input.
             *  
             *  4. StepExecutor.Execute(step that was just found)
             *  
             *  5. Switch on result.ExecutedStep.ExecutionStatus
             *      5. a. If it's skipped, get the next step for execution. -- Do this iteratively till a step is found that requires user input.
             *      5. b. If it's Completed -- Get the next step to execute iteratively till a step is found
             *          -> When the step is found, make its ID the StepIdToExecute.
             *      5. c. If it's WaitingForInput -- Get the result of the step using the result type and send it the user.
             *      
             *      5. d. If the step is completed and it is the termination step, mark the conversation as complete and store it in the DB.
             */

            if (JsonConvert.SerializeObject(conversationFlow.InitialData) != JsonConvert.SerializeObject(initialData))
            {
                conversationFlow.InitialData = initialData;
                MapPreInitiationStep(conversationFlow);
                this.ConversationFlowDataProvider.CacheConversationFlow(conversationId, userIdentifier, conversationFlow);
            }

            Step currentStep = new Step();
            ConversationResult conversationResult = new ConversationResult { 
                ConversationId = conversationId
            };
            try
            {
                var isNoneIntent = !string.IsNullOrEmpty(intentName) && string.Equals(intentName.ToLower(), "none");
                var isIntentEmpty = string.IsNullOrEmpty(intentName);
                var isIntentWithinFlow = IntentService.GetConversationFlowIntents(conversationFlow.DefinitionId).Any(intent => String.Equals(intent.Key, intentName));
                var isInterruption = !isIntentEmpty && !isNoneIntent && !isIntentWithinFlow;

                if (isInterruption)
                {
                    Step interruptionStep = conversationFlow.Steps.SingleOrDefault(s => s.Result.Type == StepResultType.Interruption);
                    this.StepExecutor.MapInputToStep(interruptionStep, userInput);
                    conversationFlow.ResumptionText = conversationFlow?.Data?.FirstOrDefault(d => d.IsDifferentiator).Value?.ToString();
                    conversationFlow.IsInterruptInProgress = true;
                }
                else if (entities != null && entities.Any())
                {
                    conversationFlow.Data = this.FieldResolverService.MapEntitiesToFields(entities, conversationFlow.Data);
                }
                
                if (conversationFlow.IsInterruptInProgress)
                {
                    currentStep = conversationFlow.Steps
                            .FirstOrDefault(step => step.Type == StepType.InterruptConfirmationStep);
                    if (userInput.GetType() != typeof(bool))
                    {
                        currentStep.ExecutionStatus = StepExecutionStatus.NotStarted;
                    }

                    if (isInterruption)
                    {
                        var previousStep = conversationFlow.Steps.FirstOrDefault(s => string.Equals(s.Id, conversationFlow.StepIdToExecute));
                        previousStep.ExecutionStatus = StepExecutionStatus.Interrupted;
                    }

                    if (currentStep == null || string.IsNullOrEmpty(currentStep.Id))
                    {
                        throw new StepNotFoundException("Invalid Interruption Step");
                    }

                    // 3. If conversationFlow.IsInterruptionInProgress is true and user input is false :
                    //    Return the Step from StepIdToExecute of conversation flow and resume the regular flow
                }
                else
                {
                    currentStep = conversationFlow.Steps
                   .FirstOrDefault(step => string.Equals(step.Id, conversationFlow.StepIdToExecute));

                    if (currentStep == null || string.IsNullOrEmpty(currentStep.Id))
                    {
                        throw new StepNotFoundException("Invalid Current Step");
                    }
                }

                StepExecutionResult currentStepResult = this.StepExecutor.Execute(currentStep, conversationFlow, userInput);

                switch (currentStepResult.ExecutedStep.ExecutionStatus)
                {
                    case StepExecutionStatus.Completed:
                    case StepExecutionStatus.Skipped:
                        if (currentStepResult.ExecutedStep.ExecutionStatus == StepExecutionStatus.Skipped)
                        {
                            currentStep = this.StepExecutor.GetNextStepToExecute(conversationFlow, currentStep);
                            // TODO VALIDATION: Every step should have a result. If nothing is shown to the user. The step should have a None result.
                            while (this.StepExecutor.ShouldSkipStep(conversationFlow, currentStep))
                            {
                                currentStep.ExecutionStatus = StepExecutionStatus.Skipped;
                                currentStep = this.StepExecutor.GetNextStepToExecute(conversationFlow, currentStep);
                                if (currentStep == null || string.IsNullOrEmpty(currentStep.Id))
                                {
                                    throw new StepNotFoundException("Invalid Current Step");
                                }
                            }
                        }
                        else
                        {
                            if (currentStep.Type == StepType.InterruptConfirmationStep
                            || currentStep.Type == StepType.TerminationConfirmation)
                            {

                                currentStepResult.ExecutedStep.ExecutionStatus = StepExecutionStatus.NotStarted;
                                currentStep = this.StepExecutor.GetNextStepToExecute(conversationFlow, currentStep);

                            }
                            else
                            {
                                var nextStep = this.StepExecutor.GetNextStepToExecute(conversationFlow, currentStep);
                                conversationFlow.LastExecutedStepId = currentStep.Id;
                                currentStep = nextStep;
                            }
                            if (currentStep == null || string.IsNullOrEmpty(currentStep.Id))
                            {
                                throw new StepNotFoundException("Invalid Current Step");
                            }
                        }
                        
                        currentStepResult = this.StepExecutor.Execute(currentStep, conversationFlow, userInput);
                        while (currentStep.Result.Type == StepResultType.None || currentStep.ExecutionStatus == StepExecutionStatus.Skipped
                            || currentStep.Result.Type == StepResultType.Termination)
                        {
                            var nextStep = this.StepExecutor.GetNextStepToExecute(conversationFlow, currentStep);

                            if (currentStep.ExecutionStatus != StepExecutionStatus.Skipped)
                            {
                                conversationFlow.LastExecutedStepId = currentStep.Id;
                            }

                            currentStep = nextStep;
                            currentStepResult = this.StepExecutor.Execute(currentStep, conversationFlow, userInput);
                        }

                        conversationFlow.StepIdToExecute = currentStep.Id;

                        this.ConversationFlowDataProvider.CacheConversationFlow(conversationId, userIdentifier, conversationFlow);

                        if (currentStep.Type == StepType.TerminationStep &&
                            currentStepResult.ExecutedStep.ExecutionStatus == StepExecutionStatus.Completed)
                        {
                            conversationResult.IsTerminated = true;
                            conversationResult.StepResult= currentStepResult;
                            this.ConversationFlowDataProvider.DeleteCachedConversation(conversationId, userIdentifier);
                            if (!string.IsNullOrEmpty(userIdentifier))
                            {
                                this.ConversationFlowDataProvider.DeleteCachedFormData(userIdentifier);
                            }

                            conversationResult.IsLastExecutionSuccessful = true;
                            if(currentStep.Result.Type == StepResultType.Interruption && conversationFlow.InterruptedStep != null)
                            {
                                conversationFlow.StepIdToExecute = conversationFlow.InterruptedStep.Id;
                                conversationFlow.InterruptedStep.ExecutionStatus = StepExecutionStatus.NotStarted;
                                conversationFlow.IsInterruptInProgress = false;
                                if (conversationFlow.InterruptionConfirmationStep != null)
                                {
                                    conversationFlow.InterruptionConfirmationStep.ExecutionStatus = StepExecutionStatus.NotStarted;
                                    currentStep.ExecutionStatus = StepExecutionStatus.NotStarted;
                                }
                                
                                this.ConversationFlowDataProvider.CacheConversationFlow(conversationId, userIdentifier, conversationFlow);
                            }

                            return conversationResult;
                        }

                        break;

                    case StepExecutionStatus.WaitingOnUserInput:
                        break;

                    default:
                        throw new FlowException("Inavlid Execution Status of Current Step Result");
                }

                if (conversationFlow.IsInterruptInProgress && string.Equals(currentStep.Id, conversationFlow.StepIdToExecute))
                {
                    conversationFlow.IsInterruptInProgress = false;
                }

                this.ConversationFlowDataProvider.CacheConversationFlow(conversationId, userIdentifier, conversationFlow);

                if (currentStep.Type == StepType.TerminationStep)
                {
                    conversationResult.IsTerminated = true;
                }

                conversationResult.StepResult = currentStepResult;
                conversationResult.IsLastExecutionSuccessful = true;
                conversationResult.ConversationId = conversationFlow.ConversationId;
                return conversationResult;
            }
            catch (FlowException ex)
            {
                this.LogFlowError(this.GetType().Name, conversationId, ex, conversationFlow, conversationFlow?.StepIdToExecute, userIdentifier, userInput, initialData);
                conversationResult.ExecutionException = ex;
                conversationResult.IsTerminated = true;
            }
            catch (Exception ex)
            {
                this.LogFlowError(this.GetType().Name, conversationId, ex, conversationFlow, conversationFlow?.StepIdToExecute, userIdentifier, userInput, initialData);
                throw ex;
            }

            return conversationResult;
            // Call the field mapper to map all the entities to conversation data, whose values are empty using the entity names as the keys.
            // Get the conversation flow from the cache
            // Then get the last executed step ID -> which could be the step that is currently waiting for user input
        }

        public async Task<ConversationFlow?> CreateConversationFlowFromIntent(string conversationId, string? userIdentifier, string intent, object initialData)
        {
            // Get the flow definition using the instent name/key.
            var result = await this.IntentService.GetConversationFlowDefinition(intent);
            if (result == null)
            {
                return null;
            }

            var flowDefinition = result.ConversationFlowDefinition;
            
            var conversationFlow = this.CreateConversationFlow(conversationId, userIdentifier, flowDefinition, initialData, result?.StepDefinition, intent);

            // Cache the conversation flow
            this.ConversationFlowDataProvider.CacheConversationFlow(conversationId, userIdentifier, conversationFlow);

            return conversationFlow;
        }

        public ConversationFlow CreateConversationFlow(string conversationId, string? userIdentifier, ConversationFlowDefinition flowDefinition, object initialData, StepDefinition? firstStepDefinition = null, string? intent = null)
        {
            var stepDefinitions = flowDefinition.StepDefinitions;
            // Create a conversation flow from the definition.
            var conversationFlow = new ConversationFlow
            {
                ConversationId = conversationId,
                UserId = userIdentifier,
                DefinitionId = flowDefinition.Id,
                TriggerType = ConversationFlowTriggerType.Intent,
                InitialData = initialData,
                IsResumptionEnabled = flowDefinition.IsResumptionEnabled,
            };

            conversationFlow.Data = this.FieldResolverService.GetFieldsFromDefinitions(flowDefinition.DataSchema);

            conversationFlow.Steps = this.StepExecutor.CreateStepsFromDefinitions(stepDefinitions, conversationFlow);

            if (!string.IsNullOrEmpty(intent))
            {
                // Iterate over the PreInitiationSteps and execute all of them
                MapPreInitiationStep(conversationFlow);
            }

            Step? firstStep = null;
            // If the step definition is null in the intent lookup result, use the initiation step as the first step
            if (firstStepDefinition == null)
            {
                firstStep = conversationFlow.Steps.Find(s => s.Type == StepType.InitiationStep);
            }
            // Else, use the step definition ID from the intent lookup result as the first step
            else
            {
                firstStep = conversationFlow.Steps.Find(s => string.Equals(firstStepDefinition.Id, s.DefinitionId));
            }

            // Set the step ID to execute as the first step's ID
            conversationFlow.StepIdToExecute = firstStep.Id;

            return conversationFlow;
        }

        public void MapPreInitiationStep(ConversationFlow conversationFlow)
        {
            var preInitiationStep = conversationFlow.Steps.FirstOrDefault(s => s.Type == StepType.PreInitiationStep);
            if (preInitiationStep != null)
            {
                do
                {
                    var stepResult = this.StepExecutor.Execute(preInitiationStep, conversationFlow, null);
                    if (stepResult?.ExecutedStep == null)
                    {
                        break;
                    }

                    preInitiationStep = this.StepExecutor.GetNextStepToExecute(conversationFlow, stepResult.ExecutedStep);
                } while (preInitiationStep.Type == StepType.PreInitiationStep);
            }
        }
    }
}
