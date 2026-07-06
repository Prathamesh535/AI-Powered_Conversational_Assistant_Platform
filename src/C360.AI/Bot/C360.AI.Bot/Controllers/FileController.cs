using C360.AI.Bot.Models;
using COE.AI.Common.Contracts.Core;
using COE.AI.Common.Models.Constants;
using COE.AI.Infra.Contracts.Core;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Net;
using System.Threading.Tasks;

namespace C360.AI.Bot.Controllers
{
    [Route("api/file")]
    [ApiController]
    public class FileController : ControllerBase
    {
        public IAttachmentService AttachmentService { get; set; }

        public IUsersService UsersService { get; }

        public FileController(IAttachmentService attachmentService, IUsersService usersService)
        {
            this.AttachmentService = attachmentService;
            this.UsersService = usersService;
        }

        [HttpDelete("delete")]
        public async Task<string> DeleteFileContentAsync(FileDeleteRequest req)
        {
            //Get the container name from the Conversation Id

            var userData = this.UsersService.GetUser(req.ConversationId) ?? null;
            var containerName = userData == null || string.IsNullOrEmpty(userData.CustomerId) ? UserConstants.DefaultCustomerId : userData.CustomerId;
            
            //Delete the attachment with file name and container name
            await this.AttachmentService.DeleteAttachment(req.FileName, containerName);

            //Return success message
            return ("File " + req.FileName + " has been deleted successfully");
        }

        [HttpPost("download")]
        public FileContentResult GetFileContent(FileDownloadRequest req)
        {
            byte[] data;
            FileContentResult result;
            using (var client = new WebClient())
            {
                try
                {
                    data = client.DownloadData(req.FileUrl);

                    this.Response.ContentType = req.ContentType;
                    this.Response.Headers.Add("Access-Control-Expose-Headers", "Content-Disposition");

                    result = new FileContentResult(data, req.ContentType)
                    {
                        FileDownloadName = req.FileName
                    };
                }
                catch (Exception e)
                {
                    throw e;
                }
            }

            return result;
        }
    }
}
