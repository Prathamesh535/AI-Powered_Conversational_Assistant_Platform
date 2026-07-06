using System;
using System.Collections.Generic;
using System.Text;

namespace C360.AI.Bot.Tests.Common
{
    class TestObject
    {
        public string Question { get; set; }

        public string Answer { get; set; }

        #nullable enable
        public string[]? Options { get; set; }
    }
}
