using COE.AI.Flow.Models.Steps.Actions.FileUpload;
using COE.AI.Flow.Steps.FileUpload.Contracts.Uploaders;
using System;
using System.Threading.Tasks;

namespace COE.AI.Flow.Steps.FileUpload.Uploaders
{
    public class MFilesUploader : IMFilesUploader, IUploader
    {
        public Task<UploadedFile> Upload(string fileName, string mimeType, FileUploadTarget fileUploadTarget, byte[] fileBuffer)
        {
            throw new NotImplementedException();
        }

        public Task<UploadedFile> Upload(string fileName, string mimeType, FileUploadTarget fileUploadTarget, string localPath)
        {
            throw new NotImplementedException();
        }

        public void SetConnectionString(string connectionString)
        {
            throw new NotImplementedException();
        }
    }
}
