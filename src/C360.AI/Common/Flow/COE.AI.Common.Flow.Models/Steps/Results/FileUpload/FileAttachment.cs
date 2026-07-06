using Newtonsoft.Json;

namespace COE.AI.Flow.Models.Steps.Results.FileUpload
{
    public class FileAttachment
    {
        public string ContentType { get; set; }

        public string ContentUrl { get; set; }

        public object Content { get; set; }

        public string Name { get; set; }

        public string ThumbnailUrl { get; set; }

        public object Properties { get; set; }

    }
}
