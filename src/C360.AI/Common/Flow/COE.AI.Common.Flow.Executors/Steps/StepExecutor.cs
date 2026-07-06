using COE.AI.Common.Exceptions;
using COE.AI.Common.Exceptions.Fields;
using COE.AI.Common.Exceptions.Steps;
using COE.AI.Flow.Contracts.Conversation;
using COE.AI.Flow.Contracts.Fields;
using COE.AI.Flow.Contracts.Steps;
using COE.AI.Flow.Models;
using COE.AI.Flow.Models.Steps;
using COE.AI.Flow.Models.Steps.Actions;
using COE.AI.Flow.Models.Steps.Results.ButtonMenu;
using COE.AI.Flow.Models.Steps.Results.FileUpload;
using COE.AI.Flow.Steps.Core.Contracts;
using COE.AI.Infra.Contracts.Caching;
using COE.AI.Services.Core.Configuration;
using COE.AI.Services.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace COE.AI.Flow.Core.Steps
{
    public class StepExecutor : BaseFlowService, IStepExecutor
    {
        public IStepConditionResolver StepConditionResolver { get; private set; }

        public IStepActionFactory StepActionFactory { get; private set; }

        public IFieldsResolver FieldsResolverService { get; private set; }

        public IConversationFlowDataProvider ConversationFlowDataProvider { get; private set; }

        public ConfigurationService ConfigurationService { get; }

        private string _defaultLocale;

        public StepExecutor(IStepConditionResolver stepConditionResolver, IStepActionFactory stepActionFactory, IFieldsResolver fieldsResolverService,
            IConversationFlowDataProvider conversationFlowDataProvider, ILogger logger, ICacheProvider cacheProvider, ConfigurationService configurationService) : base(logger, cacheProvider)
        {
            this.StepConditionResolver = stepConditionResolver;
            this.StepActionFactory = stepActionFactory;
            this.FieldsResolverService = fieldsResolverService;
            this.ConversationFlowDataProvider = conversationFlowDataProvider;
            this.ConfigurationService = configurationService;

            this._defaultLocale = this.ConfigurationService.DefaultLocale;
        }

        public StepExecutionResult Execute(Step step, ConversationFlow conversationFlow, object? userInput)
        {
            // TODO : 1. If conversationFlow.IsInterruptInProgress is true and user input is neither true or false :
            //              Return the same step with StepExecutionStatus as WaitingUserInput - Done
            //        2. If conversationFlow.IsInterruptInProgress is true and user input is true :
            //              Return the Step which is referenced by the next step id inside interruption step with 
            //              StepExecutionStatus as Completed
            //        3. If conversationFlow.IsInterruptionInProgress is true and user input is false :
            //              Return the Step from StepIdToExecute of conversation flow and resume the regular flow


            // TODO: None Intent - Unknown user input - Prompt the user that the bot did not understand the input.
            //       How to handle yes, no, button select, etc.
            //       What does the step expect? Is the input in accordance with what 

            // If the step requries user input
            //      wait for user input - this includes file upload
            // Else if the step contains data maps
            //      execute all the data maps whose source values are not null and set the IsComplete
            // Execute the action
            //      if there are data maps whose source is the step action, execute the mapping for those

            // Order of precedence of operations:
            // User input always comes first
            // Then the data maps
            // Then the action
            // Then the action-related data maps
            // If data mapping has to be done before the input, a None step should be created with just the data maps.

            var result = new StepExecutionResult
            {
                ExecutedStep = step,
            };

            try
            {
                // If the step is a new step
                if (step.ExecutionStatus == StepExecutionStatus.NotStarted)
                {
                    if (step.Result.Type == StepResultType.Termination && userInput != null)
                    {
                        this.MapInputToStep(step, userInput);
                    }

                    if (step.Type == StepType.InterruptConfirmationStep)
                    {
                        if (userInput == null || userInput.GetType() != typeof(bool))
                        {
                            step.ExecutionStatus = StepExecutionStatus.WaitingOnUserInput;
                            return result;
                        }
                    }
                    else
                    {
                        // Check if the step can be skipped.
                        if (this.ShouldSkipStep(conversationFlow, step))
                        {
                            if (step.Type != StepType.PreInitiationStep)
                            {
                                // Set the step's execution status
                                step.ExecutionStatus = StepExecutionStatus.Skipped;
                            }

                            return result;
                        }
                        // Check if the step needs any user input - If the step has a result or a user input source in any of its data maps.
                        // Should the validations check for the presence of StepInput data maps when the result is not null?
                        else if (step.Result != null)
                        {
                            if (step.Result.Type != StepResultType.None && step.Result.IsUserInputRequired)
                            {
                                // TODO VALIDATION: step.DataMaps.Any(m => m.Source.SourceType == StepDataSourceType.StepInput) cannot be true if step.Result.Type == None.
                                // TODO VALIDATION: step.Result.Type = StepResultType.Unknown should not be allowed while creating a step.

                                // Set the step's status to InProgress
                                step.ExecutionStatus = StepExecutionStatus.WaitingOnUserInput;

                                // Return the step result right away.
                                return result;
                            }
                            else
                            {
                                try
                                {
                                    this.MapDataInStep(step, conversationFlow);

                                    if (step.Action == null)
                                    {
                                        step.ExecutionStatus = this.GetStepCompletionStatus(conversationFlow, step);
                                        return result;
                                    }
                                }
                                catch (FlowException e)
                                {
                                    step.ExecutionStatus = StepExecutionStatus.Aborted;
                                    result.ExecutionException = e;
                                    this.LogFlowError(this.GetType().Name, conversationFlow.ConversationId ?? string.Empty,
                                        e, conversationFlow, conversationFlow?.StepIdToExecute, conversationFlow?.UserId, step?.Input, conversationFlow?.InitialData);
                                    return result;
                                }
                                catch (Exception e)
                                {
                                    this.LogFlowError(this.GetType().Name, conversationFlow.ConversationId ?? string.Empty,
                                        e, conversationFlow, conversationFlow?.StepIdToExecute, conversationFlow?.UserId, step?.Input, conversationFlow?.InitialData);
                                    throw e;
                                }
                            }
                        }
                    }
                }

                // If the step is in progess
                if (step.ExecutionStatus == StepExecutionStatus.WaitingOnUserInput)
                {
                    // Map input to the step.
                    //this.MapInputToStep(step, userInput); // TODO: Check for data maps to user input whereever required.

                    if (userInput != null)
                    {
                        this.MapInputToStep(step, userInput);
                    }

                    if (step.Type == StepType.InterruptConfirmationStep)
                    {
                        if (userInput != null && !(bool)userInput)
                        {
                            conversationFlow.IsInterruptInProgress = false;
                        }
                    }
                    // Check if the step can be skipped.
                    else
                    {
                        if (this.ShouldSkipStep(conversationFlow, step))
                        {
                            // Set the step's execution status
                            step.ExecutionStatus = StepExecutionStatus.Skipped;
                            return result;
                        }
                    }

                    if (step.DataMaps.Any(m => m.Source.SourceType == DataSourceType.StepInput) && userInput != null)
                    {
                        this.MapDataInStep(step, conversationFlow);
                    }
                }

                // Check the completion conditions.
                var violation = this.GetCompletionViolations();
                // If all the conditions are met or no conditions are present, set the ExecutionStatus on the step.
                if (violation == null)
                {
                    // Check if the step has an associated action.
                    if (step.Action != null)
                    {
                        // If it does, get and execute the action.
                        var actionResult = this.ExecuteAction(conversationFlow, step, step.Action);

                        this.MapActionResultToStep(conversationFlow, step, actionResult);

                        // If the action has failed, mark the step as ActionFailed
                        if (actionResult.Error != null || actionResult.Status == StepActionStatus.Aborted)
                        {
                            step.ExecutionStatus = StepExecutionStatus.ActionFailed;
                        }
                        // Else, if the action was successful, mark the step as complete
                        else
                        {
                            step.ExecutionStatus = this.GetStepCompletionStatus(conversationFlow, step);
                        }
                    }
                    // If it doesn't, mark the step as completed right away.
                    else
                    {
                        step.ExecutionStatus = this.GetStepCompletionStatus(conversationFlow, step);
                    }
                }
                // Else if the conditions aren't met, return to the user for required input.
                else
                {
                    result.ViolatedCondition = violation;
                    step.ExecutionStatus = StepExecutionStatus.InProgress;
                }
            }
            catch (FlowException e)
            {
                step.ExecutionStatus = StepExecutionStatus.Aborted;
                result.ExecutionException = e;
                this.LogFlowError(this.GetType().Name, conversationFlow.ConversationId ?? string.Empty,
                                        e, conversationFlow, conversationFlow?.StepIdToExecute, conversationFlow?.UserId, step?.Input, conversationFlow?.InitialData);
            }
            catch (Exception e)
            {
                this.LogFlowError(this.GetType().Name, conversationFlow.ConversationId ?? string.Empty,
                                        e, conversationFlow, conversationFlow?.StepIdToExecute, conversationFlow?.UserId, step?.Input, conversationFlow?.InitialData);
                throw e;
            }

            result.ExecutedStep = step;
            return result;
        }

        public List<Step> CreateStepsFromDefinitions(List<StepDefinition> stepDefinitions, ConversationFlow conversationFlow)
        {
            var steps = this.GetSteps(stepDefinitions);

            foreach (var step in steps)
            {
                // Set the initial data for all such steps
                if (step.DataMaps.Any(d => d.Source.SourceType == DataSourceType.InitialData))
                {
                    this.MapDataInStep(step, conversationFlow);
                }
            }

            return steps;
        }

        public bool ShouldSkipStep(ConversationFlow conversationFlow, Step step)
        {
            var stepSkipConfig = step.SkipConfiguration;
            return this.ResolveStepCondition(conversationFlow, step, stepSkipConfig.Conditions, stepSkipConfig.EvaluationType);
        }

        public StepExecutionStatus GetStepCompletionStatus(ConversationFlow conversationFlow, Step step)
        {
            // TODO: When validations are added at step level, update this method and add additional conditions to prevent step completion.
            var completionConfiguration = step.CompletionConfiguration;

            if (completionConfiguration == null || !completionConfiguration.Conditions.Any())
            {
                return StepExecutionStatus.Completed;
            }

            var isStepComplete = this.ResolveStepCondition(conversationFlow, step, completionConfiguration.Conditions, completionConfiguration.EvaluationType);

            if (isStepComplete)
            {
                return completionConfiguration.StatusOnComplete;
            }

            return completionConfiguration.StatusOnIncomplete;
        }

        public Step GetNextStepToExecute(ConversationFlow conversationFlow, Step step)
        {
            var nextStepConfig = step.NextStepConfiguration;

            foreach (var configItem in step.NextStepConfiguration)
            {
                if (configItem.BypassCondition || this.StepConditionResolver.Resolve(conversationFlow, step, configItem.Condition))
                {
                    // If the step is completed,
                    if (configItem.ResetStep)
                    {
                        // Reset the step.
                        this.ResetCompletedSteps(step, conversationFlow);
                    }

                    var nextStep = conversationFlow.Steps.SingleOrDefault(s => string.Equals(s.DefinitionId, configItem.NextStepDefinitionId));

                    if (nextStep == null)
                    {
                        throw new StepNotFoundException($"The next step with definition ID {configItem.NextStepDefinitionId} was not found in the flow of the converstation {conversationFlow.ConversationId}");
                    }

                    return nextStep;
                }
            }
            if (step.Type == StepType.InterruptConfirmationStep)
            {
                var nextStep = conversationFlow.Steps.SingleOrDefault(s => string.Equals(s.Id, conversationFlow.StepIdToExecute));
                return nextStep;
            }

            throw new StepNotFoundException("Couldn't find next step to execute");
        }

        private StepCompletionConfiguration? GetCompletionViolations()
        {
            // TODO: We are not using this and are doing simple checking for violations.
            //       Implement this when complex condition checks are required.
            return null;
        }

        public void MapInputToStep(Step step, object? input)
        {
            if (input == null)
            {
                return;
            }

            switch (step.Result.Type)
            {
                case StepResultType.Termination:
                case StepResultType.Interruption:
                    step.Input = (string)input;
                    break;
                case StepResultType.None:
                    break;
                case StepResultType.Text:
                case StepResultType.Email:
                    step.Input = (string)input;
                    // TODO: Somehow make sure the value given is in accordance with value expected
                    // TODO: Add field Constraints: Max length, pattern
                    break;

                case StepResultType.Number:
                    step.Input = this.FieldsResolverService.GetValue<int>(input);
                    break;

                case StepResultType.Boolean:
                    step.Input = this.FieldsResolverService.GetValue<bool>(input);
                    break;

                case StepResultType.ButtonSelect:
                    var firstButton = ((ButtonMenuResult)step.Result).Buttons.FirstOrDefault();
                    if (firstButton == null)
                    {
                        throw new ResultNotFoundException("There are no buttons associated with this step.");
                    }

                    step.Input = firstButton.ValueType switch
                    {
                        FieldValueType.Integer => this.FieldsResolverService.GetValue<int>(input),
                        FieldValueType.Fraction => this.FieldsResolverService.GetValue<double>(input),
                        FieldValueType.Boolean => this.FieldsResolverService.GetValue<bool>(input),
                        FieldValueType.String => (string)input,
                        _ => throw new ValueTypeNotFoundException("The given button's value type is not found"),
                    };

                    break;

                case StepResultType.DateTime:
                    step.Input = this.FieldsResolverService.GetValue<DateTime>(input);
                    break;

                case StepResultType.FileUpload:
                    // TODO: Handle multi file upload.
                    step.Input = input?.GetType() != typeof(string) ? (List<FileAttachment>?)input : input;
                    break;

                case StepResultType.MultiFileUpload:
                    throw new NotImplementedException("Multi file upload is not yet supported");

                case StepResultType.LocationSelect:
                    step.Input = (string)input;
                    break;

                default:
                    break;
            }
        }

        public void ResetCompletedSteps(Step step, ConversationFlow conversationFlow)
        {
            step.ExecutionStatus = StepExecutionStatus.NotStarted;
            step.Action?.Reset();
            step.Result.Value = null;
            step.Input = null;

            foreach (var map in step.DataMaps)
            {
                if (map.Target.TargetType == DataTargetType.ConversationData)
                {
                    this.FieldsResolverService.SetValueInField(conversationFlow.Data, map.Target.Key, null);
                    map.IsComplete = false;
                }
            }

            var nextStepIds = step.NextStepConfiguration?.Select(c => c.NextStepDefinitionId)?.ToList() ?? new List<string>();

            List<Step>? nextCompletedSteps;

            do
            {
                nextCompletedSteps = nextStepIds != null
                    ? conversationFlow.Steps.Where(s => nextStepIds.Contains(s.DefinitionId) && s.ExecutionStatus == StepExecutionStatus.Completed)?.ToList()
                    : null;

                if (nextCompletedSteps == null)
                {
                    break;
                }

                foreach (var completedStep in nextCompletedSteps)
                {
                    completedStep.ExecutionStatus = StepExecutionStatus.NotStarted;

                    completedStep.Action?.Reset();
                    completedStep.Result.Value = null;
                    completedStep.Input = null;

                    foreach (var map in completedStep.DataMaps)
                    {
                        if (map.Target.TargetType == DataTargetType.ConversationData)
                        {
                            this.FieldsResolverService.SetValueInField(conversationFlow.Data, map.Target.Key, null);
                            map.IsComplete = false;
                        }
                    }

                    if (nextStepIds != null)
                    {
                        nextStepIds.Remove(completedStep.DefinitionId);
                        nextStepIds.AddRange(completedStep.NextStepConfiguration?.Select(c => c.NextStepDefinitionId)?.ToList() ?? new List<string>());
                    }
                    else
                    {
                        nextCompletedSteps = null;
                    }
                }
            } while (nextCompletedSteps != null && nextCompletedSteps.Any());
        }

        private ActionExecutionResult ExecuteAction(ConversationFlow conversationFlow, Step step, IStepAction action)
        {
            // Get the executor
            var executor = this.StepActionFactory.GetStepActionExecutor(action.Type);

            if (action.ShouldExecuteInBackground)
            {
                var task = executor.ExecuteAction(conversationFlow, step);
                task.ContinueWith(t =>
                {
                    this.UpdateStepActionExecutionResult(conversationFlow, step, t.Result);
                }, TaskContinuationOptions.OnlyOnRanToCompletion);

                task.ContinueWith(t =>
                {
                    // TODO: Log the exception
                }, TaskContinuationOptions.OnlyOnFaulted);

                return new ActionExecutionResult
                {
                    Status = StepActionStatus.Executing
                };
            }
            else
            {
                // Execute the action and get the result
                var actionResult = executor.ExecuteAction(conversationFlow, step).GetAwaiter().GetResult();

                // Return the action result
                return actionResult;
            }
        }

        private void MapActionResultToStep(ConversationFlow conversationFlow, Step step, ActionExecutionResult? actionResult)
        {
            // Map the result to ActionResult on the step
            step.Action.Result = actionResult.Data;
            step.Action.Status = actionResult.Status;

            if (actionResult.Status == StepActionStatus.CompletedSuccessfully)
            {
                // Map the result to the step fields if any source is Action Result after the action has been completed
                if (step.DataMaps.Any(d => d.Source.SourceType == DataSourceType.StepActionResult))
                {
                    this.MapDataInStep(step, conversationFlow);
                }
            }
        }

        private void MapDataInStep(Step step, ConversationFlow conversationFlow)
        {
            var dataMaps = step.DataMaps;
            if (dataMaps == null || !dataMaps.Any())
            {
                return;
            }

            foreach (var dataMap in dataMaps)
            {
                if (dataMap == null)
                {
                    // TODO VALIDATION: This must be taken care of by the validator.
                    throw new InvalidDataMapException("The data map definition cannot be null");
                }

                switch (dataMap.Type)
                {
                    case DataMapType.ValueToValue:
                        if (dataMap.Source.DataType != DataSourceDataType.Value)
                        {
                            throw new InvalidDataMapException("Cannot map a collection to a value");
                        }

                        object? sourceValue = this.FieldsResolverService.GetValueFromSource(dataMap.Source, conversationFlow, step);

                        if (dataMap.IsComplete)
                        {
                            continue;
                        }

                        try
                        {
                            if (!dataMap.MapOnlyOnNotNull || (sourceValue != null && !string.IsNullOrEmpty(sourceValue?.ToString())))
                            {
                                this.FieldsResolverService.SetValueInTarget(dataMap.Target, sourceValue, conversationFlow, step);
                                if (step.Result.Type != StepResultType.Interruption)
                                {
                                    dataMap.IsComplete = true;
                                }
                            }
                        }
                        catch (Exception e)
                        {
                            this.LogFlowError(this.GetType().Name, conversationFlow.ConversationId ?? string.Empty,
                                        e, conversationFlow, conversationFlow?.StepIdToExecute, conversationFlow?.UserId, step?.Input, conversationFlow?.InitialData);
                            throw e;
                        }

                        break;

                    case DataMapType.CollectionToValue:
                    case DataMapType.CollectionValuesToButtonControls:

                        // Iterate over the values and create buttons with text in the current user's locale.
                        var values = this.FieldsResolverService.GetSourceValues(dataMap.Source, conversationFlow, step);

                        if (values != null)
                        {
                            if (dataMap.Type == DataMapType.CollectionToValue)
                            {
                                this.FieldsResolverService.SetValueInTarget(dataMap.Target, values, conversationFlow, step);
                            }
                            else
                            {
                                // This can only be done for some step down the heirarchy.
                                // So, if the next step definition ID is null, it cannot be done.
                                if (string.IsNullOrEmpty(dataMap.Target.StepDefinitionId))
                                {
                                    throw new InvalidDataMapException("Cannot map a collection to button controls without specifying a target step");
                                }

                                var nextStep = conversationFlow.Steps.SingleOrDefault(s => string.Equals(s.DefinitionId, dataMap.Target.StepDefinitionId));
                                if (nextStep.Result == null || nextStep.Result.Type != StepResultType.ButtonSelect)
                                {
                                    throw new InvalidDataMapException("Cannot map a collection to button controls on a step whose response is not buttons");
                                }


                                if (values.Any())
                                {
                                    var buttons = new List<Button>();

                                    foreach (var value in values)
                                    {
                                        if (!string.IsNullOrEmpty(value?.ToString()))
                                        {
                                            buttons.Add(new Button
                                            {
                                                Value = value ?? string.Empty,
                                                Title = new LocaleText
                                                {
                                                    { _defaultLocale, (string) (value ?? string.Empty) },
                                                },
                                            });
                                        }
                                    }

                                    ((ButtonMenuResult)nextStep.Result).Buttons = buttons;
                                }
                            }
                        }

                        break;

                    case DataMapType.ExpressionToValue:
                        throw new NotImplementedException();

                    case DataMapType.CollectionToCollection:
                        throw new NotImplementedException();

                    case DataMapType.ValueFromCollectionCount:
                        throw new NotImplementedException();

                    case DataMapType.CollectionPopulationFromValueAsCount:
                        throw new NotImplementedException();

                    case DataMapType.FillValueInCollection:
                        throw new NotImplementedException();

                    default:
                        throw new InvalidDataMapException("The given data map type could not be found.");
                }
            }
        }

        private List<Step> GetSteps(List<StepDefinition> stepDefinitions)
        {
            var steps = new List<Step>();

            foreach (var stepDefinition in stepDefinitions)
            {
                var stepData = this.FieldsResolverService.GetFieldsFromDefinitions(stepDefinition.DataSchema);
                // TODO: Do this mapping using AutoMapper
                var step = new Step
                {
                    DefinitionId = stepDefinition.Id,
                    DataMaps = stepDefinition.DataMaps,
                    SkipConfiguration = stepDefinition.SkipConfiguration,
                    NextStepConfiguration = stepDefinition.NextStepConfiguration,
                    ExecutionStatus = StepExecutionStatus.NotStarted,
                    Type = stepDefinition.Type,
                    Result = stepDefinition.Result,
                    Action = stepDefinition.Action,
                    Data = stepData,
                    CompletionConfiguration = stepDefinition.CompletionConfiguration,
                };

                steps.Add(step);
            }

            return steps;
        }

        private bool ResolveStepCondition(ConversationFlow conversationFlow, Step step, List<StepFieldCondition> conditions, ConditionEvaluationType evaluationType)
        {
            var results = new List<bool>();

            foreach (var condition in conditions)
            {
                var result = this.StepConditionResolver.Resolve(conversationFlow, step, condition);

                switch (evaluationType)
                {
                    case ConditionEvaluationType.AllMustSatisfy:
                        // If any one is false, return false.
                        if (!result)
                        {
                            return false;
                        }

                        results.Add(result);

                        break;

                    case ConditionEvaluationType.AnyOneCanSatisfy:
                        // If any one is true, return true.
                        if (result)
                        {
                            return true;
                        }

                        // Resolves to false only when all the values are false,
                        // in which case the final result is false and we should
                        // execute the step and not skip it.

                        break;

                    default:
                        throw new ConditionEvaluationTypeNotFoundException("The given condition evaluation type was not found");
                }
            }

            // The execution reaches this line only when the EvaluationType is
            // AllMustSatisfy and none of the results is false. In any other 
            // case, the results list is empty and hence will resolve to false.
            return results.Any();
        }

        private void UpdateStepActionExecutionResult(ConversationFlow conversationFlow, Step step, ActionExecutionResult actionExecutionResult)
        {
            // Get the conversation
            var savedFlow = this.ConversationFlowDataProvider.GetCachedConversationFlow(conversationFlow.ConversationId);

            if (savedFlow != null)
            {
                // Get the required step
                var actionStepIndex = savedFlow.Steps.FindIndex(s => string.Equals(s.Id, step.Id, StringComparison.OrdinalIgnoreCase));

                // Get the action of that step
                if (actionStepIndex != -1 && savedFlow.Steps[actionStepIndex].Action != null)
                {
                    // Set the value of the result and status
                    savedFlow.Steps[actionStepIndex].Action.Status = actionExecutionResult.Status;
                    savedFlow.Steps[actionStepIndex].Action.Result = actionExecutionResult.Data ?? actionExecutionResult.Error;

                    // Update the conversation
                    this.ConversationFlowDataProvider.CacheConversationFlow(savedFlow.ConversationId, savedFlow.UserId, savedFlow);
                }
            }
        }
    }
}
