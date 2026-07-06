using System;

namespace COE.AI.Infra.Core.Validators
{
    public class DateValidator : Validator
    {
        public DateValidator() : base(null)
        {
        }

        public override bool IsValid(string userInput)
        {
            return DateTime.TryParse(userInput, out _);
        }
    }
}
