using System.Text.RegularExpressions;

namespace COE.AI.Infra.Core.Validators
{
    public class EmailValidator : Validator
    {
        public EmailValidator() : base(new Regex(@"^([\w\.\-]+)@([\w\-]+)((\.(\w){2,3})+)$"))
        {
        }
    }
}
