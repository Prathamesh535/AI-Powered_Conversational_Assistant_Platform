using System.Text.RegularExpressions;

namespace COE.AI.Infra.Core.Validators
{
    public abstract class Validator
    {
        public Regex Regex { get; set; }

        protected Validator(Regex regex)
        {
            this.Regex = regex;
        }

        public virtual bool IsValid(string userInput)
        {
            return this.Regex.IsMatch(userInput);
        }
    }
}
