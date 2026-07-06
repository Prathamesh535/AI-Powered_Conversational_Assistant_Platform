namespace COE.AI.Flow.Models.Steps.Actions.FileUpload
{
    public enum FileSourceType
    {
        Url,
        FileContent,
    }

    public enum FileUploadEntityMapType
    {
        FileName,
        ContentType,
        ConnectionString,
        FileUrl,
        FileContent,
        Folder,
        Prefix,
        Suffix,
        AccessTime,
    }

    public enum FileUploadTargetType
    {
        Unknown,
        AzureBlobStorage,
        AmazonS3,
        CustomAPI,
        MFiles,
    }
}
