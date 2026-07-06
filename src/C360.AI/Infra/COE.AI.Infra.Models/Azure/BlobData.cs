using System;

namespace COE.AI.Infra.Models.Azure
{
    public class BlobData
    {
        public BinaryData Content { get; set; }

        public string ContentType { get; set; }

        public BlobData(BinaryData content, string contentType)
        {
            this.Content = content;
            this.ContentType = contentType;
        }
    }
}
