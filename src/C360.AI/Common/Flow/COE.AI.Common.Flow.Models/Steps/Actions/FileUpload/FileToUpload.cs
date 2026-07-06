namespace COE.AI.Flow.Models.Steps.Actions.FileUpload
{
    public class FileToUpload
    {
        public string? Filename { get; set; }

        public string? ContentType { get; set; }

        public string? Path { get; set; }

        public string? Url { get; set; }

        public byte[]? Content { get; set; }
    }
}
