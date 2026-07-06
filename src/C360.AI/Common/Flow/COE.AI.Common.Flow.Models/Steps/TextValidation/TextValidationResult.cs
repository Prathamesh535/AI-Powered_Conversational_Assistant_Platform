using COE.AI.Flow.Models.Steps.Results;
using System;
using System.Collections.Generic;
using System.Text;

namespace COE.AI.Flow.Models.Steps.TextValidation
{
    public class TextValidationResult : IStepResult
    {
        public StepResultType Type { get => StepResultType.TextValidation; }

        public Reply? Reply { get; set; }

        public object? Value { get; set; } = null;

        public bool IsUserInputRequired { get; set; } = true;

        public string? TextValidationType { get; set; }
    }
}
