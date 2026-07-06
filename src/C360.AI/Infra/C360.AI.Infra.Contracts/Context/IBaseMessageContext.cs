using System.Collections.Generic;

namespace COE.AI.Infra.Contracts.Context
{
    public interface IBaseMessageContext
    {
        Dictionary<string, object> ContextProps { get; set; }
    }
}
