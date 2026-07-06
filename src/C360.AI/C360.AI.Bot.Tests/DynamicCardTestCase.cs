using AdaptiveCards.Templating;
using COE.AI.Common.Extensions;
using Microsoft.Bot.Schema;
using Newtonsoft.Json;
using NUnit.Framework;
using System.IO;
using Xunit;
using static C360.AI.Bot.Tests.TestData.DynamicCardTestCase;

namespace C360.AI.Bot.Tests
{
   
    public class DynamicCardTestCase
    {
        private readonly string _faqCard = Path.Combine(".", "Cards", "resultCard.json");
        private readonly string _fileSuccessCard = Path.Combine(".", "Cards", "uploadSuccessCard.json");

        [Fact]
        public void faqAdaptiveCardTest()
        {
            var testAttributes = new ValidationFaqObject();
            var testData = new AdaptiveCardObject();
            var adaptiveCardJson = (File.ReadAllText(_faqCard));
            AdaptiveCardTemplate template = new AdaptiveCardTemplate(adaptiveCardJson);
            string cardJSON = template.Expand(testAttributes.ToObject());
            var expected = new Attachment()
            {
                ContentType = "application/vnd.microsoft.card.adaptive",
                Content = JsonConvert.DeserializeObject(cardJSON),
            };

            NUnit.Framework.Assert.AreEqual(testData.faqTest, expected.Content.ToString());

        }

        [Fact]
        public void uploadCardSuccessTest()
        {
            var testAttributes = new ValidationUploadSuccessObject();
            var testData = new AdaptiveCardObject();


            var adaptiveCardJson = (File.ReadAllText(_fileSuccessCard));
            AdaptiveCardTemplate template = new AdaptiveCardTemplate(adaptiveCardJson);
            string cardJSON = template.Expand(testAttributes.ToObject());
            var expected = new Attachment()
            {
                ContentType = "application/vnd.microsoft.card.adaptive",
                Content = JsonConvert.DeserializeObject(cardJSON),
            };

            NUnit.Framework.Assert.AreEqual(testData.uploadSuccessTest, expected.Content.ToString());
        }
    }
}
