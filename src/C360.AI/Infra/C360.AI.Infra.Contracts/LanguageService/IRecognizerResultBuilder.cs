using Microsoft.Bot.Builder;
using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;

namespace COE.AI.Infra.Contracts.LanguageUnderstanding
{
    public interface IRecognizerResultBuilder
    {
        public RecognizerResult BuildRecognizerResult(JsonDocument languageResult, string utterance);
    }
}
