using Azure.AI.Language.QuestionAnswering;
using System.Collections.Generic;

namespace COE.AI.Infra.Models.Core
{
    public class AssistiveResult
    {
        public bool CanAnswer { get; set; } = false;

        public string Answer { get; set; }

        public AssistiveType Type { get; set; }

        public IReadOnlyList<KnowledgeBaseAnswerPrompt> FaqResult { get; set; }

        public double? Confidence { get; set; }

        public Dictionary<string, string> Entities { get; set; }

        public SentimentalAnaylysis SentimentalAnaylysis { get; set; }

        public AssistiveResult()
        {
            Entities = new Dictionary<string, string>();
        }
    }
}
