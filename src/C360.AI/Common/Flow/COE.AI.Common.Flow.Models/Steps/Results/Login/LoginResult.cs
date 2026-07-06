using System;
using System.Collections.Generic;
using System.Text;

namespace COE.AI.Flow.Models.Steps.Results.Login
{
    public class LoginResult : IStepResult
    {
        public StepResultType Type => StepResultType.Login;

        public object? Value { get; set; } = null;

        public bool IsUserInputRequired { get; set; } = true;
    }
}
