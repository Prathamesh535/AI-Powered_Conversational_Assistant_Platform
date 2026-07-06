using COE.AI.Common.Models.Claims;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace C360.AI.Bot.Core.API
{
    public interface IC360AccountServicesService
    {
        Task<ClaimSummary> GetClaimsSummary(string conversationId, string claimNumber);
    }
}
