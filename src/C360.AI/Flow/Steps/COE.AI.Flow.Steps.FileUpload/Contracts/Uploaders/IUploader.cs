using COE.AI.Flow.Models.Steps.Actions.FileUpload;
using System.Threading.Tasks;

namespace COE.AI.Flow.Steps.FileUpload.Contracts.Uploaders
{
    public interface IUploader
    {
        Task<UploadedFile> Upload(string fileName, string mimeType, FileUploadTarget fileUploadTarget, byte[] fileBuffer);

        Task<UploadedFile> Upload(string fileName, string mimeType, FileUploadTarget fileUploadTarget, string localPath);

        void SetConnectionString(string connectionString);
    }
}
