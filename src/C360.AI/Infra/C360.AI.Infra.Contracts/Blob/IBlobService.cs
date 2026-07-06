using Azure;
using Azure.Storage.Blobs.Models;
using COE.AI.Infra.Models.Azure;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace COE.AI.Infra.Contracts.Blob
{
    public interface IBlobService
    {
        Task CreateContainerAsync(string containerName);

        Task<BlobData> GetBlobAsync(string name, string containerName);

        Task<IEnumerable<string>> ListBlobAsync(string containerName);

        Task<Response<BlobContentInfo>> UploadFileBlobAsync(string filePath, string fileName, string fileContentType, string containerName);

        Task<Response<BlobContentInfo>> UploadStreamContent(string content, string fileName, string contentType, string containerName);

        Task<Response<bool>> DeleteBlobAsync(string blobName, string containerName);

        Task<Response> DeleteContainerAsync(string containerName);

        void SetConnectionString(string connectionString);

        Uri GetSasUrl(string containerName, string blobName, string accoutName, string accountKey, int daysTillExpiration = 7);
    }
}
