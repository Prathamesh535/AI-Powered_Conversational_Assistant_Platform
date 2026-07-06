using System;
using System.Collections.Generic;
using System.Text;

namespace COE.AI.Common.Models
{
    public class ClaimRequest
    {
        public List<UploadedFile> UploadedFiles { get; set; }
        public List<DownloadFile> DownloadFiles { get; set; }
        public string Operation { get; set; }
        public string Lob { get; set; }
        public string Territory { get; set; }
        public string Currency { get; set; }
        public string Usertype { get; set; }
        public List<File> Files { get; set; }
    }
    public class UploadedFile
    {
        public string FileName { get; set; }
        public string FileId { get; set; }
        public DateTime Timestamp { get; set; }
        public int Exp { get; set; }
        public int Index { get; set; }
    }

    public class DownloadFile
    {
        public string Value { get; set; }
        public string Url { get; set; }
        public string Title { get; set; }
        public string Action { get; set; }
        public string Lob { get; set; }
        public bool Checked { get; set; }
    }

    public class File
    {
        public string FileName { get; set; }
        public string FileId { get; set; }
        public DateTime Timestamp { get; set; }
        public int Exp { get; set; }
        public int Index { get; set; }
    }

    public class ReponseMessage
    {
        public string Status { get; set; }
        public string Message { get; set; }
    }

    public class ClaimResponseDesc
    {
        public int Code { get; set; }
        public ReponseMessage Message { get; set; }
    }

    public class ClaimResponse
    {
        public string ResponseType { get; set; }
        public bool Success { get; set; }
        public object Payload { get; set; }
        public ClaimResponseDesc ResponseDesc { get; set; }
    }
}
