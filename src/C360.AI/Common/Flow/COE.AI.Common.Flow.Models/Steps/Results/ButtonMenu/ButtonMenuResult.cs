using System.Collections.Generic;

namespace COE.AI.Flow.Models.Steps.Results.ButtonMenu
{
    public class ButtonMenuResult : IStepResult
    {
        public StepResultType Type { get => StepResultType.ButtonSelect; }

        public Reply? Reply { get; set; }

        public List<Button>? Buttons { get; set; }

        public object? Value { get; set; } = null;

        public bool IsUserInputRequired { get; set; } = true;

        public object? GetButtonValue(string locale, string? buttonText)
        {
            if (string.IsNullOrEmpty(buttonText))
            {
                return null;
            }

            return this.Buttons?.Find(b => string.Equals(b?.Title[locale]?.ToLowerInvariant(), buttonText?.ToLowerInvariant()))?.Value;
        }
    }
}
