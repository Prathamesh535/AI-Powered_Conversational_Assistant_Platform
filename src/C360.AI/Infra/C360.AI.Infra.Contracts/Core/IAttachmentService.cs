using Microsoft.Bot.Schema;
using System.Threading.Tasks;

namespace COE.AI.Infra.Contracts.Core
{
    public interface IAttachmentService
    {
        /// <summary>
        /// Checks if the attachment type is supported by the blob's storage container
        /// </summary>
        /// <param name="attachmentType"></param>
        /// <returns>
        /// True or False based on the execution result
        /// </returns>
        bool IsAttachmentTypeValid(string attachmentType);

        /// <summary>
        /// Uploads user attachments to blob storage container
        /// </summary>
        /// <param name="attachment"></param>
        /// <param name="containerName"></param>
        /// <returns>
        /// A Response<T> describing the state of the updated blob block
        /// </returns>
        Task UploadAttachment(Attachment attachment, string containerName);

        /// <summary>
        /// If present, deletes file from blob container
        /// </summary>
        /// <param name="blobName"></param>
        /// <param name="containerName"></param>
        /// <returns>
        /// A Response returns true if blob exists and was deleted, returns false otherwise
        /// </returns>
        Task DeleteAttachment(string blobName,string containerName);
    }
}
