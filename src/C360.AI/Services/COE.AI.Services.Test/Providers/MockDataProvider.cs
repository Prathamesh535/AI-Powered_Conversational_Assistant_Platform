using Microsoft.Bot.Schema;
using System;
using System.Collections.Generic;

namespace COE.AI.Services.Test.Providers
{
    public class MockDataProvider
    {
        public static Tuple<Attachment, Dictionary<string, object>> GetMockAttachmentData()
        {
            var attachment = new Attachment
            {
                ContentUrl = "https://www.example.com",
                Name = "Example Website",
            };

            var data = new Dictionary<string, object>
            {
                { "url", attachment.ContentUrl },
                { "name", attachment.Name },
            };

            return new Tuple<Attachment, Dictionary<string, object>>(attachment, data);
        }

        public static Dictionary<string, object> GetMockStepResultData()
        {
            var test = @"
                {
                    InterruptionText: 'Your chat has been interrupted',
                    ResumptionButton: 'Resume chat'
                }";

            var data = new Dictionary<string, object>
            {
                { "message", "This is a test card" },
                { "cardType", "InterruptionCard" },
                { "cardObject", test },
            };

            return data;
        }

        public static Dictionary<string, object> GetMockRedirectUserStepData()
        {
            var data = new Dictionary<string, object>()
            {
                { "message", "Click here to navigate" },
                { "route", "https://www.example.com" },
            };

            return data;
        }
    }
}
