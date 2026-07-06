using COE.AI.Flow.Models;
using COE.AI.Flow.Models.Steps;
using System.Collections.Generic;

namespace COE.AI.Flow.Contracts.Steps
{
    public interface IStepExecutor
    {
        /// <summary>
        /// Executes the on going step in conversation flow with the user context data and sets it's execution status
        /// </summary>
        /// <param name="step"></param>
        /// <param name="conversationFlow"></param>
        /// <param name="userInput"></param>
        /// <returns>
        /// StepExecutionResult which determines the status of step after it's execution
        /// </returns>
        StepExecutionResult Execute(Step step, ConversationFlow conversationFlow, object? userInput);
        // Fetch index step id
        // Search the step definition on conversation flow using index step id

        /// <summary>
        /// Creates conversation flow steps from the conversation flow definition configuration
        /// </summary>
        /// <param name="stepDefinitions"></param>
        /// <param name="conversationFlow"></param>
        /// <returns>
        /// List of steps
        /// </returns>
        List<Step> CreateStepsFromDefinitions(List<StepDefinition> stepDefinitions, ConversationFlow conversationFlow);

        /// <summary>
        /// Determines if the step should be skipped based on the skip configuration of the step in action
        /// </summary>
        /// <param name="conversationFlow"></param>
        /// <param name="step"></param>
        /// <returns>
        /// true is the step should be skipped, otherwise false
        /// </returns>
        bool ShouldSkipStep(ConversationFlow conversationFlow, Step step);

        /// <summary>
        /// Retrieves the next step to execute from conversation flow based on the next step configuration of the provided step
        /// </summary>
        /// <param name="conversationFlow"></param>
        /// <param name="step"></param>
        /// <returns>
        /// Next Step to be executed
        /// </returns>
        Step GetNextStepToExecute(ConversationFlow conversationFlow, Step step);

        /// <summary>
        /// un-executes and resets the execution status of the provided step and the next steps associated to it
        /// </summary>
        /// <param name="step"></param>
        /// <param name="conversationFlow"></param>
        void ResetCompletedSteps(Step step, ConversationFlow conversationFlow);


        /// <summary>
        /// Maps user input to the step input data
        /// </summary>
        /// <param name="step"></param>
        /// <param name="input"></param>
        void MapInputToStep(Step step, object? input);
    }
}
