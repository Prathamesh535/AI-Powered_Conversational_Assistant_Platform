using System;
using System.Collections.Generic;
using System.Text;

namespace COE.AI.Common.Models
{
    public class UploadClaimFormRequest
    {
        public string ContainerName { get; set; }
        public byte[] File { get; set; }
        public string FileName { get; set; }

    }
    public class UploadClaimFormResponse
    {
        public string ResponseType { get; set; }
        public bool Success { get; set; }
        public Payload Payload { get; set; }
        public ResponseDesc responseDesc { get; set; }
    }
    public class Payload
    {
        public string FileName { get; set; }
        public string FileId { get; set; }
    }

    public class ResponseDesc
    {
        public int Code { get; set; }
        public string Message { get; set; }
    }
}
