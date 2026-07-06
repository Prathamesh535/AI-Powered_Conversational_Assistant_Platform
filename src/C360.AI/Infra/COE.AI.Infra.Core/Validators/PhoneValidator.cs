using System.Text.RegularExpressions;

namespace COE.AI.Infra.Core.Validators
{
    public class PhoneValidator : Validator
    {
        public PhoneValidator() : base(new Regex(@"^(\+\d{1,2}\s)?\(?[1-9]{3}\)?[\s.-]?\d{3}[\s.-]?\d{4}$"))
        {
        }
    }
}
