namespace COE.AI.Flow.Models.Steps.Actions.FileUpload
{
    public class FileUploadTarget
    {
        public string? ConnectionString { get; set; }

        public string? FolderName { get; set; }

        public string? Prefix { get; set; }

        public string? Suffix { get; set; }

        public FileUploadTargetType Type { get; set; }

        public int AccessTimeInDays { get; set; } = 7;
    }
}
