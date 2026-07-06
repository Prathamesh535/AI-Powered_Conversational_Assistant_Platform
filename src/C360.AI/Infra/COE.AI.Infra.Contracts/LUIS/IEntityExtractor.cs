using COE.AI.Infra.Models;
using Microsoft.Bot.Builder;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace COE.AI.Infra.Contracts.LUIS
{
    public interface IEntityExtractor
    {
        Task<AssistiveResult> GetLuisResult(ITurnContext turnContext, CancellationToken cancellationToken);
    }
}
