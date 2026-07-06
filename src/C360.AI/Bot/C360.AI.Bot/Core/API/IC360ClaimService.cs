using COE.AI.Common.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace C360.AI.Bot.Core.API
{
    public interface IC360ClaimService
    {
        public List<Object> GetClaims();
        public Task<UploadClaimFormResponse> UploadClaimForm(UploadClaimFormRequest request);
        public Task<ClaimResponse> SubmitClaim(ClaimRequest request);
    }
}
