using COE.AI.Flow.Models;
using COE.AI.Flow.Models.Data;
using COE.AI.Flow.Models.Fields;
using COE.AI.Flow.Models.Steps;
using COE.AI.Flow.Models.Steps.Actions.FileUpload;
using COE.AI.Flow.Models.Steps.Actions.TemplateGeneration;
using COE.AI.Flow.Models.Steps.Results.FileUpload;
using COE.AI.Flow.Models.Steps.Results.None;
using COE.AI.Flow.Steps.FileUpload.Contracts;
using COE.AI.Flow.Tests;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace COE.AI.Flow.Steps.Tests
{
    [TestClass]
    public class FileUploadActionTests : FlowTestBase
    {
        public IFileUploadActionExecutor FileUploadActionExecutor { get; set; }

        public FileUploadActionTests()
        {
            this.InitConversation();
            this.FileUploadActionExecutor = this.GetService<IFileUploadActionExecutor>();
        }

        public void InitConversation()
        {
            this.ConversationFlow = new ConversationFlow
            {
                Id = "TestConversationFlow",
                ConversationId = "Conversation-1",
                Data = new List<Field>
                {
                    new Field
                    {
                        Id = "",
                        Key = "CustomerId",
                        ValueType = FieldValueType.String,
                        Value = "899c2ababf591b8317997432",
                        Type = FieldType.Simple,
                    }
                },
                Steps = new List<Step>
                {
                    new Step
                    {
                        Id = "Step-4",
                        DefinitionId = "StepDefinition-4",
                        Input = new List<FileAttachment>
                        {
                            new FileAttachment
                            {
                                Content = null,
                                ContentType = "image/jpeg",
                                ContentUrl = "https://i.imgur.com/Ta1Zycu.jpg",
                                Name = "Hasani License.jpg",
                                Properties = null,
                                ThumbnailUrl = null,
                            }
                        }
                    },
                    new Step
                    {
                        Id = "Step-5",
                        DefinitionId = "StepDefinition-Urls-Init",
                        Action = new TemplateGenerationAction
                        {
                            Result = new
                            {
                                BlobStorageConnectionString = this.Configuration["BlobConnectionString"],
                                BlobAccessTime = 25,
                            },
                        },
                    },
                    new Step
                    {
                        Id = "Step-1",
                        DefinitionId = "StepDefinition-1",
                        Result = new NoneResult(),
                        Action = new FileUploadAction
                        {
                            Configuration = new FileUploadConfiguration
                            {
                                EntityMaps = new List<FileUploadEntityMap>
                                {
                                    new FileUploadEntityMap
                                    {
                                        Source = new DataSource
                                        {
                                            SourceType = DataSourceType.PreviousStepActionResult,
                                            PreviousStepDefinitionId = "StepDefinition-Urls-Init",
                                            Key = "BlobStorageConnectionString",
                                        },
                                        Type = FileUploadEntityMapType.ConnectionString,
                                    },
                                    new FileUploadEntityMap
                                    {
                                        Source = new DataSource
                                        {
                                            SourceType = DataSourceType.PreviousStepInput,
                                            PreviousStepDefinitionId = "StepDefinition-4",
                                            DataType = DataSourceDataType.Collection,
                                            Key = "Name"
                                        },
                                        Type = FileUploadEntityMapType.FileName,
                                    },
                                    new FileUploadEntityMap
                                    {
                                        Source = new DataSource
                                        {
                                            SourceType = DataSourceType.PreviousStepInput,
                                            PreviousStepDefinitionId = "StepDefinition-4",
                                            DataType = DataSourceDataType.Value,
                                            Key = "ContentUrl"
                                        },
                                        Type = FileUploadEntityMapType.FileUrl,
                                    },
                                    new FileUploadEntityMap
                                    {
                                        Source = new DataSource
                                        {
                                            SourceType = DataSourceType.PreviousStepInput,
                                            PreviousStepDefinitionId = "StepDefinition-4",
                                            DataType = DataSourceDataType.Value,
                                            Key = "ContentType"
                                        },
                                        Type = FileUploadEntityMapType.ContentType,
                                    },
                                    new FileUploadEntityMap
                                    {
                                        Source = new DataSource
                                        {
                                            SourceType = DataSourceType.ConversationData,
                                            DataType = DataSourceDataType.Value,
                                            Key = "CustomerId",
                                        },
                                        Type = FileUploadEntityMapType.Folder,
                                        DefaultValue = "Guest",
                                    },
                                    new FileUploadEntityMap
                                    {
                                        Source = new DataSource
                                        {
                                            SourceType = DataSourceType.GuidHex,
                                        },
                                        Type = FileUploadEntityMapType.Suffix,
                                    },
                                    new FileUploadEntityMap
                                    {
                                        Source = new DataSource
                                        {
                                            SourceType = DataSourceType.PreviousStepActionResult,
                                            PreviousStepDefinitionId = "StepDefinition-Urls-Init",
                                            Key = "BlobAccessTime",
                                        },
                                        Type = FileUploadEntityMapType.AccessTime,
                                    }
                                },
                                SourceType = FileSourceType.Url,
                                FileUploadTarget = new FileUploadTarget
                                {
                                    Type = FileUploadTargetType.AzureBlobStorage,
                                }
                            },
                        },
                    },
                },
            };
        }

        [TestMethod]
        public async Task TestFileUpload()
        {
            var stepToExecute = this.ConversationFlow.Steps.FirstOrDefault(s => string.Equals(s.DefinitionId, "StepDefinition-1"));
            var result = await this.FileUploadActionExecutor.ExecuteAction(this.ConversationFlow, stepToExecute);
            Assert.IsNotNull(result);
            var resultData = (List<UploadedFile>)result.Data;
            Assert.IsTrue(resultData.Any());

            foreach (var file in resultData)
            {
                Assert.IsNotNull(file.FileUrl);

                var fileManager = this.GetService<ILocalFileManager>();
                try
                {
                    var fileName = Guid.NewGuid().ToString("N") + file.FileName;
                    var localPath = await fileManager.DownloadAndGetFileLocalPath(file.FileUrl, fileName);
                    Assert.IsNotNull(localPath);
                    Assert.IsTrue(File.Exists(localPath));
                    fileManager.DeleteFile(localPath);
                }
                catch (Exception e)
                {
                    throw e;
                }
            }
        }
    }
}
