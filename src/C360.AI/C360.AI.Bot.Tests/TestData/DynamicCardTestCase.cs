namespace C360.AI.Bot.Tests.TestData
{
    public class DynamicCardTestCase
    {
        public class AdaptiveCardObject
        {
            public readonly string faqTest = "{\r\n  \"type\": \"AdaptiveCard\",\r\n  \"body\": [\r\n    {\r\n      \"type\": \"TextBlock\",\r\n      \"text\": \"What do want to know about?\",\r\n      \"wrap\": true\r\n    }\r\n  ],\r\n  \"actions\": \"Insurance\",\r\n  \"$schema\": \"http://adaptivecards.io/schemas/adaptive-card.json\",\r\n  \"version\": \"1.1\"\r\n}";
            public readonly string uploadSuccessTest = "{\r\n  \"type\": \"AdaptiveCard\",\r\n  \"body\": [\r\n    {\r\n      \"type\": \"TextBlock\",\r\n      \"size\": \"Medium\",\r\n      \"weight\": \"Bolder\",\r\n      \"text\": \"Upload successfull!!\"\r\n    },\r\n    {\r\n      \"type\": \"TextBlock\",\r\n      \"weight\": \"Bolder\",\r\n      \"text\": \"Click on file to download\",\r\n      \"wrap\": true\r\n    },\r\n    {\r\n      \"type\": \"ColumnSet\",\r\n      \"columns\": [\r\n        {\r\n          \"type\": \"Column\",\r\n          \"items\": [\r\n            {\r\n              \"type\": \"Image\",\r\n              \"style\": \"Person\",\r\n              \"url\": \"https://icon-library.com/images/37-512_6591.png\",\r\n              \"size\": \"Small\",\r\n              \"selectAction\": {\r\n                \"type\": \"Action.OpenUrl\",\r\n                \"url\": \"http://testfile\"\r\n              }\r\n            }\r\n          ],\r\n          \"width\": \"auto\"\r\n        },\r\n        {\r\n          \"type\": \"Column\",\r\n          \"items\": [\r\n            {\r\n              \"type\": \"TextBlock\",\r\n              \"weight\": \"Lighter\",\r\n              \"text\": \"Image Test\",\r\n              \"wrap\": true,\r\n              \"selectAction\": {\r\n                \"type\": \"Action.OpenUrl\",\r\n                \"url\": \"http://testfile\"\r\n              }\r\n            }\r\n          ],\r\n          \"width\": \"stretch\"\r\n        }\r\n      ]\r\n    }\r\n  ],\r\n  \"$schema\": \"http://adaptivecards.io/schemas/adaptive-card.json\",\r\n  \"version\": \"1.1\",\r\n  \"cardType\": \"fileUploadSuccess\",\r\n  \"selectAction\": {\r\n    \"type\": \"Action.OpenUrl\",\r\n    \"url\": \"http://testfile\"\r\n  }\r\n}";
        }

        public class ValidationFaqObject
        {
            public string answer = "What do want to know about?";
            public string actions = "Insurance";
        }

        public class ValidationUploadSuccessObject
        {
            public string fileUrl = "http://testfile";
            public string title = "Image Test";
        }
    }
}
