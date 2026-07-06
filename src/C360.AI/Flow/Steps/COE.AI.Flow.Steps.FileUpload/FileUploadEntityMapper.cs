using COE.AI.Common.Exceptions.Data;
using COE.AI.Flow.Models;
using COE.AI.Flow.Models.Steps;
using COE.AI.Flow.Models.Steps.Actions.FileUpload;
using COE.AI.Flow.Contracts.Fields;
using COE.AI.Flow.Steps.FileUpload.Contracts;
using System.IO;
using System.Linq;

namespace COE.AI.Flow.Steps.FileUpload
{
    public class FileUploadEntityMapper : IFileUploadEntityMapper
    {
        private IFieldsResolver FieldsResolverService { get; set; }

        public FileUploadEntityMapper(IFieldsResolver fieldsResolverService)
        {
            this.FieldsResolverService = fieldsResolverService;
        }

        public void MapFileUploadEntities(FileUploadConfiguration fileUploadActionConfiguration, ConversationFlow conversationFlow, Step step)
        {
            var action = (FileUploadAction)step.Action;
            var configuration = action.Configuration;

            foreach (var map in configuration.EntityMaps)
            {
                if (map.Type != FileUploadEntityMapType.FileName && map.Type != FileUploadEntityMapType.FileUrl && map.Type != FileUploadEntityMapType.ContentType)
                {
                    var sourceValue = this.FieldsResolverService.GetValueFromSource(map.Source, conversationFlow, step) ?? map.DefaultValue;
                    switch (map.Type)
                    {
                        case FileUploadEntityMapType.ConnectionString:
                            configuration.FileUploadTarget.ConnectionString = (string?)sourceValue;
                            break;

                        case FileUploadEntityMapType.Folder:
                            configuration.FileUploadTarget.FolderName = (string?)sourceValue;
                            break;

                        case FileUploadEntityMapType.Prefix:
                            configuration.FileUploadTarget.Prefix = (string?)sourceValue;
                            break;

                        case FileUploadEntityMapType.Suffix:
                            configuration.FileUploadTarget.Suffix = (string?)sourceValue;
                            break;

                        case FileUploadEntityMapType.AccessTime:
                            configuration.FileUploadTarget.AccessTimeInDays = (int)sourceValue;
                            break;

                        default:
                            break;
                    }
                }
                else
                {
                    var sourceObject = this.FieldsResolverService.GetSourceObject(map.Source, conversationFlow, step) ?? map.DefaultValue;

                    if(sourceObject == null)
                    {
                        throw new DataNotFoundException("The source data is null and it cannot be used to map from");
                    }

                    var count = this.FieldsResolverService.GetCollectionCount(sourceObject);

                    if (count > 0)
                    {
                        if (!action.Configuration.FilesToUpload.Any())
                        {
                            for (int i = 0; i < count; i++)
                            {
                                action.Configuration.FilesToUpload.Add(new FileToUpload());
                            }
                        }

                        for (int i = 0; i < count; i++)
                        {
                            var objectValue = this.FieldsResolverService.GetValueFromArray(sourceObject, i) ?? map.DefaultValue;
                            if (objectValue == null)
                            {
                                throw new DataNotFoundException($"The object at the given index {i} is null and cannot be used to map to the given target");
                            }

                            this.SetFileData(objectValue, action.Configuration.FilesToUpload[i], map);
                        }
                    }
                    else
                    {
                        if (!action.Configuration.FilesToUpload.Any())
                        {
                            action.Configuration.FilesToUpload.Add(new FileToUpload());
                        }

                        this.SetFileData(sourceObject, action.Configuration.FilesToUpload[0], map);
                    }
                }
            }

            foreach (var fileToUpload in action.Configuration.FilesToUpload)
            {
                var fileName = Path.GetFileNameWithoutExtension(fileToUpload.Filename);
                var extension = Path.GetExtension(fileToUpload.Filename);

                if (!string.IsNullOrEmpty(configuration.FileUploadTarget?.Prefix))
                {
                    fileName = configuration.FileUploadTarget.Prefix + "-" + fileName;
                }

                if (!string.IsNullOrEmpty(configuration.FileUploadTarget?.Suffix))
                {
                    fileName = fileName + "-" + configuration.FileUploadTarget.Suffix;
                }

                fileToUpload.Filename = fileName + extension;
            }
        }

        private void SetFileData(object sourceObject, FileToUpload file, FileUploadEntityMap map)
        {
            var sourceValue = this.FieldsResolverService.GetValueFromObject(sourceObject, map.Source.Key) ?? map.DefaultValue;

            if (sourceValue == null)
            {
                throw new DataNotFoundException("The given value to map is null and hence cannot be mapped to the given file");
            }

            switch (map.Type)
            {
                case FileUploadEntityMapType.FileName:
                    file.Filename = (string?)sourceValue;
                    break;

                case FileUploadEntityMapType.ContentType:
                    file.ContentType = (string?)sourceValue;
                    break;

                case FileUploadEntityMapType.FileUrl:
                    file.Url = (string?)sourceValue;
                    break;

                case FileUploadEntityMapType.FileContent:
                    // TODO: Convert sourceValue to byte array.
                    file.Content = (byte[]?)sourceValue;
                    break;

                default:
                    break;
            }
        }
    }
}
