using COE.AI.Flow.Contracts.Conversation;
using COE.AI.Flow.Contracts.Fields;
using COE.AI.Flow.Core.Fields;
using COE.AI.Flow.Data.Static.ConversationFlow;
using COE.AI.Flow.Models;
using COE.AI.Flow.Models.Data;
using COE.AI.Flow.Models.Fields;
using COE.AI.Flow.Models.Steps;
using COE.AI.Flow.Models.Steps.Actions.TemplateGeneration;
using COE.AI.Flow.Models.Steps.Results.None;
using COE.AI.Flow.Steps.TemplateGeneration.Contracts;
using COE.AI.Flow.Steps.TemplateGeneration.Extensions;
using COE.AI.Flow.Tests;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace COE.AI.Flow.Steps.Tests
{
    [TestClass]
    public class TemplateGenerationActionTests : FlowTestBase
    {
        ConversationFlow ConverstionFlow { get; set; } = new ConversationFlow
        {
            Id = "ConversationFlow-1",
            Steps = new List<Step>
            {
                new Step
                {
                    Id = "Step-1",
                    DefinitionId = "StepDefinition-1",
                    ExecutionStatus = StepExecutionStatus.NotStarted,
                    Data = new List<Field>
                    {
                        new Field
                        {
                            Id = "FieldDefinition-3",
                            Key = "UserInput",
                            Title = new LocaleText
                            {
                                { "en-TT", "Claim Type" },
                            },
                            Type = FieldType.Simple,
                            ValueType = FieldValueType.String,
                            Value = null,
                        },
                    },
                    Type = StepType.SequentialStep,
                    Result = new NoneResult(),
                    Action = new TemplateGenerationAction
                    {
                        Configuration = new TemplateGenerationActionConfiguration
                        {
                            ShouldGenerateObject = true,
                            Template = @"
                            {
                              'country': '{{InsuredCountry}}',
                              'insured': {
                                'vehicleRegistrationNumber': '{{VehicleRegistrationNumber}}',
                                'firstName': '{{InsuredFirstName}}',
                                'lastName': '{{InsuredLastName}}',
                                'contactNumbers': [
                                  {
                                    'isPrimary': true,
                                    {{if InsuredContactNumber}}
                                        'contactNumber': {{InsuredContactNumber}}
                                    {{else}}
                                        'contactNumber': 0
                                    {{/if}}
                                  }
                                ],
                                'emailAddress': '{{InsuredEmailAddress}}'
                              }
                            }",
                            DataSources = new List<TemplateDataSource>
                            {
                                new TemplateDataSource
                                {
                                    DataSource = new DataSource
                                    {
                                        Key = "Country",
                                        SourceType = DataSourceType.ConversationData,
                                    },
                                    TemplateKey = "InsuredCountry",
                                },
                                new TemplateDataSource
                                {
                                    DataSource = new DataSource
                                    {
                                        Key = "VehicleRegistrationNumber",
                                        SourceType = DataSourceType.ConversationData,
                                    },
                                    TemplateKey = "VehicleRegistrationNumber",
                                },
                                new TemplateDataSource
                                {
                                    DataSource = new DataSource
                                    {
                                        Key = "InsuredFirstName",
                                        SourceType = DataSourceType.ConversationData,
                                    },
                                    TemplateKey = "InsuredFirstName",
                                },
                                new TemplateDataSource
                                {
                                    DataSource = new DataSource
                                    {
                                        Key = "InsuredLastName",
                                        SourceType = DataSourceType.ConversationData,
                                    },
                                    TemplateKey = "InsuredLastName",
                                },
                                new TemplateDataSource
                                {
                                    DataSource = new DataSource
                                    {
                                        Key = "InsuredEmailAddress",
                                        SourceType = DataSourceType.ConversationData,
                                    },
                                    TemplateKey = "InsuredEmailAddress",
                                },
                                new TemplateDataSource
                                {
                                    DataSource = new DataSource
                                    {
                                        Key = "InsuredContactNumber",
                                        SourceType = DataSourceType.ConversationData,
                                    },
                                    TemplateKey = "InsuredContactNumber",
                                }
                            },
                        },
                    },
                },
            }
        };

        public ITemplateGenerationActionExecutor TemplateGenerationActionExecutor { get; }

        public IConversationFlowManager ConversationExecutor { get; }

        public TemplateGenerationActionTests()
        {
            var services = new ServiceCollection();
            services.AddTemplateGenerationAction();
            services.AddScoped<IFieldsResolver, FieldsResolver>();
            services.AddScoped<IMappingService, MappingService>();
            var provider = services.BuildServiceProvider();
            this.TemplateGenerationActionExecutor = provider.GetRequiredService<ITemplateGenerationActionExecutor>();
            this.FieldsResolverService = provider.GetRequiredService<IFieldsResolver>();
        }

        [TestMethod]
        public async Task TestHandlebarGeneration()
        {
            var conversationId = "testConversation-" + Guid.NewGuid().ToString("N");
            var conversationFlowDataProvider = this.GetService<IConversationFlowDataProvider>();
            var definitions = ConversationFlowStaticDataProvider.CreateStaticDataSchema();
            this.ConverstionFlow.Data = this.FieldsResolverService.GetFieldsFromDefinitions(definitions);
            var templateStep = this.ConverstionFlow.Steps.FirstOrDefault(step => step.Action != null && step.Action.GetType() == typeof(TemplateGenerationAction));

            var countryKey = "Country";
            var countryValue = "India";

            var vehicleRegistrationKey = "VehicleRegistrationNumber";
            var vehicleRegistrationValue = "ABC 1234";

            var insuredFirstNameKey = "InsuredFirstName";
            var insuredFirstNameValue = "John";

            var insuredLastNameKey = "InsuredLastName";
            var insuredLastNameValue = "Doe";

            var insuredEmailAddressKey = "InsuredEmailAddress";
            var insuredEmailAddressValue = "johndoe@example.com";

            var contactNumbersKey = "InsuredContactNumber";
            var contactNumbersValue = 91234;

            this.ConverstionFlow.Data.Add(new Field
            {
                Key = contactNumbersKey,
                Value = contactNumbersValue,
            });

            var fields = this.ConverstionFlow.Data;

            this.FieldsResolverService.SetValueInField(fields, countryKey, countryValue);
            this.FieldsResolverService.SetValueInField(fields, vehicleRegistrationKey, vehicleRegistrationValue);
            this.FieldsResolverService.SetValueInField(fields, insuredFirstNameKey, insuredFirstNameValue);
            this.FieldsResolverService.SetValueInField(fields, insuredLastNameKey, insuredLastNameValue);
            this.FieldsResolverService.SetValueInField(fields, insuredEmailAddressKey, insuredEmailAddressValue);

            var actionResult = await this.TemplateGenerationActionExecutor.ExecuteAction(ConverstionFlow, templateStep);

            var countryActionResultKey = "country";
            var vehicleRegistrationActionResultKey = "insured.vehicleRegistrationNumber";
            var insuredFirstNameActionResultKey = "insured.firstName";
            var insuredLastNameActionResultKey = "insured.lastName";
            var insuredEmailActionResultKey = "insured.emailAddress";
            var contactNumbersActionResultKey = "insured.contactNumbers[0].contactNumber";

            var countryActionResultValue = this.FieldsResolverService.GetValueFromObject(actionResult.Data, countryActionResultKey);
            var vehicleRegistrationActionResultValue = this.FieldsResolverService.GetValueFromObject(actionResult.Data, vehicleRegistrationActionResultKey);
            var insuredFirstNameActionResultValue = this.FieldsResolverService.GetValueFromObject(actionResult.Data, insuredFirstNameActionResultKey);
            var insuredLastNameActionResultValue = this.FieldsResolverService.GetValueFromObject(actionResult.Data, insuredLastNameActionResultKey);
            var insuredEmailActionResultValue = this.FieldsResolverService.GetValueFromObject(actionResult.Data, insuredEmailActionResultKey);
            var contactNumbersActionResultValue = this.FieldsResolverService.GetValueFromObject(actionResult.Data, contactNumbersActionResultKey);

            Assert.AreEqual(countryActionResultValue.ToString(), countryValue.ToString());
            Assert.AreEqual(vehicleRegistrationActionResultValue.ToString(), vehicleRegistrationValue.ToString());
            Assert.AreEqual(insuredFirstNameActionResultValue.ToString(), insuredFirstNameValue.ToString());
            Assert.AreEqual(insuredLastNameActionResultValue.ToString(), insuredLastNameValue.ToString());
            Assert.AreEqual(insuredEmailActionResultValue.ToString(), insuredEmailAddressValue.ToString());
            Assert.AreEqual(contactNumbersActionResultValue.ToString(), contactNumbersValue.ToString());
        }
    }
}
