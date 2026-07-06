using System.Collections.Generic;

namespace COE.AI.Flow.Models.Steps.Actions.FileUpload
{
    public class FileUploadConfiguration
    {
        public FileUploadConfiguration()
        {
            this.FileUploadTarget = new FileUploadTarget();
            this.EntityMaps = new List<FileUploadEntityMap>();
            this.FilesToUpload = new List<FileToUpload>();
        }

        public FileSourceType SourceType { get; set; }

        public FileUploadTarget FileUploadTarget { get; set; }

        public List<FileUploadEntityMap> EntityMaps { get; set; }

        public List<FileToUpload> FilesToUpload { get; set; }
    }
}
