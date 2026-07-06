using COE.AI.Common.Models.Constants;
using COE.AI.Infra.Contracts.Core;
using COE.AI.Infra.Core.Persistence.Blob;
using Microsoft.Bot.Schema;
using System;
using System.IO;
using System.Linq;
using System.Net;
using System.Threading.Tasks;

namespace COE.AI.Services.Core.Attachments
{
    public class AttachmentService : IAttachmentService
    {
        readonly SupportedAttachmentTypes attachmentTypes = new SupportedAttachmentTypes();

        public BlobService BlobService { get; private set; }

        public AttachmentService(BlobService blobService)
        {
            this.BlobService = blobService;
        }

        public bool IsAttachmentTypeValid(string attachmentType)
        {
            return attachmentTypes.supportedAttachmentTypes.Contains(attachmentType);
        }

        public async Task DeleteAttachment(string blobName, string containerName)
        {
            await this.BlobService.DeleteBlobAsync(blobName, containerName);
        }

        public async Task UploadAttachment(Attachment attachment, string containerName)
        {
            var remoteFileUrl = attachment.ContentUrl;

            var localFileName = Path.Combine(Path.GetTempPath(), attachment.Name);

            if (attachment.Content != null)
            {
                File.WriteAllBytes(localFileName, attachment.Content as byte[]);
            }
            else
            {
                using (var webClient = new WebClient())
                {
                    webClient.DownloadFile(remoteFileUrl, localFileName);
                }
            }

            var contentType = attachment.ContentType;
            await this.BlobService.UploadFileBlobAsync(localFileName, attachment.Name, contentType, containerName);
        }
    }
}
