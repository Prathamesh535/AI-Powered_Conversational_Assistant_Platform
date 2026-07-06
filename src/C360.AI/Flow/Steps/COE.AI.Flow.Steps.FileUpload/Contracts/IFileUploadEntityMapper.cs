using COE.AI.Flow.Models;
using COE.AI.Flow.Models.Steps;
using COE.AI.Flow.Models.Steps.Actions.FileUpload;

namespace COE.AI.Flow.Steps.FileUpload.Contracts
{
    public interface IFileUploadEntityMapper
    {
        void MapFileUploadEntities(FileUploadConfiguration fileUploadActionConfiguration, ConversationFlow conversationFlow, Step step);
    }
}
