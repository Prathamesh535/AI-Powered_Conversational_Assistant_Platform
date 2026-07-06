using COE.AI.Flow.Models.Steps.Actions.FileUpload;
using COE.AI.Flow.Steps.FileUpload.Contracts.Uploaders;
using COE.AI.Flow.Steps.FileUpload.Models;
using COE.AI.Infra.Contracts.Blob;
using System;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace COE.AI.Flow.Steps.FileUpload.Uploaders
{
    public class BlobStorageUploader : IBlobStorageUploader, IUploader
    {
        private IBlobService BlobService { get; set; }

        public BlobStorageUploader(IBlobService blobService)
        {
            this.BlobService = blobService;
        }

        public async Task<UploadedFile> Upload(string fileName, string mimeType, FileUploadTarget fileUploadTarget, byte[] fileBuffer)
        {
            var containerName = this._GetSanitizedContainerName(fileUploadTarget.FolderName);
            var contentString = System.Text.Encoding.UTF8.GetString(fileBuffer);
            await this.BlobService.UploadStreamContent(contentString, fileName, mimeType, containerName);
            var blobCredential = this._GetBlobStorageCredential(fileUploadTarget.ConnectionString);
            UploadedFile uploadedFile = new UploadedFile
            {
                FileName = fileName,
                UploadedOn = DateTime.UtcNow,
            };

            if (blobCredential != null)
            {
                var blobUri = this.BlobService.GetSasUrl(containerName, fileName, blobCredential.AccountName, blobCredential.AccountKey, fileUploadTarget.AccessTimeInDays);
                uploadedFile.FileUrl = blobUri.ToString();
            }

            return uploadedFile;
        }

        public async Task<UploadedFile> Upload(string fileName, string mimeType, FileUploadTarget fileUploadTarget, string localPath)
        {
            var containerName = this._GetSanitizedContainerName(fileUploadTarget.FolderName);
            await this.BlobService.UploadFileBlobAsync(localPath, fileName, mimeType, containerName);
            var blobCredential = this._GetBlobStorageCredential(fileUploadTarget.ConnectionString);
            UploadedFile uploadedFile = new UploadedFile
            {
                FileName = fileName,
                UploadedOn = DateTime.UtcNow,
            };

            if (blobCredential != null)
            {
                var blobUri = this.BlobService.GetSasUrl(containerName, fileName, blobCredential.AccountName, blobCredential.AccountKey, fileUploadTarget.AccessTimeInDays);
                uploadedFile.FileUrl = blobUri.ToString();
            }

            return uploadedFile;
        }

        public void SetConnectionString(string connectionsString)
        {
            this.BlobService.SetConnectionString(connectionsString);
        }

        private BlobStorageCredential? _GetBlobStorageCredential(string? connectionString)
        {
            if (string.IsNullOrEmpty(connectionString))
            {
                return null;
            }

            var connectionStringComponents = connectionString.Split(';');
            var credential = new BlobStorageCredential();
            foreach (var component in connectionStringComponents)
            {
                var keyValuePair = component.Split('=', 2);
                var componentKey = keyValuePair[0];
                var componentValue = keyValuePair[1];

                switch (componentKey)
                {
                    case "DefaultEndpointsProtocol":
                        credential.DefaultEndpointsProtocol = componentValue;
                        break;

                    case "AccountName":
                        credential.AccountName = componentValue;
                        break;

                    case "AccountKey":
                        credential.AccountKey = componentValue;
                        break;

                    case "EndpointSuffix":
                        credential.EndpointSuffix = componentValue;
                        break;

                    default:
                        break;
                }
            }

            return credential;
        }

        private string _GetSanitizedContainerName(string? containerName)
        {
            var sanitizedName = Regex.Replace(containerName ?? string.Empty, @"[^a-zA-Z0-9-]", "-");
            sanitizedName = Regex.Replace(sanitizedName, "-+", "-");
            return sanitizedName;
        }
    }
}
