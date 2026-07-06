using COE.AI.Flow.Models.Data;

namespace COE.AI.Flow.Models.Steps.Actions.FileUpload
{
    public class FileUploadEntityMap
    {
        public FileUploadEntityMap()
        {
            this.Source = new DataSource();
        }

        public DataSource Source { get; set; }

        public FileUploadEntityMapType Type { get; set; }

        /// <summary>
        /// The value to be assigned to the target if the source value is null.
        /// </summary>
        public object? DefaultValue { get; set; }
    }
}
