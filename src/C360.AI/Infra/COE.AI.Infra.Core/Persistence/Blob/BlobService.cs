using Azure;
using Azure.Storage;
using Azure.Storage.Blobs;
using Azure.Storage.Blobs.Models;
using Azure.Storage.Sas;
using COE.AI.Infra.Contracts.Blob;
using COE.AI.Infra.Models.Azure;
using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Threading.Tasks;

namespace COE.AI.Infra.Core.Persistence.Blob
{
    public class BlobService : IBlobService
    {
        private BlobServiceClient _blobServiceClient;

        public BlobService(BlobServiceClient blobServiceClient)
        {
            this._blobServiceClient = blobServiceClient;
        }

        public async Task CreateContainerAsync(string containerName)
        {
            try
            {
                await _blobServiceClient.CreateBlobContainerAsync(containerName);
            }
            catch (RequestFailedException e)
            {
                if (!string.Equals(e.ErrorCode, "ContainerAlreadyExists"))
                {
                    System.Runtime.ExceptionServices.ExceptionDispatchInfo.Capture(e.InnerException).Throw();
                }
            }
        }

        public async Task<BlobData> GetBlobAsync(string name, string containerName)
        {
            var containerClient = _blobServiceClient.GetBlobContainerClient(containerName);
            var blobClient = containerClient.GetBlobClient(name);
            var blobDownloadInfo = await blobClient.DownloadContentAsync();
            return new BlobData(blobDownloadInfo.Value.Content, blobDownloadInfo.Value.Details.ContentType);
        }

        public async Task<IEnumerable<string>> ListBlobAsync(string containerName)
        {
            var containerClient = _blobServiceClient.GetBlobContainerClient(containerName);
            var items = new List<string>();
            await foreach (var blobItem in containerClient.GetBlobsAsync())
            {
                items.Add(blobItem.Name);
            }

            return items;
        }

        public async Task<Response<BlobContentInfo>> UploadFileBlobAsync(string filePath, string fileName, string fileContentType, string containerName)
        {
            await this.CreateContainerAsync(containerName);
            var containerClient = _blobServiceClient.GetBlobContainerClient(containerName);
            var blobClient = containerClient.GetBlobClient(fileName);
            return await blobClient.UploadAsync(filePath, new BlobHttpHeaders { ContentType = fileContentType });
        }

        public async Task<Response<BlobContentInfo>> UploadStreamContent(string content, string fileName, string contentType, string containerName)
        {
            var containerClient = _blobServiceClient.GetBlobContainerClient(containerName);
            var blobClient = containerClient.GetBlobClient(fileName);
            var bytes = Encoding.UTF8.GetBytes(content);
            await using var memoryStream = new MemoryStream(bytes);
            return await blobClient.UploadAsync(memoryStream, new BlobHttpHeaders { ContentType = contentType });
        }

        public async Task<Response<bool>> DeleteBlobAsync(string blobName, string containerName)
        {
            var containerClient = _blobServiceClient.GetBlobContainerClient(containerName);
            var blobClient = containerClient.GetBlobClient(blobName);
            return await blobClient.DeleteIfExistsAsync();
        }

        public async Task<Response> DeleteContainerAsync(string containerName)
        {
            // Create the container and return a container client object
            BlobContainerClient containerClient = _blobServiceClient.GetBlobContainerClient(containerName);
            return await containerClient.DeleteAsync();
        }

        public void SetConnectionString(string connectionString)
        {
            this._blobServiceClient = new BlobServiceClient(connectionString);
        }

        public Uri GetSasUrl(string containerName, string blobName, string accoutName, string accountKey, int daysTillExpiration = 7)
        {
            var blobContainerClient = this._blobServiceClient.GetBlobContainerClient(containerName);
            BlobClient blobClient = blobContainerClient.GetBlobClient(blobName);

            try
            {
                var storageSharedKeyCredential = new StorageSharedKeyCredential(accoutName, accountKey);

                var blobSasBuilder = new BlobSasBuilder
                {
                    StartsOn = DateTime.UtcNow,
                    ExpiresOn = DateTime.UtcNow.AddDays(daysTillExpiration),
                    BlobContainerName = containerName,
                    BlobName = blobName,
                };

                blobSasBuilder.SetPermissions(BlobSasPermissions.Read | BlobSasPermissions.List);

                BlobUriBuilder blobUriBuilder = new BlobUriBuilder(blobClient.Uri)
                {
                    Sas = blobSasBuilder.ToSasQueryParameters(storageSharedKeyCredential)
                };

                var uri = blobUriBuilder.ToUri();
                return uri;
            }
            catch (Exception e)
            {
                throw e;
            }
        }
    }
}
