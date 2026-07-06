using System;
using System.Collections.Generic;
using System.Text;

namespace COE.AI.Flow.MessageResolution
{
    public interface IMessageResolver
    {
        // Get the Luis Enitites and Intents -> Using the Luis Extractor Service

        // Exececute the next step -> Returns ConversationResult object.

        // Send Message/Button options along with the step type to dialog class
    }


    // Maybe we need to create another service named Step Mapper and move the mapping related steps to that service
}

// Update conversation data with received luis data

// Look for step target property id from conversation flow using index step id and update the value with user input

