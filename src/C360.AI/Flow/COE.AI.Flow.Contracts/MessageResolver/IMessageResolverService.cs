using COE.AI.Flow.Models;
using Microsoft.Bot.Builder.Dialogs;
using System.Threading;
using System.Threading.Tasks;

namespace COE.AI.Flow.Contracts.MessageResolver
{
    public interface IMessageResolverService
    {
        // Get the Language Understanding Enitites and Intents -> Using the Language Understanding Extractor Service

        // Exececute the next step -> Returns ConversationResult object. 

        // Send Message/Button options along with the step type to dialog class

        string[] ControlSignals { get; }

        /// <summary>
        /// Executes the user context, updates the flow sequence with data values and returns the response object of next step
        /// </summary>
        /// <param name="stepContext"></param>
        /// <param name="cancellationToken"></param>
        /// <param name="initalData"></param>
        /// <param name="userIdentifier"></param>
        /// <returns>
        /// A bot response that is customised for a specific communication channel to transfer the messages between the user and bot dialog
        /// </returns>
        public Task<FlowExecutionResult?> ResolveMessage(WaterfallStepContext stepContext, CancellationToken cancellationToken, object initalData, string? userIdentifier);
    }


    // Maybe we need to create another service named Step Mapper and move the mapping related steps to that service
}

// Update conversation data with received Language Understanding data

// Look for step target property id from conversation flow using index step id and update the value with user input

