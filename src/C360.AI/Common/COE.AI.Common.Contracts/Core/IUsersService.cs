using COE.AI.Common.Models;

namespace COE.AI.Common.Contracts.Core
{
    public interface IUsersService
    {
        C360UserData GetUser(string conversationId);

        void SaveUserData(string conversationId, C360UserData userData);
    }
}
