using COE.AI.Infra.Core;
using Xunit;

namespace COE.AI.Infra.Tests
{
    public class ValidationObject
    {
        public string message { get; set; }

        public bool isValid { get; set; }
    }

    public class MessageValidatorTests
    {
        [Fact]
        public void EmailValidatorTest()
        {
            var testMails = new ValidationObject[]  {
                    new ValidationObject(){message = "john.c@technovert.com", isValid = true },
                    new ValidationObject(){message = "johnc@technovert.com", isValid = true },
                    new ValidationObject(){message = "john123@technovert.com", isValid = true },
                    new ValidationObject(){message = "johnkoff@guardian.com", isValid = true },
                    new ValidationObject(){message = "john@guardian.net", isValid = true },
                    new ValidationObject(){message = "john@abc.edu", isValid = true },
                    new ValidationObject(){message = "johntechnovert.com", isValid = false },
                    new ValidationObject(){message = "john@abcedu", isValid = false },
                };
            for(var i = 0; i < testMails.Length; i++)
            {
                if (testMails[i].isValid)
                {
                    Assert.True(MessageValidators.IsValidEmail(testMails[i].message));
                }
                else
                {
                    Assert.False(MessageValidators.IsValidEmail(testMails[i].message));
                }
            }
        }

        [Fact]
        public void DateValidator()
        {
            var testDates = new ValidationObject[]{
                new ValidationObject(){ message = "10-11-2021", isValid = true},
                new ValidationObject(){ message = "10-1-2021", isValid = true},
                new ValidationObject(){ message = "10-01-2021", isValid = true},
                new ValidationObject(){ message = "1-1-2021", isValid = true},
                new ValidationObject(){ message = "01-1-2021", isValid = true},
                new ValidationObject(){ message = "01-01-2021", isValid = true},
                new ValidationObject(){ message = "10/11/2021", isValid = true},
                new ValidationObject(){ message = "10-21-2021", isValid = true},
                new ValidationObject(){ message = "2021-11-21", isValid = true},
                new ValidationObject(){ message = "2021/11/21", isValid = true},
                new ValidationObject(){ message = "2021.11.21", isValid = true},
                new ValidationObject(){ message = "2021-13-32", isValid = false},
                new ValidationObject(){ message = "13/21/2021", isValid = false},
                new ValidationObject(){ message = "13.21.2021", isValid = false},
                new ValidationObject(){ message = "mm/0d/2021", isValid = false},
                new ValidationObject(){ message = "13/21/21", isValid = false},
                new ValidationObject(){ message = "00/21/21", isValid = false}
            };
            for (var i = 0; i < testDates.Length; i++)
            {
                if (testDates[i].isValid)
                {
                    Assert.True(MessageValidators.IsValidDate(testDates[i].message));
                }
                else
                {
                    Assert.False(MessageValidators.IsValidDate(testDates[i].message));
                }
            }
        }

        [Fact]
        public void PhoneNumberValidator()
        {
            var testPhoneNumbers = new ValidationObject[] {
                new ValidationObject(){message = "123-456-7890", isValid = true},
                new ValidationObject(){message = "1234567890", isValid = true},
                new ValidationObject(){message = "123 456 7890", isValid = true},
                new ValidationObject(){message = "(123)-456-7890", isValid = true},
                new ValidationObject(){message = "+91 (123) 456-7890", isValid = true},
                new ValidationObject(){message = "+1 (123)-456-7890", isValid = true},
                new ValidationObject(){message = "13-456-7890", isValid = false},
                new ValidationObject(){message = "134567890", isValid = false},
                new ValidationObject(){message = "1223-456-7890", isValid = false},
                new ValidationObject(){message = "12234567890", isValid = false},
                new ValidationObject(){message = "0234567890", isValid = false},
                new ValidationObject(){message = "01234567890", isValid = false},
            };
            for (var i = 0; i < testPhoneNumbers.Length; i++)
            {
                if (testPhoneNumbers[i].isValid)
                {
                    Assert.True(MessageValidators.IsValidPhoneNumber(testPhoneNumbers[i].message));
                }
                else
                {
                    Assert.False(MessageValidators.IsValidPhoneNumber(testPhoneNumbers[i].message));
                }
            }
        }
    }
}
