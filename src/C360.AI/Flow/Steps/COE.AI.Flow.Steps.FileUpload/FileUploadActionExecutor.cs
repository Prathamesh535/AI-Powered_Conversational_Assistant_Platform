using COE.AI.Flow.Models;
using COE.AI.Flow.Models.Steps;
using COE.AI.Flow.Models.Steps.Actions;
using COE.AI.Flow.Models.Steps.Actions.FileUpload;
using COE.AI.Flow.Contracts.Steps;
using COE.AI.Flow.Steps.FileUpload.Contracts;
using COE.AI.Flow.Steps.FileUpload.Contracts.Uploaders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace COE.AI.Flow.Steps.FileUpload
{
    public class FileUploadActionExecutor : IStepActionExecutor, IFileUploadActionExecutor
    {
        private IFileUploadEntityMapper FileUploadEntityMapper { get; set; }

        private ILocalFileManager FileManager { get; set; }

        private IBlobStorageUploader BlobStorageUploader { get; set; }

        private IMFilesUploader MFilesUploader { get; set; }

        public FileUploadActionExecutor(IFileUploadEntityMapper fileUploadEntityMapper, ILocalFileManager fileDownloader, IBlobStorageUploader blobStorageUploader, IMFilesUploader mFilesUploader)
        {
            this.FileUploadEntityMapper = fileUploadEntityMapper;
            this.FileManager = fileDownloader;
            this.BlobStorageUploader = blobStorageUploader;
            this.MFilesUploader = mFilesUploader;
        }

        public async Task<ActionExecutionResult> ExecuteAction(ConversationFlow conversationFlow, Step step)
        {
            var actionExecutionResult = new ActionExecutionResult();

            var action = (FileUploadAction)step.Action;

            // Map the entities from the data sources
            if (action.Configuration?.EntityMaps != null && action.Configuration.EntityMaps.Any())
            {
                this.FileUploadEntityMapper.MapFileUploadEntities(action.Configuration, conversationFlow, step);
            }

            var uploadedFiles = new List<UploadedFile>();

            // Use the appropriate uploader to upload using the enum value.
            // TODO: Use custom exceptions instead of InvalidOperationException
            try
            {
                foreach (var fileToUpload in action?.Configuration?.FilesToUpload)
                {
                    UploadedFile? uploadedFile = null;
                    switch (action.Configuration.FileUploadTarget.Type)
                    {
                        case FileUploadTargetType.AzureBlobStorage:
                            uploadedFile = await this.UploadFileToTarget(fileToUpload, action, this.BlobStorageUploader);
                            break;

                        case FileUploadTargetType.AmazonS3:
                            break;

                        case FileUploadTargetType.CustomAPI:
                            break;

                        case FileUploadTargetType.MFiles:
                            uploadedFile = await this.UploadFileToTarget(fileToUpload, action, this.MFilesUploader);
                            break;

                        case FileUploadTargetType.Unknown:
                        default:
                            break;
                    }

                    if (uploadedFile != null)
                    {
                        uploadedFiles.Add(uploadedFile);
                    }
                }

                actionExecutionResult.Data = uploadedFiles;
                actionExecutionResult.Status = StepActionStatus.CompletedSuccessfully;
            }
            catch (Exception e)
            {
                actionExecutionResult.Error = e;
                actionExecutionResult.Status = StepActionStatus.CompletedUnsuccessfully;
            }

            return actionExecutionResult;
        }

        private async Task<UploadedFile> UploadFileToTarget(FileToUpload fileToUpload, FileUploadAction action, IUploader uploader)
        {
            if (string.IsNullOrEmpty(fileToUpload.Filename))
            {
                throw new InvalidOperationException("Cannot upload file with an empty name");
            }

            if (!string.IsNullOrEmpty(fileToUpload.Url))
            {
                fileToUpload.Path = await this.FileManager.DownloadAndGetFileLocalPath(fileToUpload.Url, fileToUpload.Filename);
            }

            if (string.IsNullOrEmpty(fileToUpload.ContentType))
            {
                throw new InvalidOperationException("The file cannot be uploaded since content type is empty");
            }

            if (!string.IsNullOrEmpty(action?.Configuration?.FileUploadTarget?.ConnectionString))
            {
                uploader.SetConnectionString(action.Configuration.FileUploadTarget.ConnectionString);
            }

            if (string.IsNullOrEmpty(fileToUpload.Path))
            {
                if (fileToUpload.Content == null)
                {
                    throw new InvalidOperationException("The file cannot be uploaded since the content is empty");
                }

                return await uploader.Upload(fileToUpload.Filename, fileToUpload.ContentType, action.Configuration.FileUploadTarget, fileToUpload.Content);
            }
            else
            {
                var uploadedFile = await uploader.Upload(fileToUpload.Filename, fileToUpload.ContentType, action.Configuration.FileUploadTarget, fileToUpload.Path);
                this.FileManager.DeleteFile(fileToUpload.Path);
                return uploadedFile;
            }
        }
    }
}
