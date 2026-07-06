using System;
using System.Collections.Generic;
using System.Text;

namespace COE.AI.Common.Models.Claims
{
    public class ClaimSummaryResponse
    {
        public List<ClaimSummary> Payload { get; set; }

        public bool Success { get; set; }

        public string ResponseType { get; set; }
    }
}
