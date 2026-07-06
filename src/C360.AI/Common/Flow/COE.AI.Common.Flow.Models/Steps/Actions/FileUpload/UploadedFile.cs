using System;

namespace COE.AI.Flow.Models.Steps.Actions.FileUpload
{
    public class UploadedFile
    {
        public string? FileId { get; set; }

        public string? FileName { get; set; }

        public string? FileUrl { get; set; }

        public DateTime UploadedOn { get; set; }
    }
}
