using System;
using System.Collections.Generic;
using System.Text;
using System.Text.RegularExpressions;

namespace COE.AI.Infra.Core
{
    public static class MessageValidators
    {
        public static bool IsValidEmail(string email)
        {
            Regex regex = new Regex(@"^([\w\.\-]+)@([\w\-]+)((\.(\w){2,3})+)$");
            Match match = regex.Match(email);
            return match.Success;
        }

        public static bool IsValidDate(string date)
        {
            Regex mmDDYYYY = new Regex(@"^(0[1-9]|1[0-2])\/|-(0[1-9]|1\d|2\d|3[01])\/|-(19|20)\d{2}$");
            Regex yyyyMMDD = new Regex(@"^(19|20)\d\d[- /.](0[1-9]|1[012])[- /.](0[1-9]|[12][0-9]|3[01])$");
            Match match = yyyyMMDD.Match(date);
            if (match.Success)
            {
                return true;
            }
            else
            {
                match = mmDDYYYY.Match(date);
                return match.Success;
            }
        }

        public static bool IsValidPhoneNumber(string phoneNumber)
        {
            Regex phoneRegex = new Regex(@"^(\+\d{1,2}\s)?\(?[1-9]{3}\)?[\s.-]?\d{3}[\s.-]?\d{4}$");
            Match match = phoneRegex.Match(phoneNumber);
            return match.Success;
        }
    }
}
