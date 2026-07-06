namespace COE.AI.Flow.Steps.FileUpload.Models
{
    public class BlobStorageCredential
    {
        public string? AccountName { get; set; }

        public string? AccountKey { get; set; }

        public string? EndpointSuffix { get; set; }

        public string? DefaultEndpointsProtocol { get; set; }
    }
}
