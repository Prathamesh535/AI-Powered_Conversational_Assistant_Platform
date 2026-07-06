using C360.AI.Bot.Tests.Common;
using Microsoft.Bot.Builder.Testing.XUnit;
using System;
using System.Collections.Generic;
using System.Text;

namespace C360.AI.Bot.Tests.TestData
{
    public class MainDialogTestDataGenerator
    {
        public static IEnumerable<object[]> MainDialogFlows()
        {
            yield return BuildTestCaseObject("Menu Dialog with invoking QuestionAnswering Service",
            new TestObject[]
            {
                new TestObject() {
                    Question = "Hi", 
                    Answer = "Hi there, welcome to myGGonline.\n\nI'm a virtual assistant, here to help you with a wide range of topics.\n\nIf you need to contact someone on my team, **let me know at any time**.\n\nWhat can I help you with?",
                    Options = new string[]{"Insurance", "Investments", "Claims"} 
                },
                new TestObject() {
                    Question = "How are you?",
                    Answer = "Great, thanks."
                },
                new TestObject()
                {
                    Question = "Motor Insurance",
                    Answer = "What can I help you with?",
                    Options = new string[]{"Motor Excess/Deductible","No Claim Discount","Defensive Driving","Comprehensive Cover & Sum Insured",
                              "Windscreen & Other Benefits","Other Motor Information"}
                },
                new TestObject()
                {
                    Question = "What are the terms of LEAP?",
                    Answer = "The\nLEAP Terms are as follows:\nMinimum\ninitial subscription to open an account is $500\nBonus units\nwill be given at the rate of 5% of initial subscriptions of $1,000 up to an\ninitial subscription of $5,000*\nSubsequent to\nthe initial subscription, the Plan requires minimum monthly subscriptions of\n$100\nPeriodic lump\nsum payments are permitted at anytime\nEasy ways to\ninvest via ACH form and salary deduction\nThe Plan can\nbe opened from birth for a child (providing the birth certificate is\navailable)\nAs an\nadditional benefit investors will receive discounts at select merchants once\nthe account is maintained for over three months\n*Special\nconditions apply"
                }
            });
        }

        private static object[] BuildTestCaseObject(string testCaseName, TestObject[] utterancesAndReplies)
        {
            var testData = new MainDialogTestCase()
            {
                Name = testCaseName,
                UtterancesAndReplies = utterancesAndReplies
            };
            return new object[] { new TestDataObject(testData) };
        }
    }
}
