using COE.AI.Flow.Models;
using COE.AI.Flow.Models.Data;
using COE.AI.Flow.Models.Fields;
using COE.AI.Flow.Models.Steps;
using COE.AI.Flow.Models.Steps.Actions.ApiRequest;
using COE.AI.Flow.Models.Steps.Actions.ApiRequest.Fields;
using COE.AI.Flow.Models.Steps.Actions.FileUpload;
using COE.AI.Flow.Models.Steps.Actions.TemplateGeneration;
using COE.AI.Flow.Models.Steps.Results.Boolean;
using COE.AI.Flow.Models.Steps.Results.ButtonMenu;
using COE.AI.Flow.Models.Steps.Results.DateTime;
using COE.AI.Flow.Models.Steps.Results.Email;
using COE.AI.Flow.Models.Steps.Results.FileUpload;
using COE.AI.Flow.Models.Steps.Results.Interruption;
using COE.AI.Flow.Models.Steps.Results.Location;
using COE.AI.Flow.Models.Steps.Results.Login;
using COE.AI.Flow.Models.Steps.Results.None;
using COE.AI.Flow.Models.Steps.Results.Number;
using COE.AI.Flow.Models.Steps.Results.Object;
using COE.AI.Flow.Models.Steps.Results.Termination;
using COE.AI.Flow.Models.Steps.Results.Text;
using System.Collections.Generic;

namespace COE.AI.Flow.Data.Static.ConversationFlow
{
    /// <summary>
    /// This class has all the methods to provide static hard coded data related to conversation flow.
    /// </summary>
    public class ConversationFlowStaticDataProvider
    {
        public static List<FieldDefinition> GetClaimsConversationFlowFields()
        {
            return new List<FieldDefinition>
            {
                 new FieldDefinition
                {
                    Id = "FieldDefinition-1",
                    Key = "Stage",
                    Title = new LocaleText
                    {
                        { "en-TT", "Stage" },
                    },
                    Type = FieldType.Simple,
                    ValueType = FieldValueType.String
                },
                new FieldDefinition
                {
                    Id = "FieldDefinition-2",
                    Key = "Country",
                    Title = new LocaleText
                    {
                        { "en-TT", "Country" },
                    },
                    Type = FieldType.Simple,
                    ValueType = FieldValueType.String
                },
                new FieldDefinition
                {
                    Id = "FieldDefinition-3",
                    Key = "Type",
                    Title = new LocaleText
                    {
                        { "en-TT", "Claim Type" },
                    },
                    Type = FieldType.Simple,
                    ValueType = FieldValueType.String
                },
                new FieldDefinition
                {
                    Id = "FieldDefinition-4",
                    Key = "SubType",
                    Title = new LocaleText
                    {
                        { "en-TT", "Claim Sub-Type" },
                    },
                    Type = FieldType.Simple,
                    ValueType = FieldValueType.String
                },
                new FieldDefinition
                {
                    Id = "FieldDefinition-5",
                    Key = "VehicleRegistrationNumber",
                    Title = new LocaleText
                    {
                        { "en-TT", "Insured Vehicle's Registration Number" }
                    },
                    Type = FieldType.Simple,
                    ValueType = FieldValueType.String
                },
                new FieldDefinition
                {
                    Id = "FieldDefinition-6",
                    Key = "InsuredFirstName",
                    Title = new LocaleText
                    {
                        { "en-TT", "Insured Person's First Name" },
                    },
                    Type = FieldType.Simple,
                    ValueType = FieldValueType.String
                },
                new FieldDefinition
                {
                    Id = "FieldDefinition-7",
                    Key = "InsuredLastName",
                    Title = new LocaleText
                    {
                        { "en-TT", "Insured Person's Last Name" }
                    },
                    Type = FieldType.Simple,
                    ValueType = FieldValueType.String
                },
                new FieldDefinition
                {
                    Id = "FieldDefinition-8",
                    Key = "InsuredContactNumbers",
                    Title = new LocaleText
                    {
                        { "en-TT", "Insured Person's Contact Numbers" }
                    },
                    Type = FieldType.ObjectArray,
                    ValueType = FieldValueType.Array,
                    Subfields = new List<FieldDefinition>
                    {
                        new FieldDefinition
                        {
                            Key = "0",
                            Type = FieldType.ObjectArrayIndex,
                            Subfields  = new List<FieldDefinition>
                            {
                                new FieldDefinition
                                {
                                    Id = "FieldDefinition-9",
                                    Key = "InsuredIsPrimary",
                                    Title = new LocaleText
                                    {
                                        { "en-TT", "Is the Insured Person's contact number a Primary Number?" }
                                    },
                                    Type = FieldType.Simple,
                                    ValueType = FieldValueType.Boolean
                                },
                                new FieldDefinition
                                {
                                    Id = "FieldDefinition-10",
                                    Key = "InsuredContactNumber",
                                    Title = new LocaleText
                                    {
                                        { "en-TT", "Insured Person's Contact Number" }
                                    },
                                    Type = FieldType.Simple,
                                    ValueType = FieldValueType.String
                                },
                                new FieldDefinition
                                {
                                    Id = "FieldDefinition-11",
                                    Key = "InsuredType",
                                    Title = new LocaleText
                                    {
                                        { "en-TT", "Insured Person's Contact Number Type" }
                                    },
                                    Type = FieldType.Simple,
                                    ValueType = FieldValueType.String
                                },
                            },
                        }
                    }
                },
                new FieldDefinition
                {
                    Id = "FieldDefiniton-12",
                    Key = "InsuredEmailAddress",
                    Title = new LocaleText
                    {
                        { "en-TT", "Insured Person's Email Address" }
                    },
                    Type = FieldType.Simple,
                    ValueType = FieldValueType.String
                },
                new FieldDefinition
                {
                    Id = "FieldDefinition-13",
                    Key = "IsTheInsured",
                    Title = new LocaleText
                    {
                        { "en-TT", "Is the driver insured" }
                    },
                    Type = FieldType.Simple,
                    ValueType = FieldValueType.Boolean
                },
                new FieldDefinition
                {
                    Id = "FieldDefinition-14",
                    Key = "RelationshipToInsured",
                    Title = new LocaleText
                    {
                        { "en-TT", "Driver's relationship to the Insured" }
                    },
                    Type = FieldType.Simple,
                    ValueType = FieldValueType.String
                },
                new FieldDefinition
                {
                    Id = "DataFieldDefintion-15",
                    Key = "DriverFirstName",
                    Title = new LocaleText
                    {
                        { "en-TT", "Driver's First Name" }
                    },
                    Type = FieldType.Simple,
                    ValueType = FieldValueType.String
                },
                new FieldDefinition
                {
                    Id = "FieldDefinition-16",
                    Key = "DriverLastName",
                    Title = new LocaleText
                    {
                        { "en-TT", "Driver's Last Name" }
                    },
                    Type = FieldType.Simple,
                    ValueType = FieldValueType.String
                },
                new FieldDefinition
                {
                    Id = "FieldDefinition-17",
                    Key = "DriverSex",
                    Title = new LocaleText
                    {
                        { "en-TT", "Driver's sex" }
                    },
                    Type = FieldType.Simple,
                    ValueType = FieldValueType.String
                },
                new FieldDefinition
                {
                    Id = "DataFieldDefiniton-18",
                    Key = "DriverDateOfBirth",
                    Title = new LocaleText
                    {
                        { "en-TT", "Driver's Date of Birth" }
                    },
                    Type = FieldType.Simple,
                    ValueType = FieldValueType.DateTime,
                },
                new FieldDefinition
                {
                    Id = "FieldDefinition-PermitSuffix",
                    Key = "DriverPermitNumberSuffix",
                    Title = new LocaleText
                    {
                        { "en-TT", "Permit Number Suffix" }
                    },
                    Type = FieldType.Simple,
                    ValueType = FieldValueType.String,
                },
                new FieldDefinition
                {
                    Id = "FieldDefinition-19",
                    Key = "DriverContactNumbers",
                    Title = new LocaleText
                    {
                        { "en-TT", "Driver's Contact Number" }
                    },
                    Type = FieldType.ObjectArray,
                    ValueType = FieldValueType.Array,
                    Subfields = new List<FieldDefinition>
                    {
                        new FieldDefinition
                        {
                            Key = "0",
                            Type = FieldType.ObjectArrayIndex,
                            Subfields = new List<FieldDefinition>
                            {
                                new FieldDefinition
                                {
                                    Id = "FieldDefinition-20",
                                    Key = "IsPrimary",
                                    Title = new LocaleText
                                    {
                                        { "en-TT", "Is Driver's contact number primary?" }
                                    },
                                    Type = FieldType.Simple,
                                    ValueType = FieldValueType.Boolean
                                },
                                new FieldDefinition
                                {
                                    Id = "FieldDefinition-21",
                                    Key = "ContactNumber",
                                    Title = new LocaleText
                                    {
                                        { "en-TT", "Driver's Contact Number" }
                                    },
                                    Type = FieldType.Simple,
                                    ValueType = FieldValueType.String
                                },
                                new FieldDefinition
                                {
                                    Id = "FieldDefintion-22",
                                    Key = "Type",
                                    Title = new LocaleText
                                    {
                                        { "en-TT", "Driver's Contact Number Type" }
                                    },
                                    Type = FieldType.Simple,
                                    ValueType = FieldValueType.String
                                },
                            }
                        }
                    }
                },
                new FieldDefinition
                {
                    Id = "FieldDefinition-23",
                    Key = "DriverEmailAddress",
                    Title = new LocaleText
                    {
                        { "en-TT", "Driver's Email Address" }
                    },
                    Type = FieldType.Simple,
                    ValueType = FieldValueType.String
                },
                new FieldDefinition
                {
                    Id = "FieldDefinition-24",
                    Key = "DriverPermitNumber",
                    Title = new LocaleText
                    {
                        { "en-TT", "Driver's Permit Number" }
                    },
                    Type = FieldType.Simple,
                    ValueType = FieldValueType.String
                },
                new FieldDefinition
                {
                    Id = "FieldDefiniton-25",
                    Key = "AllowedVehicleClass",
                    Title = new LocaleText
                    {
                        { "en-TT", "Driver's Allowed Vehicle Class" }
                    },
                    Type = FieldType.Simple,
                    ValueType = FieldValueType.Integer
                },
                new FieldDefinition
                {
                    Id = "FieldDefinition-26",
                    Key = "DateOfFirstIssue",
                    Title = new LocaleText
                    {
                        { "en-TT", "Driver Permit's Date Of First Issue" }
                    },
                    Type = FieldType.Simple,
                    ValueType = FieldValueType.DateTime
                },
                new FieldDefinition
                {
                    Id = "FieldDefinition-27",
                    Key = "DateOfRenewal",
                    Title = new LocaleText
                    {
                        { "en-TT", "Driver Permit's Date of Renewal" }
                    },
                    Type = FieldType.Simple,
                    ValueType = FieldValueType.DateTime
                },
                new FieldDefinition
                {
                    Id = "FieldDefinition-28",
                    Key = "DateOfExpiry",
                    Title = new LocaleText
                    {
                        { "en-TT", "Driver Permit's Date of Expiry" }
                    },
                    Type = FieldType.Simple,
                    ValueType= FieldValueType.DateTime
                },
                new FieldDefinition
                {
                    Id = "FieldDefinition-29",
                    Key = "HadInsuredPermission",
                    Title = new LocaleText
                    {
                        { "en-TT", "Had Insured Permission" }
                    },
                    Type = FieldType.Simple,
                    ValueType = FieldValueType.Boolean
                },
                new FieldDefinition
                {
                    Id = "FieldDefinition-30",
                    Key = "DateTimeOfLoss",
                    Title = new LocaleText
                    {
                        { "en-TT", "Date Time of Loss" }
                    },
                    Type = FieldType.Simple,
                    ValueType = FieldValueType.DateTime
                },
                new FieldDefinition
                {
                    Id = "FieldDefinition-31",
                    Key = "LocationOfLoss",
                    Title = new LocaleText
                    {
                        { "en-TT", "Location of Loss" }
                    },
                    Type = FieldType.Simple,
                    ValueType = FieldValueType.Object
                },
                new FieldDefinition
                {
                    Id = "FieldDefinition-32",
                    Key = "CauseOfLoss",
                    Title = new LocaleText
                    {
                        { "en-TT", "Cause of Loss" }
                    },
                    Type = FieldType.Simple,
                    ValueType = FieldValueType.String
                },
                new FieldDefinition
                {
                    Id = "FieldDefinition-33",
                    Key = "DetailsOfDamage",
                    Title = new LocaleText
                    {
                        { "en-TT", "Details of Damage" }
                    },
                    Type = FieldType.Simple,
                    ValueType = FieldValueType.String
                },
                new FieldDefinition
                {
                    Id = "FieldDefinition-34",
                    Key = "HasRepairEstimate",
                    Title = new LocaleText
                    {
                        { "en-TT", "IS there any repair estimates on damages of Insured Vehicles?" }
                    },
                    Type = FieldType.Simple,
                    ValueType = FieldValueType.Boolean
                },
                new FieldDefinition
                {
                    Id = "FieldDefinition-35",
                    Key = "RepairInstructionsGiven",
                    Title = new LocaleText
                    {
                        {"en-TT", "Is Repair Instructions given?" }
                    },
                    Type = FieldType.Simple,
                    ValueType = FieldValueType.Boolean
                },
                new FieldDefinition
                {
                    Id = "FieldDefinition-36",
                    Key = "UseInsurerGarage",
                    Title = new LocaleText
                    {
                        { "en-TT", "Use Insurer Garage for Repairs?" }
                    },
                    Type = FieldType.Simple,
                    ValueType = FieldValueType.Boolean
                },
                new FieldDefinition
                {
                    Id = "FieldDefinition-37",
                    Key = "PreferredGarage",
                    Title = new LocaleText
                    {
                        { "en-TT", "Preferred Garage for Repairs" }
                    },
                    Type = FieldType.Simple,
                    ValueType = FieldValueType.String
                },
                new FieldDefinition
                {
                    Id = "FieldDefinition-38",
                    Key = "HadThirdPartyDamage",
                    Title = new LocaleText
                    {
                        { "en-TT", "Had Third Party Garage?" }
                    },
                    Type = FieldType.Simple,
                    ValueType = FieldValueType.Boolean
                },
                new FieldDefinition
                {
                    Id = "FieldDefinition-39",
                    Key = "ThirdPartyDamageCount",
                    Title = new LocaleText
                    {
                        { "en-TT", "Third Party Damage Count" }
                    },
                    Type = FieldType.Simple,
                    ValueType = FieldValueType.Integer
                },
                new FieldDefinition
                {
                    Id = "FieldDefinition-40",
                    Key = "ThirdPartyDamage",
                    Title = new LocaleText
                    {
                        { "en-TT", "Third Party Damage" }
                    },
                    Type = FieldType.ObjectArray,
                    ValueType = FieldValueType.Array,
                    Subfields = new List<FieldDefinition>
                    {
                        new FieldDefinition
                        {
                            Key = "0",
                            Type = FieldType.ObjectArrayIndex,
                            Subfields = new List<FieldDefinition>
                            {
                                new FieldDefinition
                                {
                                    Id = "FieldDefinition-40.1",
                                    Key = "OwnerFirstName",
                                    Title = new LocaleText
                                    {
                                        { "en-TT", "Third Party Damage Owner First Name" }
                                    },
                                    Type = FieldType.Simple,
                                    ValueType = FieldValueType.String
                                },
                                new FieldDefinition
                                {
                                    Id = "FieldDefinition-40.2",
                                    Key = "OwnerLastName",
                                    Title = new LocaleText
                                    {
                                        { "en-TT", "Third Party Damage Owner Last Name" }
                                    },
                                    Type = FieldType.Simple,
                                    ValueType = FieldValueType.String
                                },
                                new FieldDefinition
                                {
                                    Id = "FieldDefinition-40.3",
                                    Key = "OwnerAddressLine1",
                                    Title = new LocaleText
                                    {
                                        { "en-TT", "Third Party Damage Owner Address Line 1" }
                                    },
                                    Type = FieldType.Simple,
                                    ValueType = FieldValueType.String
                                },
                                new FieldDefinition
                                {
                                    Id = "FieldDefinition-40.4",
                                    Key = "OwnerAddressLine2",
                                    Title = new LocaleText
                                    {
                                        { "en-TT", "Third Party Damage Owner Address Line 2" }
                                    },
                                    Type = FieldType.Simple,
                                    ValueType = FieldValueType.String
                                },
                                new FieldDefinition
                                {
                                    Id = "FieldDefinition-40.5",
                                    Key = "OwnerAddressLine3",
                                    Title = new LocaleText
                                    {
                                        { "en-TT", "Third Party Damage Owner Address Line 3" }
                                    },
                                    Type = FieldType.Simple,
                                    ValueType = FieldValueType.String
                                },
                                new FieldDefinition
                                {
                                    Id = "FieldDefinition-40.6",
                                    Key = "OwnerEmailAddress",
                                    Title = new LocaleText
                                    {
                                        { "en-TT", "Third Party Damage Owner Email Address" }
                                    },
                                    Type = FieldType.Simple,
                                    ValueType = FieldValueType.String
                                },
                                new FieldDefinition
                                {
                                    Id = "FieldDefinition-40.7",
                                    Key = "OwnerContactNumbers",
                                    Title = new LocaleText
                                    {
                                        { "en-TT", "Third Party Damage Owner Email Address" }
                                    },
                                    Type = FieldType.ObjectArray,
                                    ValueType = FieldValueType.Array,
                                    Subfields = new List<FieldDefinition>
                                    {
                                        new FieldDefinition
                                        {
                                           Key = "0",
                                           Type = FieldType.ObjectArrayIndex,
                                           Subfields = new List<FieldDefinition>
                                           {
                                               new FieldDefinition
                                               {
                                                   Id = "FieldDefinition-40.8",
                                                   Key = "ContactNumber",
                                                   Title = new LocaleText
                                                   {
                                                       { "en-TT", "Third Party Damage Owner's Contact Number" }
                                                   },
                                                   Type = FieldType.Simple,
                                                   ValueType = FieldValueType.String
                                               },
                                               new FieldDefinition
                                               {
                                                   Id = "FieldDefinition-40.9",
                                                   Key = "Type",
                                                   Title = new LocaleText
                                                   {
                                                       { "en-TT", "Third Party Damage Owner's Contact Number Type" }
                                                   },
                                                   Type = FieldType.Simple,
                                                   ValueType = FieldValueType.String
                                               },
                                               new FieldDefinition
                                               {
                                                   Id = "FieldDefinition-40.10",
                                                   Key = "IsPrimary",
                                                   Title = new LocaleText
                                                   {
                                                       { "en-TT", "Third Party Damage Owner's Contact Number Is Primary?" }
                                                   },
                                                   Type = FieldType.Simple,
                                                   ValueType = FieldValueType.Boolean
                                               },
                                               new FieldDefinition
                                               {
                                                   Id = "FieldDefinition-40.11",
                                                   Key = "Extension",
                                                   Title = new LocaleText
                                                   {
                                                       { "en-TT", "Third Party Damage Owner's Contact Number Extension?" }
                                                   },
                                                   Type = FieldType.Simple,
                                                   ValueType = FieldValueType.Boolean
                                               },

                                           }
                                        }
                                    }
                                },

                                new FieldDefinition
                                {
                                    Id = "FieldDefinition-41",
                                    Key = "ThirdPartyDamageVehicleRegistrationNumber",
                                    Title = new LocaleText
                                    {
                                        { "en-TT", "Third Party Damage Vehicle Registration Number" }
                                    },
                                    Type = FieldType.Simple,
                                    ValueType = FieldValueType.String
                                },
                                new FieldDefinition
                                {
                                    Id = "FieldDefinition-42",
                                    Key = "YearOfManufacture",
                                    Title = new LocaleText
                                    {
                                        { "en-TT", "Third Party Damage Vehicle Year Of Manufacture" }
                                    },
                                    Type = FieldType.Simple,
                                    ValueType = FieldValueType.String
                                },
                                new FieldDefinition
                                {
                                    Id = "FieldDefinition-43",
                                    Key = "Make",
                                    Title = new LocaleText
                                    {
                                        { "en-TT", "Make of Third Party Damage Vehicle" }
                                    },
                                    Type = FieldType.Simple,
                                    ValueType = FieldValueType.String
                                },
                                new FieldDefinition
                                {
                                    Id = "FieldDefinition-43",
                                    Key = "Model",
                                    Title = new LocaleText
                                    {
                                        { "en-TT", "Model of Third Party Damage Vehicle" }
                                    },
                                    Type = FieldType.Simple,
                                    ValueType = FieldValueType.String
                                },
                                new FieldDefinition
                                {
                                    Id = "FieldDefinition-44",
                                    Key = "ThirdPartyDamageDriverFirstName",
                                    Title = new LocaleText
                                    {
                                        { "en-TT", "First Name of Third Party Damage Driver" }
                                    },
                                    Type = FieldType.Simple,
                                    ValueType = FieldValueType.String
                                },
                                new FieldDefinition
                                {
                                    Id = "FieldDefinition-41",
                                    Key = "ThirdPartyDamageDriverLastName",
                                    Title = new LocaleText
                                    {
                                        { "en-TT", "Last Name of Third Party Damage Driver" }
                                    },
                                    Type = FieldType.Simple,
                                    ValueType = FieldValueType.String
                                },
                                new FieldDefinition
                                {
                                    Id = "FieldDefinition-42",
                                    Key = "ThirdPartyDamageDriverDateOfBirth",
                                    Title = new LocaleText
                                    {
                                        { "en-TT", "Date of Birth of Third Party Damage Driver" }
                                    },
                                    Type = FieldType.Simple,
                                    ValueType = FieldValueType.DateTime
                                },
                                new FieldDefinition
                                {
                                    Id = "FieldDefinition-43",
                                    Key = "OtherPropertyDamage",
                                    Title = new LocaleText
                                    {
                                        { "en-TT", "Other Property Damage?" }
                                    },
                                    Type = FieldType.Simple,
                                    ValueType = FieldValueType.Boolean,
                                }
                            }
                        }
                    }
                },
                new FieldDefinition
                {
                    Id = "FieldDefinition-44",
                    Key = "HadThirdPartyInjury",
                    Title = new LocaleText
                    {
                        { "en-TT", "Had third party Injury?" }
                    },
                    Type = FieldType.Simple,
                    ValueType = FieldValueType.Boolean
                },
                new FieldDefinition
                {
                    Id = "FieldDefinition-45",
                    Key = "ThirdPartyInjuryCount",
                    Title = new LocaleText
                    {
                        { "en-TT", "Third Party Injury Count" }
                    },
                    Type = FieldType.Simple,
                    ValueType = FieldValueType.Integer
                },
                new FieldDefinition
                {
                    Id = "FieldDefinition-46",
                    Key = "ThirdPartyInjury",
                    Title = new LocaleText
                    {
                        { "en-TT", "Third Party Injury" }
                    },
                    Type = FieldType.ObjectArray,
                    ValueType = FieldValueType.Array,
                    Subfields = new List<FieldDefinition>
                    {
                        new FieldDefinition
                        {
                            Key = "0",
                            Type = FieldType.ObjectArrayIndex,
                            Subfields =  new List<FieldDefinition>
                            {
                                new FieldDefinition
                                {
                                    Id = "FieldDefinition-46",
                                    Key = "Role",
                                    Title = new LocaleText
                                    {
                                        { "en-TT", "Third Party Injury Person's Role" }
                                    },
                                    Type =  FieldType.Simple,
                                    ValueType = FieldValueType.String
                                },
                                new FieldDefinition
                                {
                                    Id = "FieldDefinition-47",
                                    Key = "ThirdPartyInjuryFirstName",
                                    Title = new LocaleText
                                    {
                                        { "en-TT", "Third Party Injury Person's First Name" }
                                    },
                                    Type = FieldType.Simple,
                                    ValueType = FieldValueType.String
                                },
                                new FieldDefinition
                                {
                                    Id = "FieldDefinition-48",
                                    Key = "ThirdPartyInjuryLastName",
                                    Title = new LocaleText
                                    {
                                        { "en-TT", "Third Party Injury Person's Last Name" }
                                    },
                                    Type = FieldType.Simple,
                                    ValueType = FieldValueType.String
                                },
                                new FieldDefinition
                                {
                                    Id = "FieldDefinition-49",
                                    Key = "ThirdPartyDamageDateOfBirth",
                                    Title = new LocaleText
                                    {
                                        { "en-TT", "Third Party Injury Person's Date Of Birth" }
                                    },
                                    Type = FieldType.Simple,
                                    ValueType = FieldValueType.DateTime
                                },
                                new FieldDefinition
                                {
                                    Id = "FieldDefinition-50",
                                    Key = "ThirdPartyInjuryContactNumbers",
                                    Title = new LocaleText
                                    {
                                        { "en-TT", "Third Party Injury Contact Numbers" }
                                    },
                                    Type = FieldType.ObjectArray,
                                    ValueType = FieldValueType.Array,
                                    Subfields = new List<FieldDefinition>
                                    {
                                        new FieldDefinition
                                        {
                                            Key = "0",
                                            Type = FieldType.ObjectArrayIndex,
                                            Subfields = new List<FieldDefinition>
                                            {
                                                new FieldDefinition
                                                {
                                                    Id = "FieldDefinition-51",
                                                    Key = "IsPrimary",
                                                    Title = new LocaleText
                                                    {
                                                        { "en-TT", "Third Party Injury Person's Contact Number is Primary?" }
                                                    },
                                                    Type = FieldType.Simple,
                                                    ValueType = FieldValueType.Boolean
                                                },
                                                new FieldDefinition
                                                {
                                                    Id = "FieldDefinition-52",
                                                    Key = "ContactNumber",
                                                    Title = new LocaleText
                                                    {
                                                        { "en-TT", "Third Party Injury Person's Contact Number" }
                                                    },
                                                    Type = FieldType.Simple,
                                                    ValueType = FieldValueType.String
                                                },
                                                new FieldDefinition
                                                {
                                                    Id = "FieldDefinition-53",
                                                    Key = "Type",
                                                    Title = new LocaleText
                                                    {
                                                        { "en-TT", "Third Party Injury Person's Contact Number Type" }
                                                    },
                                                    Type = FieldType.Simple,
                                                    ValueType = FieldValueType.String
                                                }
                                            }
                                        }
                                    }
                                },
                                new FieldDefinition
                                {
                                    Id = "FieldDefinition-53",
                                    Key = "ThirdPartyInjuryEmailAddress",
                                    Title = new LocaleText
                                    {
                                        { "en-TT", "Third Party Injury Person's Email Address" }
                                    },
                                    Type = FieldType.Simple,
                                    ValueType = FieldValueType.String
                                },
                                new FieldDefinition
                                {
                                    Id = "FieldDefinition-54",
                                    Key = "ThirdPartyInjuryNatureAndExtent",
                                    Title = new LocaleText
                                    {
                                        { "en-TT", "Third Party Injury's Nature and Extent" }
                                    },
                                    Type = FieldType.Simple,
                                    ValueType = FieldValueType.String
                                }
                            }
                        }
                    }
                },
                new FieldDefinition
                {
                    Id = "FieldDefinition-54",
                    Key = "HadWitnesses",
                    Title = new LocaleText
                    {
                        { "en-TT", "Had Witnesses?" }
                    },
                    Type = FieldType.Simple,
                    ValueType = FieldValueType.Boolean
                },
                new FieldDefinition
                {
                    Id = "FieldDefinition-55",
                    Key = "WitnessesCount",
                    Title = new LocaleText
                    {
                        { "en-TT", "Witnesses Count" }
                    },
                    Type = FieldType.Simple,
                    ValueType = FieldValueType.Integer
                },
                new FieldDefinition
                {
                    Id = "FieldDefinition-56",
                    Key = "Witnesses",
                    Title = new LocaleText
                    {
                        { "en-TT", "Witnesses" }
                    },
                    Type = FieldType.ObjectArray,
                    ValueType = FieldValueType.Array,
                    Subfields = new List<FieldDefinition>
                    {
                        new FieldDefinition
                        {
                            Key = "0",
                            Type = FieldType.ObjectArrayIndex,
                            Subfields = new List<FieldDefinition>
                            {
                                new FieldDefinition
                                {
                                    Id = "FieldDefinition-57",
                                    Key = "WitnessFirstName",
                                    Title = new LocaleText
                                    {
                                        { "en-TT", "Witness First Name" }
                                    },
                                    Type = FieldType.Simple,
                                    ValueType = FieldValueType.String
                                },
                                new FieldDefinition
                                {
                                    Id = "FieldDefinition-58",
                                    Key = "WitnessLastName",
                                    Title = new LocaleText
                                    {
                                        { "en-TT", "Witness Last Name" }
                                    },
                                    Type = FieldType.Simple,
                                    ValueType = FieldValueType.String
                                },
                                new FieldDefinition
                                {
                                    Id = "FieldDefinition-59",
                                    Key = "WitnessContactNumbers",
                                    Title = new LocaleText
                                    {
                                        { "en-TT", "Witnesses Contact Numbers" }
                                    },
                                    Type = FieldType.ObjectArray,
                                    ValueType = FieldValueType.Array,
                                    Subfields = new List<FieldDefinition>
                                    {
                                        new FieldDefinition
                                    {
                                            Key = "0",
                                            Type = FieldType.ObjectArrayIndex,
                                            Subfields = new List<FieldDefinition>
                                            {
                                                new FieldDefinition
                                                {
                                                    Id = "FieldDefinition-60",
                                                    Key = "IsPrimary",
                                                    Title = new LocaleText
                                                    {
                                                        { "en-TT", "Wintess Contact Number is Primary?" }
                                                    },
                                                    Type = FieldType.Simple,
                                                    ValueType = FieldValueType.Boolean
                                                },
                                                new FieldDefinition
                                                {
                                                    Id = "FieldDefinition-61",
                                                    Key = "ContactNumber",
                                                    Title = new LocaleText
                                                    {
                                                        { "en-TT", "Witness Contact Nunber" }
                                                    },
                                                    Type = FieldType.Simple,
                                                    ValueType = FieldValueType.String
                                                },
                                                new FieldDefinition
                                                {
                                                    Id = "FieldDefinition-62",
                                                    Key = "Type",
                                                    Title = new LocaleText
                                                    {
                                                        { "en-TT", "Witness Contact Number Type" }
                                                    },
                                                    Type = FieldType.Simple,
                                                    ValueType = FieldValueType.String
                                                }
                                            }
                                        }
                                    }
                                },
                                new FieldDefinition
                                {
                                    Id = "FieldDefinition-63",
                                    Key = "WitnessEmailAddress",
                                    Title = new LocaleText
                                    {
                                        { "en-TT", "Witness Email Address" }
                                    },
                                    Type = FieldType.Simple,
                                    ValueType = FieldValueType.String
                                }
                            }

                        }
                    }
                },
                new FieldDefinition
                {
                    Id = "FieldDefinition-64",
                    Key = "IsDeclarationAgreed",
                    Title = new LocaleText
                    {
                        { "en-TT", "Is Declaration Agreed" }
                    },
                    Type = FieldType.Simple,
                    ValueType = FieldValueType.Boolean
                },
                new FieldDefinition
                {
                    Id = "FieldDefinition-65",
                    Key = "DateOfReport",
                    Title = new LocaleText
                    {
                        { "en-TT", "Date Of Report" }
                    },
                    Type = FieldType.Simple,
                    ValueType = FieldValueType.DateTime
                },
                new FieldDefinition
                {
                    Id = "FieldDefinition-66",
                    Key = "InsuredDateOfBirth",
                    Title = new LocaleText
                    {
                        { "en-TT", "Insured Person's Date of Birth" }
                    },
                    Type = FieldType.Simple,
                    ValueType = FieldValueType.DateTime
                },
                new FieldDefinition
                {
                    Id = "FieldDefinition-67",
                    Key = "InsuredGender",
                    Title = new LocaleText
                    {
                        { "en-TT", "Insured Person's Gender" }
                    },
                    Type = FieldType.Simple,
                    ValueType = FieldValueType.String
                },
                new FieldDefinition
                {
                    Id = "FieldDefinition-68",
                    Key = "HasMadePreviousClaims",
                    Title = new LocaleText
                    {
                        { "en-TT", "Has the Insured Person made any Previous Claims?" }
                    },
                    Type = FieldType.Simple,
                    ValueType = FieldValueType.Boolean
                },
                new FieldDefinition
                {
                    Id = "FieldDefinition-69",
                    Key = "ResidentialAddressLine1",
                    Title = new LocaleText
                    {
                        { "en-TT", "Driver's Residential Address Line 1" }
                    },
                    Type = FieldType.Simple,
                    ValueType = FieldValueType.String
                },
                new FieldDefinition
                {
                    Id = "FieldDefinition-70",
                    Key = "ResidentialAddressLine2",
                    Title = new LocaleText
                    {
                        { "en-TT", "Driver's Residential Address Line 2" }
                    },
                    Type = FieldType.Simple,
                    ValueType = FieldValueType.String
                },
                new FieldDefinition
                {
                    Id = "FieldDefinition-71",
                    Key = "ResidentialAddressLine3",
                    Title = new LocaleText
                    {
                        { "en-TT", "Driver's Residential Address Line 3" }
                    },
                    Type = FieldType.Simple,
                    ValueType = FieldValueType.String
                },
                new FieldDefinition
                {
                    Id = "FieldDefinition-72",
                    Key = "BusinessAddressLine1",
                    Title = new LocaleText
                    {
                        { "en-TT", "Driver's Business Address Line 1" }
                    },
                    Type = FieldType.Simple,
                    ValueType = FieldValueType.String
                },
                new FieldDefinition
                {
                    Id = "FieldDefinition-73",
                    Key = "BusinessAddressLine2",
                    Title = new LocaleText
                    {
                        { "en-TT", "Driver's Business Address Line 2" }
                    },
                    Type = FieldType.Simple,
                    ValueType = FieldValueType.String
                },
                new FieldDefinition
                {
                    Id = "FieldDefinition-74",
                    Key = "Occupation",
                    Title = new LocaleText
                    {
                        { "en-TT", "Driver's Occupation" }
                    },
                    Type = FieldType.Simple,
                    ValueType = FieldValueType.String
                },
                new FieldDefinition
                {
                    Id = "FieldDefinition-75",
                    Key = "Employer",
                    Title = new LocaleText
                    {
                        { "en-TT", "Driver's Employer" }
                    },
                    Type = FieldType.Simple,
                    ValueType = FieldValueType.String
                },
                new FieldDefinition
                {
                    Id = "FieldDefinition-76",
                    Key = "VehicleUsage",
                    Title = new LocaleText
                    {
                        { "en-TT", "Accident Particulars of use Vehicle Usage" }
                    },
                    Type = FieldType.Simple,
                    ValueType = FieldValueType.String
                },
                new FieldDefinition
                {
                    Id = "FieldDefinition-77",
                    Key = "Purpose",
                    Title = new LocaleText
                    {
                        { "en-TT", "Accident Particulars of use Purpose" }
                    },
                    Type = FieldType.Simple,
                    ValueType = FieldValueType.String
                },
                new FieldDefinition
                {
                    Id = "FieldDefinition-78",
                    Key = "Speed",
                    Title = new LocaleText
                    {
                        { "en-TT", "Accident Particulars of use Speed" }
                    },
                    Type = FieldType.Simple,
                    ValueType = FieldValueType.String
                },
                new FieldDefinition
                {
                    Id = "FieldDefinition-79",
                    Key = "LossDescription",
                    Title = new LocaleText
                    {
                        { "en-TT", "Accident Loss Description" }
                    },
                    Type = FieldType.Simple,
                    ValueType = FieldValueType.String
                },
                new FieldDefinition
                {
                    Id = "FieldDefinition-80",
                    Key = "WasLossReported",
                    Title = new LocaleText
                    {
                        { "en-TT", "Was Accident Loss Reported?" }
                    },
                    Type = FieldType.Simple,
                    ValueType = FieldValueType.Boolean
                },
                new FieldDefinition
                {
                    Id = "FieldDefinition-81",
                    Key = "PoliceStation",
                    Title = new LocaleText
                    {
                        { "en-TT", "Reporting Police Station" }
                    },
                    Type = FieldType.Simple,
                    ValueType = FieldValueType.String
                },
                new FieldDefinition
                {
                    Id = "FieldDefinition-82",
                    Key = "Title",
                    Title = new LocaleText
                    {
                        { "en-TT", "Reporting Police Officer's Rank Title" }
                    },
                    Type = FieldType.Simple,
                    ValueType = FieldValueType.String
                },
                new FieldDefinition
                {
                    Id = "FieldDefinition-83",
                    Key = "ReportingPoliceOfficerRankOther",
                    Title = new LocaleText
                    {
                        { "en-TT", "Reporting Police Officer's Rank Other" }
                    },
                    Type = FieldType.Simple,
                    ValueType = FieldValueType.String
                },
                new FieldDefinition
                {
                    Id = "FieldDefinition-84",
                    Key = "PoliceOfficerName",
                    Title = new LocaleText
                    {
                        { "en-TT", "Reporting Police Officer's Name" }
                    },
                    Type = FieldType.Simple,
                    ValueType = FieldValueType.String
                },
                new FieldDefinition
                {
                    Id = "FieldDefinition-85",
                    Key = "BadgeNo.",
                    Title = new LocaleText
                    {
                        { "en-TT", "Reporting Police Officer's Badge Number" }
                    },
                    Type = FieldType.Simple,
                    ValueType = FieldValueType.String
                },
                new FieldDefinition
                {
                    Id = "FieldDefinition-86",
                    Key = "AreaOfDamage",
                    Title = new LocaleText
                    {
                        { "en-TT", "Area of Damage to Windscreen" }
                    },
                    Type = FieldType.Simple,
                    ValueType = FieldValueType.String
                },
                new FieldDefinition
                {
                    Id = "FieldDefinition-87",
                    Key = "AreaOfDamage",
                    Title = new LocaleText
                    {
                        { "en-TT", "Area of Damage to Windscreen" }
                    },
                    Type = FieldType.Simple,
                    ValueType = FieldValueType.String
                },
                new FieldDefinition
                {
                    Id = "FieldDefinition-88",
                    Key = "OtherDamageToWindshield",
                    Title = new LocaleText
                    {
                        { "en-TT", "Area of Damage to Windscreen" }
                    },
                    Type = FieldType.Simple,
                    ValueType = FieldValueType.String
                },
                new FieldDefinition
                {
                    Id = "FieldDefinition-89",
                    Key = "C360ClaimId",
                    Title = new LocaleText
                    {
                        { "en-TT", "C360 Claim Id" }
                    },
                    Type = FieldType.Simple,
                    ValueType = FieldValueType.String
                },
                new FieldDefinition
                {
                    Id = "FieldDefinition-AccessToken",
                    Key = "AccessToken",
                    Type= FieldType.Simple,
                    ValueType= FieldValueType.String,
                },
                new FieldDefinition
                {
                    Id = "FieldDefinition-BearerToken",
                    Key = "BearerToken",
                    Type= FieldType.Simple,
                    ValueType= FieldValueType.String,
                },
                new FieldDefinition
                {
                    Id = "FieldDefinition-AuthId",
                    Key = "AuthId",
                    Type= FieldType.Simple,
                    ValueType= FieldValueType.String,
                },
                new FieldDefinition
                {
                    Id = "FieldDefinition-CustomerId",
                    Key = "CustomerId",
                    Type= FieldType.Simple,
                    ValueType= FieldValueType.String,
                },
                new FieldDefinition
                {
                    Id = "FieldDefinition-IsAgent",
                    Key = "IsAgent",
                    Type= FieldType.Simple,
                    ValueType= FieldValueType.String,
                },
                new FieldDefinition
                {
                    Id = "FieldDefinition-SubscriptionKey",
                    Key = "SubscriptionKey",
                    Type= FieldType.Simple,
                    ValueType= FieldValueType.String,
                },
                new FieldDefinition
                {
                    Id = "FieldDefinition-PolicyNo",
                    Key = "PolicyNo",
                    Title = new LocaleText
                    {
                        { "en-TT", "Insured Person's Policy Number" }
                    },
                    Type= FieldType.Simple,
                    ValueType= FieldValueType.String,
                },
                new FieldDefinition
                {
                    Id = "FieldDefinition-OtherCauseOfLoss",
                    Key = "OtherCauseOfLoss",
                    Title = new LocaleText
                    {
                        { "en-TT", "Other Cuase of Loss" }
                    },
                    Type = FieldType.Simple,
                    ValueType = FieldValueType.String
                },
                new FieldDefinition
                {
                    Id = "FieldDefinition-TypeOfLoss",
                    Key = "TypeOfLoss",
                    Title = new LocaleText
                    {
                        { "en-TT", "Type Of Loss" }
                    },
                    Type = FieldType.ObjectArray,
                    ValueType = FieldValueType.Array,
                    Subfields = new List<FieldDefinition>
                    {
                        new FieldDefinition
                        {
                            Key = "0",
                            Type = FieldType.ObjectArrayIndex,
                            Subfields = new List<FieldDefinition>
                            {
                                new FieldDefinition
                                {
                                    Id = "FieldDefinition-TypeOfLoss-Title",
                                    Key = "Title",
                                    Title = new LocaleText
                                    {
                                        { "en-TT", "Type of Loss Title" }
                                    },
                                    Type = FieldType.Simple,
                                    ValueType = FieldValueType.String
                                },
                                new FieldDefinition
                                {
                                    Id = "FieldDefinition-TypeOfLoss-Value",
                                    Key = "Value",
                                    Title = new LocaleText
                                    {
                                        { "en-TT", "Type of Loss Value" }
                                    },
                                    Type = FieldType.Simple,
                                    ValueType = FieldValueType.String
                                },
                                new FieldDefinition
                                {
                                    Id = "FieldDefinition-TypeOfLoss-Checked",
                                    Key = "Checked",
                                    Title = new LocaleText
                                    {
                                        { "en-TT", "Is Type of Loss checked" }
                                    },
                                    Type = FieldType.Simple,
                                    ValueType = FieldValueType.Boolean
                                }
                            }
                        }
                    }
                },
                new FieldDefinition
                {
                    Id = "FieldDefinition-FireAndOtherPerils-LossDescription",
                    Key = "FireAndOtherPerilsLossDescription",
                    Title = new LocaleText
                    {
                        { "en-TT", "Brief Loss Description in case of Fire and Other Perils" }
                    },
                    Type = FieldType.Simple,
                    ValueType = FieldValueType.String
                },
                new FieldDefinition
                {
                    Id = "FieldDefinition-BurglaryOrTheft-LossDescription",
                    Key = "BurglaryOrTheftLossDescription",
                    Title = new LocaleText
                    {
                        { "en-TT", "Brief Loss Description in case of Burglary or Theft" }
                    },
                    Type = FieldType.Simple,
                    ValueType = FieldValueType.String
                },
                new FieldDefinition
                {
                    Id = "FieldDefinition-ItemLossCount",
                    Key = "ItemLossCount",
                    Title = new LocaleText
                    {
                        { "en-TT", "Number of Items Lost" }
                    },
                    Type = FieldType.Simple,
                    ValueType = FieldValueType.Integer
                },
                new FieldDefinition
                {
                    Id = "FieldDefinition-VehicleRegistrationNumbers",
                    Key = "VehicleRegistrationNumbers",
                    Type = FieldType.Simple,
                    ValueType= FieldValueType.Array,
                },
                new FieldDefinition
                {
                    Id = "FieldDefinition-Locations",
                    Key = "Locations",
                    Type = FieldType.Simple,
                    ValueType = FieldValueType.Array,
                },
                new FieldDefinition
                {
                    Id = "FieldDefinition-Coverages",
                    Key = "Coverages",
                    Type = FieldType.Simple,
                    ValueType = FieldValueType.Object,
                },
                new FieldDefinition
                {
                    Id = "FieldDefinition-GuardianInsured-VehicleRegistrationNumber",
                    Key = "GuardianInsuredVehicleRegistrationNumber",
                    Title = new LocaleText
                    {
                        { "en-TT", "Vehicle Registration Number of Third Party Defendant insured by Guardian Group" }
                    },
                    Type = FieldType.Simple,
                    ValueType = FieldValueType.String,
                },
                new FieldDefinition
                {
                    Id = "FieldDefinition-Accident-OtherVehiclesInvolved",
                    Key = "OtherVehiclesInvolved",
                    Title = new LocaleText
                    {
                        { "en-TT", "Other Vehicles Involved in the Accident" }
                    },
                    Type = FieldType.Simple,
                    ValueType = FieldValueType.Integer
                },
                new FieldDefinition
                {
                    Id = "FieldDefinition-Accident-DamageToVehicleOrProperty",
                    Key = "DamageToVehicleOrProperty",
                    Title = new LocaleText
                    {
                        { "en-TT", "Was there any Damage to Person's Vehicle or Property" }
                    },
                    Type = FieldType.Simple,
                    ValueType = FieldValueType.Boolean
                },
                new FieldDefinition
                {
                    Id = "FieldDefinition-Accident-DescriptionOfDamage",
                    Key = "DescriptionOfDamage",
                    Title = new LocaleText
                    {
                        { "en-TT", "Description of Damage Occurred to the Person's Vehicle or Property" }
                    },
                    Type = FieldType.Simple,
                    ValueType = FieldValueType.String
                },
                new FieldDefinition
                {
                    Id = "FieldDefinition-Claim-Type",
                    Key = "ClaimType",
                    Title = new LocaleText
                    {
                        { "en-TT", "Depicts the Type of Ongoing Claim" }
                    },
                    Type = FieldType.Simple,
                    ValueType = FieldValueType.String,
                    IsDifferentiator = true
                }
            };
        }

        public static List<FieldDefinition> GetDueDateConversationFlowFields()
        {
            return new List<FieldDefinition> { };
        }

        public static List<FieldDefinition> CreateStaticDataSchema(string? conversationDefinitionId = null)
        {
            if (string.IsNullOrEmpty(conversationDefinitionId) || conversationDefinitionId == "ConversationFlowDefinition-1")
            {
                return GetClaimsConversationFlowFields();
            }

            return GetDueDateConversationFlowFields();
        }

        public static List<ConversationFlowDefinition> CreateStaticConversationFlowDefinitions()
        {
            return new List<ConversationFlowDefinition>
            {
                new ConversationFlowDefinition
                {
                    Id = "ConversationFlowDefinition-1",
                    TriggerType = ConversationFlowTriggerType.Intent,
                    FirstStepId = "StepDefinition-1",
                    StepDefinitions = new List<StepDefinition>
                    {
                         new StepDefinition
                         {
                            Id = "StepDefinition-1",
                            Result = new NoneResult(),
                            DataMaps = new List<StepDataMap>
                            {
                                new StepDataMap
                                {
                                    Source = new DataSource
                                    {
                                        SourceType = DataSourceType.InitialData,
                                        Key = "UserData.FirstName",
                                    },
                                    Target = new DataTarget
                                    {
                                        TargetType = DataTargetType.ConversationData,
                                        Key = "InsuredFirstName",
                                    },
                                    MapOnlyOnNotNull = true,
                                },
                                new StepDataMap
                                {
                                    Source = new DataSource
                                    {
                                        SourceType = DataSourceType.InitialData,
                                        Key = "UserData.LastName",
                                    },
                                    Target = new DataTarget
                                    {
                                        TargetType = DataTargetType.ConversationData,
                                        Key = "InsuredLastName",
                                    },
                                    MapOnlyOnNotNull = true,
                                },
                                new StepDataMap
                                {
                                    Source = new DataSource
                                    {
                                        SourceType = DataSourceType.InitialData,
                                        Key = "UserData.Phone",
                                    },
                                    Target = new DataTarget
                                    {
                                        TargetType = DataTargetType.ConversationData,
                                        Key = "InsuredContactNumbers.0.InsuredContactNumber",
                                    },
                                    MapOnlyOnNotNull = true,
                                },
                                new StepDataMap
                                {
                                    Source = new DataSource
                                    {
                                        SourceType = DataSourceType.Constant,
                                        Key = "IsInsuredContactNumberPrimary",
                                        ConstantValue = true,
                                    },
                                    Target = new DataTarget
                                    {
                                        TargetType = DataTargetType.ConversationData,
                                        Key = "InsuredContactNumbers.0.InsuredIsPrimary",
                                    },
                                    MapOnlyOnNotNull = true,
                                },
                                new StepDataMap
                                {
                                    Source = new DataSource
                                    {
                                        SourceType = DataSourceType.InitialData,
                                        Key = "UserData.Email",
                                    },
                                    Target = new DataTarget
                                    {
                                        TargetType = DataTargetType.ConversationData,
                                        Key = "InsuredEmailAddress",
                                    },
                                    MapOnlyOnNotNull = true,
                                },
                                new StepDataMap
                                {
                                    Source = new DataSource
                                    {
                                        SourceType = DataSourceType.InitialData,
                                        Key = "UserData.DateOfBirth",
                                    },
                                    Target = new DataTarget
                                    {
                                        TargetType = DataTargetType.ConversationData,
                                        Key = "InsuredDateOfBirth",
                                    },
                                    MapOnlyOnNotNull = true,
                                },
                                new StepDataMap
                                {
                                    Source = new DataSource
                                    {
                                        SourceType = DataSourceType.InitialData,
                                        Key = "UserData.Gender",
                                    },
                                    Target = new DataTarget
                                    {
                                        TargetType = DataTargetType.ConversationData,
                                        Key = "InsuredGender",
                                    },
                                    MapOnlyOnNotNull = true,
                                },
                            },
                            Type = StepType.PreInitiationStep,
                            NextStepConfiguration = new List<NextStepConfiguration>
                            {
                                new NextStepConfiguration
                                {
                                    BypassCondition = true,
                                    NextStepDefinitionId = "StepDefinition-HeadersGeneration"
                                }
                            },
                            CompletionConfiguration = new StepCompletionConfiguration
                            {
                                StatusOnIncomplete = StepExecutionStatus.NotStarted,
                                EvaluationType = ConditionEvaluationType.AllMustSatisfy,
                                Conditions = new List<StepFieldCondition>
                                {
                                    new StepFieldCondition
                                    {
                                        ComparisonType = ComparisonType.IsNotNull,
                                        ValueType = FieldValueType.String,
                                        FieldSource = new DataSource
                                        {
                                            Key = "InsuredFirstName",
                                            SourceType = DataSourceType.ConversationData,
                                        },
                                    },
                                    new StepFieldCondition
                                    {
                                        ComparisonType = ComparisonType.IsNotEqualTo,
                                        ValueToCompare = "Guest",
                                        ValueType = FieldValueType.String,
                                        FieldSource = new DataSource
                                        {
                                            Key = "InsuredFirstName",
                                            SourceType = DataSourceType.ConversationData,
                                        },
                                    },
                                },
                            },
                         },
                         new StepDefinition
                         {
                             Id = "StepDefinition-HeadersGeneration",
                             Type = StepType.PreInitiationStep,
                             Result = new NoneResult(),
                             SkipConfiguration = new StepSkipConfiguration
                             {
                                 EvaluationType = ConditionEvaluationType.AnyOneCanSatisfy,
                                 Conditions = new List<StepFieldCondition>
                                 {
                                     new StepFieldCondition
                                     {
                                         ComparisonType = ComparisonType.IsNull,
                                         FieldSource = new DataSource
                                         {
                                             Key = "UserData.AccessToken",
                                             SourceType = DataSourceType.InitialData,
                                         },
                                     },
                                 },
                             },
                             Action = new TemplateGenerationAction
                             {
                                 Configuration = new TemplateGenerationActionConfiguration
                                 {
                                     // TODO: Almost all of these maps are not required and initial data can be used directly.
                                     Template = @"
                                     {
                                         'AccessToken': '{{AccessToken}}',
                                         'BearerToken': 'Bearer {{AccessToken}}',
                                         'CustomerId': '{{CustomerId}}',
                                         'AuthId': '{{AuthId}}',
                                         'SubscriptionKey': '{{SubscriptionKey}}',
                                         'IsAgent': '{{IsAgent}}'
                                     }",
                                     ShouldGenerateObject = true,
                                     DataSources = new List<TemplateDataSource>
                                     {
                                         new TemplateDataSource
                                         {
                                             TemplateKey = "AccessToken",
                                             IsKeySameAsSourceKey = false,
                                             DataSource = new DataSource
                                             {
                                                 SourceType = DataSourceType.InitialData,
                                                 Key = "UserData.AccessToken",
                                                 DataType = DataSourceDataType.Value,
                                             },
                                         },
                                         new TemplateDataSource
                                         {
                                             TemplateKey = "IsAgent",
                                             IsKeySameAsSourceKey = false,
                                             DataSource = new DataSource
                                             {
                                                 SourceType = DataSourceType.InitialData,
                                                 Key = "UserData.IsAgentString",
                                                 DataType = DataSourceDataType.Value,
                                             },
                                         },
                                         new TemplateDataSource
                                         {
                                             TemplateKey = "CustomerId",
                                             IsKeySameAsSourceKey = false,
                                             DataSource = new DataSource
                                             {
                                                 SourceType = DataSourceType.InitialData,
                                                 Key = "UserData.CustomerId",
                                                 DataType = DataSourceDataType.Value,
                                             },
                                         },
                                         new TemplateDataSource
                                         {
                                             TemplateKey = "AuthId",
                                             IsKeySameAsSourceKey = false,
                                             DataSource = new DataSource
                                             {
                                                 SourceType = DataSourceType.InitialData,
                                                 Key = "UserData.AuthId",
                                                 DataType = DataSourceDataType.Value,
                                             },
                                         },
                                         new TemplateDataSource
                                         {
                                             IsKeySameAsSourceKey = true,
                                             DataSource = new DataSource
                                             {
                                                 SourceType = DataSourceType.InitialData,
                                                 Key = "SubscriptionKey",
                                                 DataType = DataSourceDataType.Value,
                                             },
                                         },
                                     },
                                 },
                             },
                             DataMaps = new List<StepDataMap>
                             {
                                 new StepDataMap
                                 {
                                     Source = new DataSource
                                     {
                                         Key = "AccessToken",
                                         SourceType = DataSourceType.StepActionResult,
                                         DataType = DataSourceDataType.Value,
                                     },
                                     Target = new DataTarget
                                     {
                                         Key = "AccessToken",
                                         TargetType = DataTargetType.ConversationData,
                                     },
                                     MapOnlyOnNotNull = true,
                                 },
                                 new StepDataMap
                                 {
                                     Source = new DataSource
                                     {
                                         Key = "BearerToken",
                                         SourceType = DataSourceType.StepActionResult,
                                         DataType = DataSourceDataType.Value,
                                     },
                                     Target = new DataTarget
                                     {
                                         Key = "BearerToken",
                                         TargetType = DataTargetType.ConversationData,
                                     },
                                     MapOnlyOnNotNull = true,
                                 },
                                 new StepDataMap
                                 {
                                     Source = new DataSource
                                     {
                                         Key = "CustomerId",
                                         SourceType = DataSourceType.StepActionResult,
                                         DataType = DataSourceDataType.Value,
                                     },
                                     Target = new DataTarget
                                     {
                                         Key = "CustomerId",
                                         TargetType = DataTargetType.ConversationData,
                                     },
                                     MapOnlyOnNotNull = true,
                                 },
                                 new StepDataMap
                                 {
                                     Source = new DataSource
                                     {
                                         Key = "AuthId",
                                         SourceType = DataSourceType.StepActionResult,
                                         DataType = DataSourceDataType.Value,
                                     },
                                     Target = new DataTarget
                                     {
                                         Key = "AuthId",
                                         TargetType = DataTargetType.ConversationData,
                                     },
                                     MapOnlyOnNotNull = true,
                                 },
                                 new StepDataMap
                                 {
                                     Source = new DataSource
                                     {
                                         Key = "IsAgent",
                                         SourceType = DataSourceType.StepActionResult,
                                         DataType = DataSourceDataType.Value,
                                     },
                                     Target = new DataTarget
                                     {
                                         Key = "IsAgent",
                                         TargetType = DataTargetType.ConversationData,
                                     },
                                     MapOnlyOnNotNull = true,
                                 },
                                 new StepDataMap
                                 {
                                     Source = new DataSource
                                     {
                                         Key = "SubscriptionKey",
                                         SourceType = DataSourceType.StepActionResult,
                                         DataType = DataSourceDataType.Value,
                                     },
                                     Target = new DataTarget
                                     {
                                         Key = "SubscriptionKey",
                                         TargetType = DataTargetType.ConversationData,
                                     },
                                     MapOnlyOnNotNull = true,
                                 },
                             },
                             NextStepConfiguration = new List<NextStepConfiguration>
                             {
                                 new NextStepConfiguration
                                 {
                                     NextStepDefinitionId = "StepDefinition-Urls-Init",
                                     BypassCondition = true,
                                 },
                             },
                             CompletionConfiguration = new StepCompletionConfiguration
                             {
                                 StatusOnIncomplete = StepExecutionStatus.NotStarted,
                                 EvaluationType = ConditionEvaluationType.AllMustSatisfy,
                                 Conditions = new List<StepFieldCondition>
                                 {
                                     new StepFieldCondition
                                     {
                                         ComparisonType = ComparisonType.IsNotNull,
                                         ValueType = FieldValueType.String,
                                         FieldSource = new DataSource
                                         {
                                             Key = "AccessToken",
                                             SourceType = DataSourceType.ConversationData,
                                         },
                                     },
                                     new StepFieldCondition
                                     {
                                         ComparisonType = ComparisonType.IsNotEqualTo,
                                         ValueToCompare = "",
                                         ValueType = FieldValueType.String,
                                         FieldSource = new DataSource
                                         {
                                             Key = "AccessToken",
                                             SourceType = DataSourceType.ConversationData,
                                         },
                                     },
                                 },
                             },
                         },
                         new StepDefinition
                         {
                             Id = "StepDefinition-Urls-Init",
                             Type = StepType.PreInitiationStep,
                             Result = new NoneResult(),
                             Action = new TemplateGenerationAction
                             {
                                 Configuration = new TemplateGenerationActionConfiguration
                                 {
                                     Template = @"
                                     {
                                         'WebstarPolicyRisksUrl': '{{BaseUrl}}/webstar/getPolicyRisks',
                                         'OcrApiUrl': '{{AuxServicesUrl}}ocr/license/by-url',
                                         'BlobStorageConnectionString': '{{BlobStorageConnectionString}}',
                                         'BlobAccessTimeInDays': {{BlobAccessTimeInDays}}
                                     }",
                                     ShouldGenerateObject = true,
                                     DataSources = new List<TemplateDataSource>
                                     {
                                         new TemplateDataSource
                                         {
                                             DataSource = new DataSource
                                             {
                                                 Key = "BaseUrl",
                                                 SourceType = DataSourceType.InitialData,
                                             },
                                         },
                                         new TemplateDataSource
                                         {
                                             DataSource = new DataSource
                                             {
                                                 Key = "AuxServicesUrl",
                                                 SourceType = DataSourceType.InitialData,
                                             },
                                         },
                                         new TemplateDataSource
                                         {
                                             DataSource = new DataSource
                                             {
                                                 Key = "BlobStorageConnectionString",
                                                 SourceType = DataSourceType.InitialData,
                                             },
                                         },
                                         new TemplateDataSource
                                         {
                                             DataSource = new DataSource
                                             {
                                                 Key = "BlobAccessTimeInDays",
                                                 SourceType = DataSourceType.InitialData,
                                             },
                                         },
                                     },
                                 },
                             },
                             NextStepConfiguration = new List<NextStepConfiguration>
                             {
                                 new NextStepConfiguration
                                 {
                                     NextStepDefinitionId = "StepDefinition-1.1",
                                     BypassCondition = true,
                                 },
                             },
                         },
                         new StepDefinition
                         {
                             Id = "StepDefinition-1.1",
                             Type = StepType.SequentialStep,
                             Result = new NoneResult(),
                             SkipConfiguration = new StepSkipConfiguration
                             {
                                 EvaluationType = ConditionEvaluationType.AnyOneCanSatisfy,
                                 Conditions = new List<StepFieldCondition>
                                 {
                                     new StepFieldCondition
                                     {
                                         ComparisonType = ComparisonType.IsNotNull,
                                         FieldSource = new DataSource
                                         {
                                             SourceType = DataSourceType.ConversationData,
                                             Key = "ClaimType",
                                         },
                                         ValueType = FieldValueType.String,
                                     },
                                 },
                             },
                             DataMaps = new List<StepDataMap>
                             {
                                 new StepDataMap
                                  {
                                      Source = new DataSource
                                      {
                                          SourceType = DataSourceType.Constant,
                                          ConstantValue = "Claim Menu"
                                      },
                                      Target = new DataTarget
                                      {
                                          TargetType = DataTargetType.ConversationData,
                                          Key = "ClaimType"
                                      }
                                  },
                             },
                             NextStepConfiguration = new List<NextStepConfiguration>
                             {
                                 new NextStepConfiguration
                                 {
                                     NextStepDefinitionId = "StepDefinition-Claim-Menu",
                                     BypassCondition = true,
                                 },
                             },
                         },
                         new StepDefinition
                         {
                            Id = "StepDefinition-Claim-Menu",
                            Result = new ButtonMenuResult
                            {
                                Reply = new Reply
                                {
                                    Id = "Reply-1",
                                    ConversationFlowDefinitionId = "ConversationFlowDefinition-1",
                                    StepDefinitionId = "StepDefinition-1.1",
                                    Text = new LocaleText
                                    {
                                        { "en-TT", "What type of claim would you like to submit?" },
                                    },
                                },
                                // There will be one branch of workflow associated with each of these claims.
                                Buttons = new List<Button>
                                {
                                    new Button
                                    {
                                        Value = "MotorClaim",
                                        Title = new LocaleText
                                        {
                                            { "en-TT", "Motor Claim" }
                                        }
                                    },
                                    new Button
                                    {
                                        Value = "HomeClaim",
                                        Title = new LocaleText
                                        {
                                            { "en-TT", "Home Claim" }
                                        }
                                    },
                                }
                            },
                            Type = StepType.InitiationStep,
                            DataMaps = new List<StepDataMap>
                            {
                                new StepDataMap
                                 {
                                     Source = new DataSource
                                     {
                                         SourceType = DataSourceType.Constant,
                                         ConstantValue = "Claim Menu"
                                     },
                                     Target = new DataTarget
                                     {
                                         TargetType = DataTargetType.ConversationData,
                                         Key = "ClaimType"
                                     }
                                 },
                            },
                            NextStepConfiguration = new List<NextStepConfiguration>
                            {
                                new NextStepConfiguration
                                {
                                    NextStepDefinitionId = "StepDefinition-1.2",
                                    Condition = new StepFieldCondition
                                    {
                                        ComparisonType = ComparisonType.IsEqualTo,
                                        FieldSource = new DataSource
                                        {
                                            Key = "UserInput",
                                            PreviousStepDefinitionId = "StepDefinition-1.1", // This value is optional when the SourceType is set to StepDataSourceType.StepInput. It will always refere to the current step.
                                            SourceType = DataSourceType.StepInput,
                                        },
                                        ValueToCompare = "MotorClaim", // TODO: Implement the entire claims process, of all kinds of claims, as a single workflow.
                                        ValueType = FieldValueType.String,
                                    }
                                },
                                new NextStepConfiguration
                                {
                                    NextStepDefinitionId = "StepDefinition-HomeClaim-TypeMapping",
                                    Condition = new StepFieldCondition
                                    {
                                        ComparisonType = ComparisonType.IsEqualTo,
                                        FieldSource = new DataSource
                                        {
                                            Key = "UserInput",
                                            PreviousStepDefinitionId = "StepDefinition-1.1",
                                            SourceType = DataSourceType.StepInput,
                                        },
                                        ValueToCompare = "HomeClaim",
                                        ValueType = FieldValueType.String,
                                    }
                                }
                            }
                         },
                         new StepDefinition
                         {
                             Id = "StepDefinition-1.2",
                             Result = new NoneResult(),
                             DataMaps = new List<StepDataMap>
                             {
                                 new StepDataMap
                                 {
                                     Source = new DataSource
                                     {
                                         SourceType = DataSourceType.Constant,
                                         ConstantValue = "motor",
                                     },
                                     Target = new DataTarget
                                     {
                                         TargetType = DataTargetType.ConversationData,
                                         Key = "Type"
                                     },
                                 },
                                 new StepDataMap
                                 {
                                     Source = new DataSource
                                     {
                                         SourceType = DataSourceType.Constant,
                                         ConstantValue = "Motor Claim Menu"
                                     },
                                     Target = new DataTarget
                                     {
                                         TargetType = DataTargetType.ConversationData,
                                         Key = "ClaimType"
                                     }
                                 },
                             },
                             Type = StepType.SequentialStep,
                             NextStepConfiguration = new List<NextStepConfiguration>
                             {
                                 new NextStepConfiguration
                                 {
                                     BypassCondition = true,
                                     NextStepDefinitionId = "StepDefinition-2"
                                 }
                             }
                         },
                         new StepDefinition
                         {
                            Id = "StepDefinition-2",
                            Result = new ButtonMenuResult
                            {
                                Reply = new Reply
                                {
                                    Id = "Reply-2",
                                    ConversationFlowDefinitionId = "ConversationFlowDefinition-1",
                                    StepDefinitionId = "StepDefinition-2",
                                    Text = new LocaleText
                                    {
                                        { "en-TT", "What type of Motor Claim would you like to submit?" },
                                    },
                                },
                                // There will be one branch of workflow associated with each of these claims.
                                Buttons = new List<Button>
                                {
                                    new Button
                                    {
                                        Value = "MotorAccidentClaim",
                                        Title = new LocaleText
                                        {
                                            { "en-TT", "Motor Accident Claim (Collision)" }
                                        }
                                    },
                                    new Button
                                    {
                                        Value = "OtherMotorDamageClaim",
                                        Title = new LocaleText
                                        {
                                            { "en-TT", "Other Motor Damage Claim" }
                                        }
                                    },
                                    new Button
                                    {
                                        Value = "WindshieldDamageClaim",
                                        Title = new LocaleText
                                        {
                                            { "en-TT", "Windshield Damage Claim" }
                                        }
                                    },
                                    new Button
                                    {
                                        Value = "ThirdPartyClaim",
                                        Title = new LocaleText
                                        {
                                            { "en-TT", "Third Party Claim" }
                                        }
                                    },
                                }
                            },
                            Type = StepType.SequentialStep,
                            NextStepConfiguration = new List<NextStepConfiguration>
                            {
                                new NextStepConfiguration
                                {
                                    NextStepDefinitionId = "StepDefinition-2.1",
                                    Condition = new StepFieldCondition
                                    {
                                        ComparisonType = ComparisonType.IsEqualTo,
                                        FieldSource = new DataSource
                                        {
                                            // NOTE: This is a predefined and fixed key that holds the value of the user's selection in case of a button step within the step's input data.
                                            // TODO: Implement this in the step execution logic.
                                            Key = "UserInput",
                                            PreviousStepDefinitionId = "StepDefinition-2", // This value is optional when the SourceType is set to StepDataSourceType.StepInput. It will always refere to the current step.
                                            SourceType = DataSourceType.StepInput,
                                        },
                                        ValueToCompare = "MotorAccidentClaim", // TODO: Implement the entire claims process, of all kinds of claims, as a single workflow.
                                        ValueType = FieldValueType.String,
                                    }
                                },
                                new NextStepConfiguration
                                {
                                    NextStepDefinitionId = "StepDefinition-Windscreen-SubTypeDefinition",
                                    Condition = new StepFieldCondition
                                    {
                                        ComparisonType = ComparisonType.IsEqualTo,
                                        FieldSource = new DataSource
                                        {
                                            Key = "UserInput",
                                            PreviousStepDefinitionId = "StepDefinition-2",
                                            SourceType = DataSourceType.StepInput,
                                        },
                                        ValueToCompare = "WindshieldDamageClaim",
                                        ValueType = FieldValueType.String,
                                    }
                                },
                                new NextStepConfiguration
                                {
                                    NextStepDefinitionId = "StepDefinition-2.1",
                                    Condition = new StepFieldCondition
                                    {
                                        ComparisonType = ComparisonType.IsEqualTo,
                                        FieldSource = new DataSource
                                        {
                                            Key = "UserInput",
                                            PreviousStepDefinitionId = "StepDefinition-2",
                                            SourceType = DataSourceType.StepInput,
                                        },
                                        ValueToCompare = "OtherMotorDamageClaim",
                                        ValueType = FieldValueType.String,
                                    }
                                },
                                new NextStepConfiguration
                                {
                                    NextStepDefinitionId = "StepDefinition-ThirdParty-SubTypeMapping",
                                    Condition = new StepFieldCondition
                                    {
                                        ComparisonType = ComparisonType.IsEqualTo,
                                        FieldSource = new DataSource
                                        {
                                            Key = "UserInput",
                                            PreviousStepDefinitionId = "StepDefinition-2",
                                            SourceType = DataSourceType.StepInput,
                                        },
                                        ValueToCompare = "ThirdPartyClaim",
                                        ValueType = FieldValueType.String,
                                    }
                                },
                            }
                         },
                         new StepDefinition
                         {
                             Id = "StepDefinition-2.1",
                             Result = new LoginResult(),
                             Type = StepType.SequentialStep,
                             SkipConfiguration = new StepSkipConfiguration
                             {
                                 EvaluationType = ConditionEvaluationType.AnyOneCanSatisfy,
                                 Conditions = new List<StepFieldCondition>
                                 {
                                     new StepFieldCondition
                                     {
                                         ComparisonType = ComparisonType.IsNotNull,
                                         FieldSource = new DataSource
                                         {
                                             Key = "AccessToken",
                                             SourceType = DataSourceType.ConversationData,
                                         },
                                         ValueType = FieldValueType.String
                                     }
                                 }
                             },
                             NextStepConfiguration = new List<NextStepConfiguration>
                             {
                                new NextStepConfiguration
                                {
                                    NextStepDefinitionId = "StepDefinition-MotorAccident-SubType-Mapping",
                                    Condition = new StepFieldCondition
                                    {
                                        ComparisonType = ComparisonType.IsNotNull,
                                        FieldSource = new DataSource
                                        {
                                            Key = "AccessToken",
                                            SourceType = DataSourceType.ConversationData,
                                        },
                                        ValueType = FieldValueType.String,
                                    },
                                },
                                new NextStepConfiguration
                                {
                                    NextStepDefinitionId = "StepDefinition-2.1",
                                    Condition = new StepFieldCondition
                                    {
                                        ComparisonType = ComparisonType.IsNull,
                                        FieldSource = new DataSource
                                        {
                                            Key = "AccessToken",
                                            SourceType = DataSourceType.ConversationData,
                                        },
                                        ValueType = FieldValueType.String,
                                    },
                                },
                             }
                         },
                         new StepDefinition
                         {
                             Id = "StepDefinition-MotorAccident-SubType-Mapping",
                             Result = new NoneResult(),
                             DataMaps = new List<StepDataMap>
                             {
                                 new StepDataMap
                                 {
                                     Source = new DataSource
                                     {
                                         SourceType = DataSourceType.Constant,
                                         ConstantValue = "Motor Accident",
                                     },
                                     Target = new DataTarget
                                     {
                                         TargetType = DataTargetType.ConversationData,
                                         Key = "SubType"
                                     }
                                 },
                                 new StepDataMap
                                 {
                                     Source = new DataSource
                                     {
                                         SourceType = DataSourceType.Constant,
                                         ConstantValue = "Motor Accident Claim"
                                     },
                                     Target = new DataTarget
                                     {
                                         TargetType = DataTargetType.ConversationData,
                                         Key = "ClaimType"
                                     }
                                 },
                                 new StepDataMap
                                 {
                                     Source = new DataSource
                                     {
                                         SourceType = DataSourceType.Constant,
                                         ConstantValue = "motor",
                                     },
                                     Target = new DataTarget
                                     {
                                         TargetType = DataTargetType.ConversationData,
                                         Key = "Type"
                                     }
                                 },
                             },
                             Type = StepType.SequentialStep,
                             NextStepConfiguration = new List<NextStepConfiguration>
                             {
                                new NextStepConfiguration
                                {
                                    BypassCondition = true,
                                    NextStepDefinitionId = "StepDefinition-MotorAccident-CauseOfLossSelect",
                                }
                             }
                         },
                         new StepDefinition
                         {
                            Id = "StepDefinition-MotorAccident-IsTheDriver",
                            Result = new BooleanResult
                            {
                                Reply = new Reply
                                {
                                    Id = "Reply-3",
                                    ConversationFlowDefinitionId = "ConversationFlowDefinition-1",
                                    StepDefinitionId = "StepDefinition-MotorAccident-IsTheDriver",
                                    Text = new LocaleText
                                    {
                                        { "en-TT", "Were you the driver of the car?" },
                                    },
                                }
                            },
                            DataMaps = new List<StepDataMap>
                            {
                                new StepDataMap
                                {
                                    Source = new DataSource
                                    {
                                        SourceType = DataSourceType.StepInput,
                                        Key = "UserInput",
                                    },
                                    Target = new DataTarget
                                    {
                                        TargetType = DataTargetType.ConversationData,
                                        Key = "IsTheInsured",
                                    }
                                }
                            },
                            Type = StepType.SequentialStep,
                            SkipConfiguration = new StepSkipConfiguration
                            {
                                EvaluationType = ConditionEvaluationType.AnyOneCanSatisfy,
                                Conditions = new List<StepFieldCondition>
                                {
                                    new StepFieldCondition
                                    {
                                        ComparisonType = ComparisonType.IsNotNull,
                                        FieldSource = new DataSource
                                        {
                                            Key = "IsTheInsured",
                                            SourceType = DataSourceType.ConversationData,
                                        },
                                    },
                                    new StepFieldCondition
                                    {
                                        ComparisonType = ComparisonType.IsNotNull,
                                        FieldSource = new DataSource
                                        {
                                            Key = "RelationshipToInsured",
                                            SourceType = DataSourceType.ConversationData,
                                        },
                                    }
                                }
                            },
                            NextStepConfiguration = new List<NextStepConfiguration>
                            {
                                new NextStepConfiguration
                                {
                                    NextStepDefinitionId = "StepDefinition-4.1",
                                    Condition = new StepFieldCondition
                                    {
                                        ComparisonType = ComparisonType.IsNotNull,
                                        FieldSource = new DataSource
                                        {
                                            Key = "RelationshipToInsured",
                                            SourceType = DataSourceType.ConversationData,
                                        },
                                        ValueType = FieldValueType.String,
                                    }
                                },
                                new NextStepConfiguration
                                {
                                    NextStepDefinitionId = "StepDefinition-MotorAccident-IsInsured-DataPopulate",
                                    Condition = new StepFieldCondition
                                    {
                                        ComparisonType = ComparisonType.IsTrue,
                                        FieldSource = new DataSource
                                        {
                                            Key = "IsTheInsured",
                                            SourceType = DataSourceType.ConversationData,
                                        },
                                        ValueType = FieldValueType.Boolean,
                                    }
                                },
                                new NextStepConfiguration
                                {
                                    NextStepDefinitionId = "StepDefinition-4.1",
                                    Condition = new StepFieldCondition
                                    {
                                        ComparisonType = ComparisonType.IsFalse,
                                        FieldSource = new DataSource
                                        {
                                            Key = "IsTheInsured",
                                            SourceType = DataSourceType.ConversationData,
                                        },
                                        ValueType = FieldValueType.Boolean,
                                    }
                                }
                            }
                         },
                        new StepDefinition
                        {
                            Id = "StepDefinition-MotorAccident-IsInsured-DataPopulate",
                            Type = StepType.SequentialStep,
                            Result = new NoneResult(),
                            DataMaps = new List<StepDataMap>
                            {
                                new StepDataMap
                                {
                                    Source = new DataSource
                                    {
                                        SourceType = DataSourceType.ConversationData,
                                        Key = "InsuredEmailAddress",
                                    },
                                    Target = new DataTarget
                                    {
                                        TargetType = DataTargetType.ConversationData,
                                        Key = "DriverEmailAddress",
                                    }
                                },
                                new StepDataMap
                                {
                                    Source = new DataSource
                                    {
                                        SourceType = DataSourceType.ConversationData,
                                        Key = "InsuredContactNumbers.0.InsuredContactNumber",
                                    },
                                    Target = new DataTarget
                                    {
                                        TargetType = DataTargetType.ConversationData,
                                        Key = "DriverContactNumbers.0.ContactNumber",
                                    }
                                },
                                // new StepDataMap
                                //{
                                //    Source = new DataSource
                                //    {
                                //        SourceType = DataSourceType.ConversationData,
                                //        Key = "InsuredFirstName",
                                //    },
                                //    Target = new DataTarget
                                //    {
                                //        TargetType = DataTargetType.ConversationData,
                                //        Key = "DriverFirstName",
                                //    }
                                //},
                                // new StepDataMap
                                //{
                                //    Source = new DataSource
                                //    {
                                //        SourceType = DataSourceType.ConversationData,
                                //        Key = "InsuredLastName",
                                //    },
                                //    Target = new DataTarget
                                //    {
                                //        TargetType = DataTargetType.ConversationData,
                                //        Key = "DriverLastName",
                                //    }
                                //},
                                //new StepDataMap
                                //{
                                //    Source = new DataSource
                                //    {
                                //        SourceType = DataSourceType.ConversationData,
                                //        Key = "InsuredGender",
                                //    },
                                //    Target = new DataTarget
                                //    {
                                //        TargetType = DataTargetType.ConversationData,
                                //        Key = "DriverSex",
                                //    },
                                //},
                                //new StepDataMap
                                //{
                                //    Source = new DataSource
                                //    {
                                //        SourceType = DataSourceType.ConversationData,
                                //        Key = "InsuredDateOfBirth",
                                //    },
                                //    Target = new DataTarget
                                //    {
                                //        TargetType = DataTargetType.ConversationData,
                                //        Key = "DriverDateOfBirth",
                                //    },
                                //},
                            },
                            NextStepConfiguration = new List<NextStepConfiguration>
                            {
                                new NextStepConfiguration
                                {
                                    NextStepDefinitionId = "StepDefinition-4",
                                    BypassCondition = true,
                                }
                            },
                        },
                        #region comment
                        //new StepDefinition
                        //{
                        //    Id = "StepDefinition-3.1",
                        //    Result = new NoneResult(),
                        //    DataMaps = new List<StepDataMap>
                        //    {
                        //        new StepDataMap
                        //        {
                        //            Source = new DataSource
                        //            {
                        //                SourceType = DataSourceType.Constant,
                        //                Key = "IsTheInsured",
                        //                ConstantValue = true,
                        //            },
                        //            Target = new DataTarget
                        //            {
                        //                TargetType = DataTargetType.ConversationData,
                        //                Key = "IsTheInsured"
                        //            }
                        //        }
                        //    },
                        //    Type = StepType.SequentialStep,
                        //    NextStepConfiguration = new List<NextStepConfiguration>
                        //    {
                        //        new NextStepConfiguration
                        //        {
                        //            BypassCondition = true,
                        //            NextStepDefinitionId = "StepDefinition-4"
                        //        }
                        //    }
                        //},
                        //new StepDefinition
                        //{
                        //    Id = "StepDefinition-3.2",
                        //    Result = new NoneResult(),
                        //    DataMaps = new List<StepDataMap>
                        //    {
                        //       new StepDataMap
                        //       {
                        //           Source = new DataSource
                        //           {
                        //               SourceType = DataSourceType.ConversationData,
                        //               Key = "InsuredFirstName",
                        //           },
                        //           Target = new DataTarget
                        //           {
                        //               TargetType = DataTargetType.ConversationData,
                        //               Key = "DriverFirstName",
                        //           }
                        //       },
                        //       new StepDataMap
                        //       {
                        //           Source = new DataSource
                        //           {
                        //               SourceType = DataSourceType.ConversationData,
                        //               Key = "InsuredLastName",
                        //           },
                        //           Target = new DataTarget
                        //           {
                        //               TargetType = DataTargetType.ConversationData,
                        //               Key = "DriverLastName",
                        //           }
                        //       },
                        //       new StepDataMap
                        //       {
                        //           Source = new DataSource
                        //           {
                        //               SourceType = DataSourceType.ConversationData,
                        //               Key = "InsuredContactNumbers.0.InsuredContactNumber",
                        //           },
                        //           Target = new DataTarget
                        //           {
                        //               TargetType = DataTargetType.ConversationData,
                        //               Key = "DriverContactNumbers.0.ContactNumber",
                        //           }
                        //       },
                        //       new StepDataMap
                        //       {
                        //           Source = new DataSource
                        //           {
                        //               SourceType = DataSourceType.ConversationData,
                        //               Key = "InsuredContactNumbers.0.InsuredIsPrimary",
                        //           },
                        //           Target = new DataTarget
                        //           {
                        //               TargetType = DataTargetType.ConversationData,
                        //               Key = "DriverContactNumbers.0.IsPrimary",
                        //           }
                        //       },
                        //       new StepDataMap
                        //       {
                        //           Source = new DataSource
                        //           {
                        //               SourceType = DataSourceType.ConversationData,
                        //               Key = "InsuredEmailAddress",
                        //           },
                        //           Target = new DataTarget
                        //           {
                        //               TargetType = DataTargetType.ConversationData,
                        //               Key = "DriverEmailAddress",
                        //           }
                        //       },
                        //       new StepDataMap
                        //       {
                        //           Source = new DataSource
                        //           {
                        //               SourceType = DataSourceType.ConversationData,
                        //               Key = "InsuredDateOfBirth",
                        //           },
                        //           Target = new DataTarget
                        //           {
                        //               TargetType = DataTargetType.ConversationData,
                        //               Key = "DriverDateOfBirth",
                        //           }
                        //       },
                        //       new StepDataMap
                        //       {
                        //           Source = new DataSource
                        //           {
                        //               SourceType = DataSourceType.ConversationData,
                        //               Key = "InsuredGender",
                        //           },
                        //           Target = new DataTarget
                        //           {
                        //               TargetType = DataTargetType.ConversationData,
                        //               Key = "DriverSex",
                        //           }
                        //       },
                        //    },
                        //    Type = StepType.SequentialStep,
                        //    NextStepConfiguration = new List<NextStepConfiguration>
                        //    {
                        //        new NextStepConfiguration
                        //        {
                        //            BypassCondition = true,
                        //            NextStepDefinitionId = "StepDefinition-4"
                        //        }
                        //    }
                        //},
    #endregion
                        new StepDefinition
                         {
                            Id = "StepDefinition-4",
                            Result = new FileUploadResult
                            {
                                Reply = new Reply
                                {
                                    Id = "Reply-4",
                                    ConversationFlowDefinitionId = "ConversationFlowDefinition-1",
                                    StepDefinitionId = "StepDefinition-4",
                                    Text = new LocaleText
                                    {
                                        { "en-TT", "Please upload your Driver's Permit." },
                                    },
                                }
                            },
                            DataMaps = new List<StepDataMap>
                            {
                                new StepDataMap
                                {
                                    Source = new DataSource
                                    {
                                        SourceType = DataSourceType.StepActionResult,
                                        Key = "permitNumber",
                                    },
                                    Target = new DataTarget
                                    {
                                        TargetType = DataTargetType.ConversationData,
                                        Key = "DriverPermitNumber",
                                    }
                                },
                                new StepDataMap
                                {
                                    Source = new DataSource
                                    {
                                        SourceType = DataSourceType.StepActionResult,
                                        Key = "class",
                                    },
                                    Target = new DataTarget
                                    {
                                        TargetType = DataTargetType.ConversationData,
                                        Key = "AllowedVehicleClass",
                                    }
                                },
                                 new StepDataMap
                                {
                                    Source = new DataSource
                                    {
                                        SourceType = DataSourceType.StepActionResult,
                                        Key = "issueDate",
                                    },
                                    Target = new DataTarget
                                    {
                                        TargetType = DataTargetType.ConversationData,
                                        Key = "DateOfFirstIssue",
                                    }
                                },
                                new StepDataMap
                                {
                                    Source = new DataSource
                                    {
                                        SourceType = DataSourceType.StepActionResult,
                                        Key = "dateOfPayment",
                                    },
                                    Target = new DataTarget
                                    {
                                        TargetType = DataTargetType.ConversationData,
                                        Key = "DateOfRenewal",
                                    }
                                },
                                new StepDataMap
                                {
                                    Source = new DataSource
                                    {
                                        SourceType = DataSourceType.StepActionResult,
                                        Key = "expiryDate",
                                    },
                                    Target = new DataTarget
                                    {
                                        TargetType = DataTargetType.ConversationData,
                                        Key = "DateOfExpiry",
                                    }
                                },
                                new StepDataMap
                                {
                                    Source = new DataSource
                                    {
                                        SourceType = DataSourceType.StepActionResult,
                                        Key = "permitNumberSuffix",
                                    },
                                    Target = new DataTarget
                                    {
                                        TargetType = DataTargetType.ConversationData,
                                        Key = "DriverPermitNumberSuffix",
                                    }
                                },
                                 new StepDataMap
                                {
                                    Source = new DataSource
                                    {
                                        SourceType = DataSourceType.StepActionResult,
                                        Key = "firstName",
                                    },
                                    Target = new DataTarget
                                    {
                                        TargetType = DataTargetType.ConversationData,
                                        Key = "DriverFirstName",
                                    }
                                },
                                 new StepDataMap
                                {
                                    Source = new DataSource
                                    {
                                        SourceType = DataSourceType.StepActionResult,
                                        Key = "lastName",
                                    },
                                    Target = new DataTarget
                                    {
                                        TargetType = DataTargetType.ConversationData,
                                        Key = "DriverLastName",
                                    }
                                },
                                new StepDataMap
                                {
                                    Source = new DataSource
                                    {
                                        SourceType = DataSourceType.StepActionResult,
                                        Key = "sex",
                                    },
                                    Target = new DataTarget
                                    {
                                        TargetType = DataTargetType.ConversationData,
                                        Key = "DriverSex",
                                    },
                                },
                                new StepDataMap
                                {
                                    Source = new DataSource
                                    {
                                        SourceType = DataSourceType.StepActionResult,
                                        Key = "dateOfBirth",
                                    },
                                    Target = new DataTarget
                                    {
                                        TargetType = DataTargetType.ConversationData,
                                        Key = "DriverDateOfBirth",
                                    },
                                },
                            },
                            Action = new ApiRequestAction
                            {
                                Status = StepActionStatus.NotStarted,
                                Configuration = new ApiRequestActionConfiguration
                                {
                                    Request = new Request
                                    {
                                        Headers = new Dictionary<string, string>
                                        {
                                            { "Content-Type", "application/json" },
                                        }
                                    },
                                    EntityMaps = new List<ApiRequestActionEntityMap>
                                    {
                                        new ApiRequestActionEntityMap
                                        {
                                            Source = new DataSource
                                            {
                                                SourceType = DataSourceType.PreviousStepActionResult,
                                                PreviousStepDefinitionId = "StepDefinition-Urls-Init",
                                                Key = "OcrApiUrl",
                                            },
                                            Target = new ApiRequestActionTargetEntity
                                            {
                                                Type = ApiRequestActionTargetEntityType.Url,
                                            },
                                        },
                                        new ApiRequestActionEntityMap
                                        {
                                            Source = new DataSource
                                            {
                                                SourceType = DataSourceType.StepInput,
                                                Key = "[0].ContentUrl",
                                            },
                                            Target = new ApiRequestActionTargetEntity
                                            {
                                                Key = "licenseUrl",
                                                Type = ApiRequestActionTargetEntityType.Params,
                                            }
                                        }
                                    },
                                }
                            },
                            Type = StepType.SequentialStep,
                            SkipConfiguration = new StepSkipConfiguration
                            {
                                EvaluationType = ConditionEvaluationType.AnyOneCanSatisfy,
                                Conditions = new List<StepFieldCondition>
                                {
                                    new StepFieldCondition
                                    {
                                        ComparisonType = ComparisonType.IsEqualTo,
                                        ValueToCompare = "Skip",
                                        ValueType = FieldValueType.String,
                                        FieldSource = new DataSource
                                        {
                                            SourceType = DataSourceType.StepInput,
                                        }
                                    },
                                    new StepFieldCondition
                                    {
                                        ComparisonType = ComparisonType.IsNotNull,
                                        FieldSource = new DataSource
                                        {
                                            Key = "DriverPermitNumber",
                                            SourceType = DataSourceType.ConversationData,
                                        },
                                    },
                                    new StepFieldCondition
                                    {
                                        ComparisonType = ComparisonType.IsNotNull,
                                        FieldSource = new DataSource
                                        {
                                            Key = "AllowedVehicleClass",
                                            SourceType = DataSourceType.ConversationData,
                                        },
                                    },
                                    new StepFieldCondition
                                    {
                                        ComparisonType = ComparisonType.IsNotNull,
                                        FieldSource = new DataSource
                                        {
                                            Key = "DateOfFirstIssue",
                                            SourceType = DataSourceType.ConversationData,
                                        },
                                    },
                                    new StepFieldCondition
                                    {
                                        ComparisonType = ComparisonType.IsNotNull,
                                        FieldSource = new DataSource
                                        {
                                            Key = "DateOfRenewal",
                                            SourceType = DataSourceType.ConversationData,
                                        },
                                    },
                                    new StepFieldCondition
                                    {
                                        ComparisonType = ComparisonType.IsNotNull,
                                        FieldSource = new DataSource
                                        {
                                            Key = "DateOfExpiry",
                                            SourceType = DataSourceType.ConversationData,
                                        },
                                    },
                                }
                            },
                            NextStepConfiguration = new List<NextStepConfiguration>
                            {
                                new NextStepConfiguration
                                {
                                    NextStepDefinitionId = "StepDefinition-PermitUpload-FileUploadAction",
                                    Condition = new StepFieldCondition
                                    {
                                        ComparisonType = ComparisonType.IsEqualTo,
                                        FieldSource = new DataSource
                                        {
                                            SourceType = DataSourceType.StepActionStatus,
                                        },
                                        ValueType = FieldValueType.Enum,
                                        ValueToCompare = StepActionStatus.CompletedSuccessfully,
                                    }
                                },
                                new NextStepConfiguration
                                {
                                    NextStepDefinitionId = "StepDefinition-PermitUpload-FileUploadAction",
                                    Condition = new StepFieldCondition
                                    {
                                        ComparisonType = ComparisonType.IsEqualTo,
                                        FieldSource = new DataSource
                                        {
                                            SourceType = DataSourceType.StepActionStatus,
                                        },
                                        ValueType = FieldValueType.Enum,
                                        ValueToCompare = StepActionStatus.CompletedUnsuccessfully, // TODO: Handle conversion from string to enum (Priority 2).
                                    }
                                },
                                new NextStepConfiguration
                                {
                                    NextStepDefinitionId = "StepDefinition-6",
                                    Condition = new StepFieldCondition
                                    {
                                        ComparisonType = ComparisonType.IsEqualTo,
                                        FieldSource = new DataSource
                                        {
                                            SourceType = DataSourceType.StepExecutionStatus,
                                        },
                                        ValueType = FieldValueType.Enum,
                                        ValueToCompare = StepExecutionStatus.Skipped,
                                    },
                                },
                            }
                         },
                        new StepDefinition
                        {
                            Id = "StepDefinition-PermitUpload-Error",
                            Result = new TextResult
                            {
                                IsUserInputRequired = false,
                                Reply = new Reply
                                {
                                    Text = new LocaleText
                                    {
                                        // TODO: This can be mitigated when the control can be looped back to current or previous steps.
                                        { "en-TT", "An error occurred while scanning the driver's permit. Please fill in the details manually later." },
                                    },
                                },
                            },
                            Type = StepType.SequentialStep,
                            NextStepConfiguration = new List<NextStepConfiguration>
                            {
                                new NextStepConfiguration
                                {
                                    BypassCondition = true,
                                    NextStepDefinitionId = "StepDefinition-6",
                                }
                            },
                        },
                         new StepDefinition
                         {
                             Id = "StepDefinition-4.1",
                             Result = new NoneResult(),
                             DataMaps = new List<StepDataMap>
                             {
                                 new StepDataMap
                                 {
                                     Source = new DataSource
                                     {
                                         SourceType = DataSourceType.Constant,
                                         ConstantValue = false,
                                     },
                                     Target = new DataTarget
                                     {
                                         TargetType = DataTargetType.ConversationData,
                                         Key = "IsTheInsured"
                                     }
                                 }
                             },
                             Type = StepType.SequentialStep,
                             //NextStepConfiguration = new List<NextStepConfiguration>
                             //{
                             //    new NextStepConfiguration
                             //    {
                             //        BypassCondition = true,
                             //        NextStepDefinitionId = "StepDefinition-5"
                             //    }
                             //},
                             NextStepConfiguration = new List<NextStepConfiguration>
                             {
                                 new NextStepConfiguration
                                 {
                                     BypassCondition = true,
                                     NextStepDefinitionId = "StepDefinition-MotorAccident-OtherDriverPermit-Upload"
                                 }
                             },
                         },
                         //new StepDefinition
                         //{
                         //   Id = "StepDefinition-5",
                         //   Result = new TextResult
                         //   {
                         //       Reply = new Reply
                         //       {
                         //           Id = "Reply-5",
                         //           ConversationFlowDefinitionId = "ConversationFlow-1",
                         //           StepDefinitionId = "StepDefinition-5",
                         //           Text = new LocaleText
                         //           {
                         //               { "en-TT", "Please provide details of the driver" },
                         //           },
                         //       },
                         //       IsUserInputRequired = true,
                         //   },
                         //   Type = StepType.SequentialStep,
                         //   SkipConfiguration = new StepSkipConfiguration
                         //   {
                         //       EvaluationType = ConditionEvaluationType.AnyOneCanSatisfy,
                         //       Conditions = new List<StepFieldCondition>
                         //       {
                         //           new StepFieldCondition
                         //           {
                         //               ComparisonType = ComparisonType.IsNotNull,
                         //               FieldSource = new DataSource
                         //               {
                         //                   Key = "IsTheInsured",
                         //                   SourceType = DataSourceType.ConversationData,
                         //               },
                         //           },
                         //           new StepFieldCondition
                         //           {
                         //               ComparisonType = ComparisonType.IsNotNull,
                         //               FieldSource = new DataSource
                         //               {
                         //                   Key = "DriverFirstName",
                         //                   SourceType = DataSourceType.ConversationData,
                         //               },
                         //           }
                         //       }
                         //   },
                         //   NextStepConfiguration = new List<NextStepConfiguration>
                         //   {
                         //       new NextStepConfiguration
                         //       {
                         //           BypassCondition = true,
                         //           NextStepDefinitionId = "StepDefinition-6",
                         //           Condition = new StepFieldCondition
                         //           {
                         //               ComparisonType = ComparisonType.IsNotNull,
                         //               FieldSource = new DataSource
                         //               {
                         //                   // NOTE: This is a predefined and fixed key that holds the value of the user's selection in case of a button step within the step's input data.
                         //                   // TODO: Implement this in the step execution logic.
                         //                   Key = "DriverFirstName",
                         //                   StepDefinitionId = "StepDefinition-5", // This value is optional when the SourceType is set to StepDataSourceType.StepInput. It will always refere to the current step.
                         //                   SourceType = DataSourceType.ConversationData,
                         //               },
                         //               ValueType = FieldValueType.String,
                         //           }
                         //       }
                         //   }
                         //},
                        new StepDefinition
                        {
                            Id = "StepDefinition-MotorAccident-OtherDriverPermit-Upload",
                            Result = new FileUploadResult
                            {
                                Reply = new Reply
                                {
                                    Id = "Reply-4",
                                    ConversationFlowDefinitionId = "ConversationFlowDefinition-1",
                                    StepDefinitionId = "StepDefinition-MotorAccident-OtherDriverPermit-Upload",
                                    Text = new LocaleText
                                    {
                                        { "en-TT", "Please upload the Driver's Permit." },
                                    },
                                }
                            },
                            DataMaps = new List<StepDataMap>
                            {
                                new StepDataMap
                                {
                                    Source = new DataSource
                                    {
                                        SourceType = DataSourceType.StepActionResult,
                                        Key = "permitNumber",
                                    },
                                    Target = new DataTarget
                                    {
                                        TargetType = DataTargetType.ConversationData,
                                        Key = "DriverPermitNumber",
                                    }
                                },
                                new StepDataMap
                                {
                                    Source = new DataSource
                                    {
                                        SourceType = DataSourceType.StepActionResult,
                                        Key = "firstName",
                                    },
                                    Target = new DataTarget
                                    {
                                        TargetType = DataTargetType.ConversationData,
                                        Key = "DriverFirstName",
                                    }
                                },
                                new StepDataMap
                                {
                                    Source = new DataSource
                                    {
                                        SourceType = DataSourceType.StepActionResult,
                                        Key = "lastName",
                                    },
                                    Target = new DataTarget
                                    {
                                        TargetType = DataTargetType.ConversationData,
                                        Key = "DriverLastName",
                                    }
                                },
                                new StepDataMap
                                {
                                    Source = new DataSource
                                    {
                                        SourceType = DataSourceType.StepActionResult,
                                        Key = "sex",
                                    },
                                    Target = new DataTarget
                                    {
                                        TargetType = DataTargetType.ConversationData,
                                        Key = "DriverSex",
                                    },
                                },
                                new StepDataMap
                                {
                                    Source = new DataSource
                                    {
                                        SourceType = DataSourceType.StepActionResult,
                                        Key = "dateOfBirth",
                                    },
                                    Target = new DataTarget
                                    {
                                        TargetType = DataTargetType.ConversationData,
                                        Key = "DriverDateOfBirth",
                                    },
                                },
                                new StepDataMap
                                {
                                    Source = new DataSource
                                    {
                                        SourceType = DataSourceType.StepActionResult,
                                        Key = "class",
                                    },
                                    Target = new DataTarget
                                    {
                                        TargetType = DataTargetType.ConversationData,
                                        Key = "AllowedVehicleClass",
                                    }
                                },
                                new StepDataMap
                                {
                                    Source = new DataSource
                                    {
                                        SourceType = DataSourceType.StepActionResult,
                                        Key = "issueDate",
                                    },
                                    Target = new DataTarget
                                    {
                                        TargetType = DataTargetType.ConversationData,
                                        Key = "DateOfFirstIssue",
                                    }
                                },
                                new StepDataMap
                                {
                                    Source = new DataSource
                                    {
                                        SourceType = DataSourceType.StepActionResult,
                                        Key = "dateOfPayment",
                                    },
                                    Target = new DataTarget
                                    {
                                        TargetType = DataTargetType.ConversationData,
                                        Key = "DateOfRenewal",
                                    }
                                },
                                new StepDataMap
                                {
                                    Source = new DataSource
                                    {
                                        SourceType = DataSourceType.StepActionResult,
                                        Key = "expiryDate",
                                    },
                                    Target = new DataTarget
                                    {
                                        TargetType = DataTargetType.ConversationData,
                                        Key = "DateOfExpiry",
                                    }
                                },
                                new StepDataMap
                                {
                                    Source = new DataSource
                                    {
                                        SourceType = DataSourceType.StepActionResult,
                                        Key = "permitNumberSuffix",
                                    },
                                    Target = new DataTarget
                                    {
                                        TargetType = DataTargetType.ConversationData,
                                        Key = "DriverPermitNumberSuffix",
                                    }
                                },
                            },
                            Action = new ApiRequestAction
                            {
                                Status = StepActionStatus.NotStarted,
                                Configuration = new ApiRequestActionConfiguration
                                {
                                    Request = new Request
                                    {
                                        Headers = new Dictionary<string, string>
                                        {
                                            { "Content-Type", "application/json" },
                                        }
                                    },
                                    EntityMaps = new List<ApiRequestActionEntityMap>
                                    {
                                        new ApiRequestActionEntityMap
                                        {
                                            Source = new DataSource
                                             {
                                                 SourceType = DataSourceType.PreviousStepActionResult,
                                                 PreviousStepDefinitionId = "StepDefinition-Urls-Init",
                                                 Key = "OcrApiUrl",
                                             },
                                             Target = new ApiRequestActionTargetEntity
                                             {
                                                 Type = ApiRequestActionTargetEntityType.Url,
                                             },
                                        },
                                        new ApiRequestActionEntityMap
                                        {
                                            Source = new DataSource
                                            {
                                                SourceType = DataSourceType.StepInput,
                                                Key = "[0].ContentUrl",
                                            },
                                            Target = new ApiRequestActionTargetEntity
                                            {
                                                Key = "licenseUrl",
                                                Type = ApiRequestActionTargetEntityType.Params,
                                            }
                                        }
                                    },
                                }
                            },
                            Type = StepType.SequentialStep,
                            SkipConfiguration = new StepSkipConfiguration
                            {
                                EvaluationType = ConditionEvaluationType.AnyOneCanSatisfy,
                                Conditions = new List<StepFieldCondition>
                                {
                                    new StepFieldCondition
                                    {
                                        ComparisonType = ComparisonType.IsEqualTo,
                                        ValueToCompare = "Skip",
                                        ValueType = FieldValueType.String,
                                        FieldSource = new DataSource
                                        {
                                            SourceType = DataSourceType.StepInput,
                                        }
                                    },
                                    new StepFieldCondition
                                    {
                                        ComparisonType = ComparisonType.IsNotNull,
                                        FieldSource = new DataSource
                                        {
                                            Key = "DriverPermitNumber",
                                            SourceType = DataSourceType.ConversationData,
                                        },
                                    },
                                    new StepFieldCondition
                                    {
                                        ComparisonType = ComparisonType.IsNotNull,
                                        FieldSource = new DataSource
                                        {
                                            Key = "AllowedVehicleClass",
                                            SourceType = DataSourceType.ConversationData,
                                        },
                                    },
                                    new StepFieldCondition
                                    {
                                        ComparisonType = ComparisonType.IsNotNull,
                                        FieldSource = new DataSource
                                        {
                                            Key = "DateOfFirstIssue",
                                            SourceType = DataSourceType.ConversationData,
                                        },
                                    },
                                    new StepFieldCondition
                                    {
                                        ComparisonType = ComparisonType.IsNotNull,
                                        FieldSource = new DataSource
                                        {
                                            Key = "DateOfRenewal",
                                            SourceType = DataSourceType.ConversationData,
                                        },
                                    },
                                    new StepFieldCondition
                                    {
                                        ComparisonType = ComparisonType.IsNotNull,
                                        FieldSource = new DataSource
                                        {
                                            Key = "DateOfExpiry",
                                            SourceType = DataSourceType.ConversationData,
                                        },
                                    },
                                }
                            },
                            NextStepConfiguration = new List<NextStepConfiguration>
                            {
                                new NextStepConfiguration
                                {
                                    NextStepDefinitionId = "StepDefinition-PermitUpload-FileUploadAction",
                                    Condition = new StepFieldCondition
                                    {
                                        ComparisonType = ComparisonType.IsEqualTo,
                                        FieldSource = new DataSource
                                        {
                                            SourceType = DataSourceType.StepActionStatus,
                                        },
                                        ValueType = FieldValueType.Enum,
                                        ValueToCompare = StepActionStatus.CompletedSuccessfully,
                                    }
                                },
                                new NextStepConfiguration
                                {
                                    NextStepDefinitionId = "StepDefinition-PermitUpload-FileUploadAction",
                                    Condition = new StepFieldCondition
                                    {
                                        ComparisonType = ComparisonType.IsEqualTo,
                                        FieldSource = new DataSource
                                        {
                                            SourceType = DataSourceType.StepActionStatus,
                                        },
                                        ValueType = FieldValueType.Enum,
                                        ValueToCompare = StepActionStatus.CompletedUnsuccessfully, // TODO: Handle conversion from string to enum (Priority 2).
                                    }
                                },
                                 new NextStepConfiguration
                                 {
                                     NextStepDefinitionId = "StepDefinition-6",
                                     Condition = new StepFieldCondition
                                     {
                                         ComparisonType = ComparisonType.IsEqualTo,
                                         FieldSource = new DataSource
                                         {
                                             SourceType = DataSourceType.StepExecutionStatus,
                                         },
                                         ValueType = FieldValueType.Enum,
                                         ValueToCompare = StepExecutionStatus.Skipped,
                                     },
                                 },
                            }
                        },
                        new StepDefinition
                        {
                            Id = "StepDefinition-PermitUpload-FileUploadAction",
                            Type = StepType.SequentialStep,
                            Result = new NoneResult(),
                            Action = new FileUploadAction
                            {
                                ShouldExecuteInBackground = true,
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
                                                SourceType = DataSourceType.PreviousStepActionResult,
                                                 PreviousStepDefinitionId = "StepDefinition-Urls-Init",
                                                 Key = "BlobAccessTimeInDays",
                                            },
                                            Type = FileUploadEntityMapType.AccessTime,
                                        },
                                        new FileUploadEntityMap
                                        {
                                            Source = new DataSource
                                            {
                                                SourceType = DataSourceType.LastExecutedStepInput,
                                                DataType = DataSourceDataType.Value,
                                                Key = "Name"
                                            },
                                            Type = FileUploadEntityMapType.FileName,
                                        },
                                        new FileUploadEntityMap
                                        {
                                            Source = new DataSource
                                            {
                                                SourceType = DataSourceType.LastExecutedStepInput,
                                                DataType = DataSourceDataType.Value,
                                                Key = "ContentUrl"
                                            },
                                            Type = FileUploadEntityMapType.FileUrl,
                                        },
                                        new FileUploadEntityMap
                                        {
                                            Source = new DataSource
                                            {
                                                SourceType = DataSourceType.LastExecutedStepInput,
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
                                    },
                                    SourceType = FileSourceType.Url,
                                    FileUploadTarget = new FileUploadTarget
                                    {
                                        Type = FileUploadTargetType.AzureBlobStorage,
                                    }
                                },
                            },
                            NextStepConfiguration = new List<NextStepConfiguration>
                            {
                                new NextStepConfiguration
                                {
                                    NextStepDefinitionId = "StepDefinition-PermitUpload-Error",
                                    Condition = new StepFieldCondition
                                    {
                                        FieldSource = new DataSource
                                        {
                                            SourceType = DataSourceType.LastExecutedStepActionStatus,
                                        },
                                        ComparisonType = ComparisonType.IsEqualTo,
                                        ValueToCompare = StepActionStatus.CompletedUnsuccessfully,
                                        ValueType = FieldValueType.Enum,
                                    },
                                },
                                new NextStepConfiguration
                                {
                                    NextStepDefinitionId = "StepDefinition-6",
                                    BypassCondition = true,
                                },
                            },
                        },
                        new StepDefinition
                        {
                             Id = "StepDefinition-MotorAccident-CauseOfLossSelect",
                             Type = StepType.SequentialStep,
                             Result = new ButtonMenuResult
                             {
                                 Reply = new Reply
                                 {
                                     Text = new LocaleText
                                     {
                                         { "en-TT", "What was the cause of loss?" }
                                     }
                                 },
                                 Buttons = new List<Button>
                                 {
                                     new Button
                                     {
                                         Value = "Flood",
                                         Title = new LocaleText
                                         {
                                             { "en-TT", "Flood" },
                                         },
                                     },
                                     new Button
                                     {
                                         Value = "Fire",
                                         Title = new LocaleText
                                         {
                                             { "en-TT", "Fire" },
                                         },
                                     },
                                     new Button
                                     {
                                         Value = "Hurricane",
                                         Title = new LocaleText
                                         {
                                             { "en-TT", "Hurricane" },
                                         },
                                     },
                                     new Button
                                     {
                                         Value = "Theft",
                                         Title = new LocaleText
                                         {
                                             { "en-TT", "Theft" },
                                         },
                                     },
                                     new Button
                                     {
                                         Value = "Earthquake",
                                         Title = new LocaleText
                                         {
                                             { "en-TT", "Earthquake" },
                                         },
                                     },
                                     new Button
                                     {
                                         Value = "MaliciousDamage",
                                         Title = new LocaleText
                                         {
                                             { "en-TT", "Malicious Damage" },
                                         },
                                     },
                                 },
                             },
                             DataMaps = new List<StepDataMap>
                             {
                                 new StepDataMap
                                 {
                                     Source = new DataSource
                                     {
                                         SourceType = DataSourceType.StepInput,
                                     },
                                     Target = new DataTarget
                                     {
                                         TargetType = DataTargetType.ConversationData,
                                         Key = "CauseOfLoss",
                                     }
                                 }
                             },
                             SkipConfiguration = new StepSkipConfiguration
                             {
                                 EvaluationType = ConditionEvaluationType.AnyOneCanSatisfy,
                                 Conditions = new List<StepFieldCondition>
                                 {
                                     new StepFieldCondition
                                     {
                                         ComparisonType = ComparisonType.IsNotNull,
                                         FieldSource = new DataSource
                                         {
                                             SourceType = DataSourceType.ConversationData,
                                             Key = "CauseOfLoss",
                                         },
                                     },
                                 },
                             },
                             NextStepConfiguration = new List<NextStepConfiguration>
                             {
                                 new NextStepConfiguration
                                 {
                                     BypassCondition = true,
                                     NextStepDefinitionId = "StepDefinition-MotorAccident-IsTheDriver",
                                 },
                             },
                         },
                         new StepDefinition
                         {
                            Id = "StepDefinition-6",
                            Result = new NumberResult
                            {
                                Reply = new Reply
                                {
                                    Id = "Reply-6",
                                    ConversationFlowDefinitionId = "ConversationFlowDefinition-1",
                                    StepDefinitionId = "StepDefinition-6",
                                    Text = new LocaleText
                                    {
                                        { "en-TT", "How many other vehicles were involved in the accident? (Enter 0 for none)" },
                                    },
                                }
                            },
                            DataMaps = new List<StepDataMap>
                            {
                                //new StepDataMap
                                //{
                                //    Source = new StepDataSource
                                //    {
                                //        SourceType = StepDataSourceType.Unknown,
                                //        Key = "CountResult",
                                //    },
                                //    Target = new StepDataTarget
                                //    {
                                //        TargetType = StepDataTargetType.ConversationData,
                                //        TargetFieldKey = "HadThirdPartyDamage",
                                //    }
                                //},
                                new StepDataMap
                                {
                                    Source = new DataSource
                                    {
                                        SourceType = DataSourceType.StepInput,
                                        Key = "UserInput",
                                    },
                                    Target = new DataTarget
                                    {
                                        TargetType = DataTargetType.ConversationData,
                                        Key = "ThirdPartyDamageCount", //TODO: Manually add the count property
                                    }
                                }
                            },
                            Type = StepType.SequentialStep,
                            SkipConfiguration = new StepSkipConfiguration
                            {
                                EvaluationType = ConditionEvaluationType.AnyOneCanSatisfy,
                                Conditions = new List<StepFieldCondition>
                                {
                                    new StepFieldCondition
                                    {
                                        ComparisonType = ComparisonType.IsNotNull,
                                        FieldSource = new DataSource
                                        {
                                            Key = "ThirdPartyDamageCount",
                                            SourceType = DataSourceType.ConversationData,
                                        },
                                    },
                                    new StepFieldCondition
                                    {
                                        ComparisonType = ComparisonType.IsNotEqualTo,
                                        FieldSource = new DataSource
                                        {
                                            Key = "CauseOfLoss",
                                            SourceType = DataSourceType.ConversationData,
                                        },
                                        ValueType = FieldValueType.String,
                                        ValueToCompare = "Collision",
                                    },
                                }
                            },
                            NextStepConfiguration = new List<NextStepConfiguration>
                            {
                                new NextStepConfiguration
                                {
                                    NextStepDefinitionId = "StepDefinition-8",
                                    Condition = new StepFieldCondition
                                    {
                                        ComparisonType = ComparisonType.IsNull,
                                        FieldSource = new DataSource
                                        {
                                            Key = "ThirdPartyDamageCount",
                                            SourceType = DataSourceType.ConversationData,
                                        },
                                        ValueType = FieldValueType.Integer,
                                    },
                                },
                                new NextStepConfiguration
                                {
                                    NextStepDefinitionId = "StepDefinition-ThirdPartyDamage-PermitUpload",
                                    Condition = new StepFieldCondition
                                    {
                                        ComparisonType = ComparisonType.IsNotNull,
                                        FieldSource = new DataSource
                                        {
                                            Key = "ThirdPartyDamageCount",
                                            SourceType = DataSourceType.ConversationData,
                                        },
                                        ValueType = FieldValueType.Integer,
                                    },
                                },
                                new NextStepConfiguration // TODO: Temporary condition. Need to implement looping through a step for a given number of times.
                                {
                                    NextStepDefinitionId = "StepDefinition-7",
                                    Condition = new StepFieldCondition
                                    {
                                        ComparisonType = ComparisonType.IsGreaterThan,
                                        FieldSource = new DataSource
                                        {
                                            Key = "ThirdPartyDamageCount",
                                            SourceType = DataSourceType.ConversationData,
                                        },
                                        ValueType = FieldValueType.Integer,
                                        ValueToCompare = 1,
                                    }
                                },
                            }
                         },
                         new StepDefinition
                         {
                             Id = "StepDefinition-ThirdPartyDamage-PermitUpload",
                             SkipConfiguration = new StepSkipConfiguration
                             {
                                 EvaluationType = ConditionEvaluationType.AnyOneCanSatisfy,
                                 Conditions = new List<StepFieldCondition>
                                 {
                                     new StepFieldCondition
                                     {
                                         ComparisonType = ComparisonType.IsEqualTo,
                                         ValueToCompare = "Skip",
                                         ValueType = FieldValueType.String,
                                         FieldSource = new DataSource
                                         {
                                             SourceType = DataSourceType.StepInput,
                                         }
                                     },
                                     new StepFieldCondition
                                     {
                                         ComparisonType = ComparisonType.IsNull,
                                         FieldSource = new DataSource
                                         {
                                             SourceType = DataSourceType.ConversationData,
                                             Key = "ThirdPartyDamageCount",
                                         },
                                         ValueType = FieldValueType.Integer,
                                     },
                                     new StepFieldCondition
                                     {
                                         ComparisonType = ComparisonType.IsEqualTo,
                                         FieldSource = new DataSource
                                         {
                                             SourceType = DataSourceType.ConversationData,
                                             Key = "ThirdPartyDamageCount",
                                         },
                                         ValueToCompare = 0,
                                         ValueType = FieldValueType.Integer,
                                     },
                                     new StepFieldCondition
                                     {
                                         ComparisonType = ComparisonType.IsGreaterThan,
                                         FieldSource = new DataSource
                                         {
                                             SourceType = DataSourceType.ConversationData,
                                             Key = "ThirdPartyDamageCount",
                                         },
                                         ValueToCompare = 1,
                                         ValueType = FieldValueType.Integer,
                                     },
                                 },
                             },
                             Result = new FileUploadResult
                             {
                                 Reply = new Reply
                                {
                                    Id = "Reply-4",
                                    ConversationFlowDefinitionId = "ConversationFlowDefinition-1",
                                    StepDefinitionId = "StepDefinition-4",
                                    Text = new LocaleText
                                    {
                                        { "en-TT", "Please upload third party Driver's Permit." },
                                    },
                                }
                             },
                             Action = new ApiRequestAction
                             {
                                Status = StepActionStatus.NotStarted,
                                Configuration = new ApiRequestActionConfiguration
                                {
                                    Request = new Request
                                    {
                                        Headers = new Dictionary<string, string>
                                        {
                                            { "Content-Type", "application/json" },
                                        }
                                    },
                                    EntityMaps = new List<ApiRequestActionEntityMap>
                                    {
                                        new ApiRequestActionEntityMap
                                        {
                                            Source = new DataSource
                                             {
                                                 SourceType = DataSourceType.PreviousStepActionResult,
                                                 PreviousStepDefinitionId = "StepDefinition-Urls-Init",
                                                 Key = "OcrApiUrl",
                                             },
                                             Target = new ApiRequestActionTargetEntity
                                             {
                                                 Type = ApiRequestActionTargetEntityType.Url,
                                             },
                                        },
                                        new ApiRequestActionEntityMap
                                        {
                                            Source = new DataSource
                                            {
                                                SourceType = DataSourceType.StepInput,
                                                Key = "[0].ContentUrl",
                                            },
                                            Target = new ApiRequestActionTargetEntity
                                            {
                                                Key = "licenseUrl",
                                                Type = ApiRequestActionTargetEntityType.Params,
                                            }
                                        }
                                    },
                                }
                             },
                             DataMaps = new List<StepDataMap>
                             {
                                 // TODO: These indices should also be dynamic using a placeholder like {index}
                                 new StepDataMap
                                 {
                                    Source = new DataSource
                                    {
                                        SourceType = DataSourceType.StepActionResult,
                                        Key = "firstName",
                                    },
                                    Target = new DataTarget
                                    {
                                        TargetType = DataTargetType.ConversationData,
                                        Key = "ThirdPartyDamage[0].ThirdPartyDamageDriverFirstName",
                                    }
                                 },
                                 new StepDataMap
                                 {
                                    Source = new DataSource
                                    {
                                        SourceType = DataSourceType.StepActionResult,
                                        Key = "lastName",
                                    },
                                    Target = new DataTarget
                                    {
                                        TargetType = DataTargetType.ConversationData,
                                        Key = "ThirdPartyDamage[0].ThirdPartyDamageDriverLastName",
                                    }
                                 },
                                new StepDataMap
                                {
                                    Source = new DataSource
                                    {
                                        SourceType = DataSourceType.StepActionResult,
                                        Key = "dateOfBirth",
                                    },
                                    Target = new DataTarget
                                    {
                                        TargetType = DataTargetType.ConversationData,
                                        Key = "ThirdPartyDamage[0].ThirdPartyDamageDriverDateOfBirth",
                                    },
                                },
                            },
                             Type = StepType.SequentialStep,
                             NextStepConfiguration = new List<NextStepConfiguration>
                             {
                                 new NextStepConfiguration
                                 {
                                     NextStepDefinitionId = "StepDefinition-MotorAccident-ThirdParty-PermitUpload-FileUploadAction",
                                     Condition = new StepFieldCondition
                                     {
                                         ComparisonType = ComparisonType.IsEqualTo,
                                         FieldSource = new DataSource
                                         {
                                             SourceType = DataSourceType.StepActionStatus,
                                         },
                                         ValueType = FieldValueType.Enum,
                                         ValueToCompare = StepActionStatus.CompletedSuccessfully,
                                     }
                                 },
                                 new NextStepConfiguration
                                 {
                                     NextStepDefinitionId = "StepDefinition-MotorAccident-ThirdParty-PermitUpload-FileUploadAction",
                                     Condition = new StepFieldCondition
                                     {
                                         ComparisonType = ComparisonType.IsNull,
                                         FieldSource = new DataSource
                                         {
                                             Key = "firstName",
                                             SourceType = DataSourceType.StepActionResult,
                                         },
                                         ValueType = FieldValueType.String,
                                     }
                                 },
                                 new NextStepConfiguration
                                 {
                                     NextStepDefinitionId = "StepDefinition-MotorAccident-ThirdParty-PermitUpload-FileUploadAction",
                                     Condition = new StepFieldCondition
                                     {
                                         ComparisonType = ComparisonType.IsEqualTo,
                                         FieldSource = new DataSource
                                         {
                                             SourceType = DataSourceType.StepActionStatus,
                                         },
                                         ValueType = FieldValueType.Enum,
                                         ValueToCompare = StepActionStatus.CompletedUnsuccessfully, // TODO: Handle conversion from string to enum (Priority 2).
                                     }
                                 },
                                 new NextStepConfiguration
                                 {
                                     NextStepDefinitionId = "StepDefinition-7",
                                     Condition = new StepFieldCondition
                                     {
                                         ComparisonType = ComparisonType.IsEqualTo,
                                         FieldSource = new DataSource
                                         {
                                             SourceType = DataSourceType.StepExecutionStatus,
                                         },
                                         ValueType = FieldValueType.Enum,
                                         ValueToCompare = StepExecutionStatus.Skipped,
                                     },
                                 },
                             }
                         },
                         new StepDefinition
                         {
                            Id = "StepDefinition-MotorAccident-ThirdParty-PermitUpload-FileUploadAction",
                            Type = StepType.SequentialStep,
                            Result = new NoneResult(),
                            Action = new FileUploadAction
                            {
                                ShouldExecuteInBackground = true,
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
                                                SourceType = DataSourceType.PreviousStepActionResult,
                                                 PreviousStepDefinitionId = "StepDefinition-Urls-Init",
                                                 Key = "BlobAccessTimeInDays",
                                            },
                                            Type = FileUploadEntityMapType.AccessTime,
                                        },
                                        new FileUploadEntityMap
                                        {
                                            Source = new DataSource
                                            {
                                                SourceType = DataSourceType.LastExecutedStepInput,
                                                DataType = DataSourceDataType.Value,
                                                Key = "Name"
                                            },
                                            Type = FileUploadEntityMapType.FileName,
                                        },
                                        new FileUploadEntityMap
                                        {
                                            Source = new DataSource
                                            {
                                                SourceType = DataSourceType.LastExecutedStepInput,
                                                DataType = DataSourceDataType.Value,
                                                Key = "ContentUrl"
                                            },
                                            Type = FileUploadEntityMapType.FileUrl,
                                        },
                                        new FileUploadEntityMap
                                        {
                                            Source = new DataSource
                                            {
                                                SourceType = DataSourceType.LastExecutedStepInput,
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
                                    },
                                    SourceType = FileSourceType.Url,
                                    FileUploadTarget = new FileUploadTarget
                                    {
                                        Type = FileUploadTargetType.AzureBlobStorage,
                                    }
                                },
                            },
                            NextStepConfiguration = new List<NextStepConfiguration>
                            {
                                new NextStepConfiguration
                                {
                                    NextStepDefinitionId = "StepDefinition-ThirdPartyDamage-PermitUpload-Error",
                                    Condition = new StepFieldCondition
                                    {
                                        FieldSource = new DataSource
                                        {
                                            SourceType = DataSourceType.LastExecutedStepActionStatus,
                                        },
                                        ComparisonType = ComparisonType.IsEqualTo,
                                        ValueToCompare = StepActionStatus.CompletedUnsuccessfully,
                                        ValueType = FieldValueType.Enum,
                                    },
                                },
                                new NextStepConfiguration
                                {
                                    NextStepDefinitionId = "StepDefinition-7",
                                    BypassCondition = true,
                                },
                            },
                        },
                         new StepDefinition
                         {
                             Id = "StepDefinition-ThirdPartyDamage-PermitUpload-Error",
                             Type = StepType.SequentialStep,
                             NextStepConfiguration = new List<NextStepConfiguration>
                             {
                                 new NextStepConfiguration
                                {
                                    NextStepDefinitionId = "StepDefinition-7",
                                    BypassCondition = true,
                                },
                             },
                             Result = new TextResult
                             {
                                 IsUserInputRequired = false,
                                 Reply = new Reply
                                 {
                                     Text = new LocaleText
                                     {
                                         // TODO: This can be mitigated when the control can be looped back to current or previous steps.
                                         { "en-TT", "An error occurred while scanning the driver's permit. Please fill in the details manually later." },
                                     },
                                 },
                             },
                         },
                         new StepDefinition
                         {
                            Id = "StepDefinition-7",
                            Result = new NumberResult
                            {
                                Reply = new Reply
                                {
                                    Id = "Reply-7",
                                    ConversationFlowDefinitionId = "ConversationFlowDefinition-1",
                                    StepDefinitionId = "StepDefinition-7",
                                    Text = new LocaleText
                                    {
                                        { "en-TT", "How many third party injuries have occurred? (Enter 0 for none)" },
                                    },
                                }
                            },
                            DataMaps = new List<StepDataMap>
                            {
                                //new StepDataMap
                                //{
                                //    Source = new StepDataSource
                                //    {
                                //        SourceType = StepDataSourceType.Unknown,
                                //        Key = "CountResult",
                                //    },
                                //    Target = new StepDataTarget
                                //    {
                                //        TargetType = StepDataTargetType.ConversationData,
                                //        TargetFieldKey = "HadThirdPartyInjury",
                                //    }
                                //},
                                new StepDataMap
                                {
                                    Source = new DataSource
                                    {
                                        SourceType = DataSourceType.StepInput,
                                        Key = "UserInput",
                                    },
                                    Target = new DataTarget
                                    {
                                        TargetType = DataTargetType.ConversationData,
                                        Key = "ThirdPartyInjuryCount",
                                    }
                                }
                            },
                            Type = StepType.SequentialStep,
                            SkipConfiguration = new StepSkipConfiguration
                            {
                                EvaluationType = ConditionEvaluationType.AnyOneCanSatisfy,
                                Conditions = new List<StepFieldCondition>
                                {
                                    new StepFieldCondition
                                    {
                                        ComparisonType = ComparisonType.IsNotNull,
                                        FieldSource = new DataSource
                                        {
                                            Key = "ThirdPartyInjuryCount",
                                            SourceType = DataSourceType.ConversationData,
                                        },
                                    },
                                    new StepFieldCondition
                                    {
                                        ComparisonType = ComparisonType.IsNotEqualTo,
                                        FieldSource = new DataSource
                                        {
                                            Key = "CauseOfLoss",
                                            SourceType = DataSourceType.ConversationData,
                                        },
                                        ValueType = FieldValueType.String,
                                        ValueToCompare = "Collision",
                                    },
                                }
                            },
                            NextStepConfiguration = new List<NextStepConfiguration>
                            {
                                new NextStepConfiguration
                                {
                                    BypassCondition = true,
                                    NextStepDefinitionId = "StepDefinition-8",
                                    //Condition = new StepFieldCondition
                                    //{
                                    //    ComparisonType = ComparisonType.IsNotNull,
                                    //    FieldSource = new DataSource
                                    //    {
                                    //        // NOTE: This is a predefined and fixed key that holds the value of the user's selection in case of a button step within the step's input data.
                                    //        // TODO: Implement this in the step execution logic.
                                    //        Key = "ThirdPartyInjuryCount",
                                    //        StepDefinitionId = "StepDefinition-7", // This value is optional when the SourceType is set to StepDataSourceType.StepInput. It will always refere to the current step.
                                    //        SourceType = DataSourceType.ConversationData,
                                    //    },
                                    //    ValueType = FieldValueType.Integer,
                                    //}
                                }
                            }
                         },
                         new StepDefinition
                         {
                            Id = "StepDefinition-8",
                            Result = new NumberResult
                            {
                                Reply = new Reply
                                {
                                    Id = "Reply-8",
                                    ConversationFlowDefinitionId = "ConversationFlowDefinition-1",
                                    StepDefinitionId = "StepDefinition-8",
                                    Text = new LocaleText
                                    {
                                        { "en-TT", "How many people witnessed the accident? (Enter 0 for none)" },
                                    },
                                }
                            },
                            DataMaps = new List<StepDataMap>
                            {
                                //new StepDataMap
                                //{
                                //    Source = new StepDataSource
                                //    {
                                //        SourceType = StepDataSourceType.Unknown,
                                //        Key = "CountResult",
                                //    },
                                //    Target = new StepDataTarget
                                //    {
                                //        TargetType = StepDataTargetType.ConversationData,
                                //        TargetFieldKey = "HadWitnesses",
                                //    }
                                //},
                                new StepDataMap
                                {
                                    Source = new DataSource
                                    {
                                        SourceType = DataSourceType.StepInput,
                                        Key = "UserInput",
                                    },
                                    Target = new DataTarget
                                    {
                                        TargetType = DataTargetType.ConversationData,
                                        Key = "WitnessesCount",
                                    }
                                }
                            },
                            Type = StepType.SequentialStep,
                            SkipConfiguration = new StepSkipConfiguration
                            {
                                EvaluationType = ConditionEvaluationType.AllMustSatisfy,
                                Conditions = new List<StepFieldCondition>
                                {
                                    new StepFieldCondition
                                    {
                                        ComparisonType = ComparisonType.IsNotNull,
                                        FieldSource = new DataSource
                                        {
                                            Key = "HadWitnesses",
                                            SourceType = DataSourceType.ConversationData,
                                        },
                                    },
                                    new StepFieldCondition
                                    {
                                        ComparisonType = ComparisonType.IsNotNull,
                                        FieldSource = new DataSource
                                        {
                                            Key = "WitnessesCount",
                                            SourceType = DataSourceType.ConversationData,
                                        },
                                    }
                                }
                            },
                            NextStepConfiguration = new List<NextStepConfiguration>
                            {
                                new NextStepConfiguration
                                {
                                    // BypassCondition = true,
                                    NextStepDefinitionId = "StepDefinition-9",
                                    Condition = new StepFieldCondition
                                    {
                                        ComparisonType = ComparisonType.IsNotNull,
                                        FieldSource = new DataSource
                                        {
                                            // NOTE: This is a predefined and fixed key that holds the value of the user's selection in case of a button step within the step's input data.
                                            // TODO: Implement this in the step execution logic.
                                            Key = "WitnessesCount",
                                            PreviousStepDefinitionId = "StepDefinition-8", // This value is optional when the SourceType is set to StepDataSourceType.StepInput. It will always refere to the current step.
                                            SourceType = DataSourceType.ConversationData,
                                        },
                                        ValueType = FieldValueType.Integer,
                                    }
                                }
                            }
                         },
                         new StepDefinition
                         {
                            Id = "StepDefinition-9",
                            Result = new LocationResult
                            {
                                Reply = new Reply
                                {
                                    Id = "Reply-9",
                                    ConversationFlowDefinitionId = "ConversationFlowDefinition-1",
                                    StepDefinitionId = "StepDefinition-9",
                                    Text = new LocaleText
                                    {
                                        { "en-TT", "Please select the accident location." },
                                    },
                                }
                            },
                            DataMaps = new List<StepDataMap>
                            {
                                new StepDataMap
                                {
                                    Source = new DataSource
                                    {
                                        SourceType = DataSourceType.StepInput,
                                        Key = "LocationOfLoss",
                                    },
                                    Target = new DataTarget
                                    {
                                        TargetType = DataTargetType.ConversationData,
                                        Key = "LocationOfLoss",
                                    }
                                },
                            },
                            Type = StepType.SequentialStep,
                            SkipConfiguration = new StepSkipConfiguration
                            {
                                EvaluationType = ConditionEvaluationType.AllMustSatisfy,
                                Conditions = new List<StepFieldCondition>
                                {
                                    new StepFieldCondition
                                    {
                                        ComparisonType = ComparisonType.IsNotNull,
                                        FieldSource = new DataSource
                                        {
                                            Key = "LocationOfLoss",
                                            SourceType = DataSourceType.ConversationData,
                                        },
                                    }
                                }
                            },
                            NextStepConfiguration = new List<NextStepConfiguration>
                            {
                                new NextStepConfiguration
                                {
                                    //BypassCondition = true,
                                    NextStepDefinitionId = "StepDefinition-10",
                                    Condition = new StepFieldCondition
                                    {
                                        ComparisonType = ComparisonType.IsNotNull,
                                        FieldSource = new DataSource
                                        {
                                            // NOTE: This is a predefined and fixed key that holds the value of the user's selection in case of a button step within the step's input data.
                                            // TODO: Implement this in the step execution logic.
                                            Key = "LocationOfLoss",
                                            PreviousStepDefinitionId = "StepDefinition-9", // This value is optional when the SourceType is set to StepDataSourceType.StepInput. It will always refere to the current step.
                                            SourceType = DataSourceType.ConversationData,
                                        },
                                        ValueType = FieldValueType.String,
                                    }
                                }
                            }
                         },
                         new StepDefinition
                         {
                            Id = "StepDefinition-10",
                            Result = new DateTimeResult
                            {
                                Reply = new Reply
                                {
                                    Id = "Reply-10",
                                    ConversationFlowDefinitionId = "ConversationFlowDefinition-1",
                                    StepDefinitionId = "StepDefinition-10",
                                    Text = new LocaleText
                                    {
                                        { "en-TT", "Please select the date and time of accident." },
                                    },
                                }
                            },
                            DataMaps = new List<StepDataMap>
                            {
                                new StepDataMap
                                {
                                    Source = new DataSource
                                    {
                                        SourceType = DataSourceType.StepInput,
                                        Key = "UserInput",
                                    },
                                    Target = new DataTarget
                                    {
                                        TargetType = DataTargetType.ConversationData,
                                        Key = "DateTimeOfLoss",
                                    }
                                }
                            },
                            Type = StepType.SequentialStep,
                            SkipConfiguration = new StepSkipConfiguration
                            {
                                EvaluationType = ConditionEvaluationType.AllMustSatisfy,
                                Conditions = new List<StepFieldCondition>
                                {
                                    new StepFieldCondition
                                    {
                                        ComparisonType = ComparisonType.IsNotNull,
                                        FieldSource = new DataSource
                                        {
                                            Key = "DateTimeOfLoss",
                                            SourceType = DataSourceType.ConversationData,
                                        },
                                    }
                                }
                            },
                            NextStepConfiguration = new List<NextStepConfiguration>
                            {
                                new NextStepConfiguration
                                {
                                    NextStepDefinitionId = "StepDefinition-Accident-VehicleNumberFetching",
                                    Condition = new StepFieldCondition
                                    {
                                        ComparisonType = ComparisonType.IsNotNull,
                                        FieldSource = new DataSource
                                        {
                                            // NOTE: This is a predefined and fixed key that holds the value of the user's selection in case of a button step within the step's input data.
                                            // TODO: Implement this in the step execution logic.
                                            Key = "DateTimeOfLoss",
                                            SourceType = DataSourceType.ConversationData,
                                        },
                                        ValueType = FieldValueType.String,
                                    }
                                }
                            }
                         },
                         new StepDefinition
                         {
                             Id = "StepDefinition-Accident-VehicleNumberFetching",
                             Action = new ApiRequestAction
                             {
                                 Configuration = new ApiRequestActionConfiguration
                                 {
                                     Request = new Request
                                     {
                                        Headers = new Dictionary<string, string>
                                        {
                                            { "Content-Type", "application/json" },
                                        }
                                     },
                                     EntityMaps = new List<ApiRequestActionEntityMap>
                                     {
                                         new ApiRequestActionEntityMap
                                         {
                                             Source = new DataSource
                                             {
                                                 SourceType = DataSourceType.PreviousStepActionResult,
                                                 PreviousStepDefinitionId = "StepDefinition-Urls-Init",
                                                 Key = "WebstarPolicyRisksUrl",
                                             },
                                             Target = new ApiRequestActionTargetEntity
                                             {
                                                 Type = ApiRequestActionTargetEntityType.Url,
                                             },
                                         },
                                         new ApiRequestActionEntityMap
                                         {
                                             Source = new DataSource
                                             {
                                                 SourceType = DataSourceType.InitialData,
                                                 Key = "UserData.UserType",
                                             },
                                             Target = new ApiRequestActionTargetEntity
                                             {
                                                 Key = "usertype",
                                                 Type = ApiRequestActionTargetEntityType.Headers,
                                             },
                                         },
                                         new ApiRequestActionEntityMap
                                         {
                                             Source = new DataSource
                                             {
                                                 SourceType = DataSourceType.InitialData,
                                                 Key = "ReCaptchaClientId",
                                             },
                                             Target = new ApiRequestActionTargetEntity
                                             {
                                                 Key = "client-id",
                                                 Type = ApiRequestActionTargetEntityType.Headers,
                                             }
                                         },
                                         new ApiRequestActionEntityMap
                                         {
                                             Source = new DataSource
                                             {
                                                 SourceType = DataSourceType.InitialData,
                                                 Key = "ReCaptchaApiKey"
                                             },
                                             Target = new ApiRequestActionTargetEntity
                                             {
                                                 Key = "api-key",
                                                 Type = ApiRequestActionTargetEntityType.Headers
                                             }
                                         },
                                         new ApiRequestActionEntityMap
                                         {
                                             Source = new DataSource
                                             {
                                                 Key = "AccessToken",
                                                 SourceType = DataSourceType.ConversationData,
                                             },
                                             Target = new ApiRequestActionTargetEntity
                                             {
                                                 Key = "accesstoken",
                                                 Type = ApiRequestActionTargetEntityType.Headers,
                                             },
                                         },
                                         new ApiRequestActionEntityMap
                                         {
                                             Source = new DataSource
                                             {
                                                 Key = "SubscriptionKey",
                                                 SourceType = DataSourceType.ConversationData,
                                             },
                                             Target = new ApiRequestActionTargetEntity
                                             {
                                                 Key = "Ocp-Apim-Subscription-Key",
                                                 Type = ApiRequestActionTargetEntityType.Headers,
                                             },
                                         },
                                     },
                                 },
                             },
                             Result = new NoneResult(),
                             NextStepConfiguration = new List<NextStepConfiguration>
                             {
                                 new NextStepConfiguration
                                 {
                                     NextStepDefinitionId = "StepDefinition-Accident-VehicleNumberValidation",
                                     Condition = new StepFieldCondition
                                     {
                                         ComparisonType = ComparisonType.IsCollectionEmpty,
                                         FieldSource = new DataSource
                                         {
                                             SourceType = DataSourceType.ConversationData,
                                             Key = "VehicleRegistrationNumbers",
                                             UseSourceObject = true,
                                         },
                                     }
                                 },
                                 new NextStepConfiguration
                                 {
                                     NextStepDefinitionId = "StepDefinition-Accident-VehicleSelection",
                                     Condition = new StepFieldCondition
                                     {
                                         ComparisonType = ComparisonType.IsCollectionNotEmpty,
                                         FieldSource = new DataSource
                                         {
                                             SourceType = DataSourceType.ConversationData,
                                             Key = "VehicleRegistrationNumbers",
                                             UseSourceObject = true,
                                         },
                                     }
                                 }
                             },
                             DataMaps = new List<StepDataMap>
                             {
                                 // These maps will map this step's API action result data with the next step's result definitions
                                 new StepDataMap
                                 {
                                     Type = DataMapType.CollectionValuesToButtonControls,
                                     Source = new DataSource
                                     {
                                         SourceType = DataSourceType.StepActionResult,
                                          // NOTE: The indexes of the arrays need not be mentioned when they're taken as a whole.
                                          //       The keys will be generated for each array, based on its size.
                                         Key = "payload.insuredItems.general.registrationNumber",
                                         DataType = DataSourceDataType.Value,
                                     },
                                     Target = new DataTarget
                                     {
                                         TargetType = DataTargetType.NextStepResult,
                                         StepDefinitionId = "StepDefinition-Accident-VehicleSelection",
                                     },
                                 },
                                 new StepDataMap
                                 {
                                     Type = DataMapType.CollectionToValue,
                                     Source = new DataSource
                                     {
                                         SourceType = DataSourceType.StepActionResult,
                                         Key = "payload.insuredItems.general.registrationNumber",
                                         DataType = DataSourceDataType.Value,
                                     },
                                     Target = new DataTarget
                                     {
                                         TargetType = DataTargetType.ConversationData,
                                         Key = "VehicleRegistrationNumbers",
                                     },
                                 }
                             },
                         },
                         new StepDefinition
                         {
                             Id = "StepDefinition-Accident-VehicleNumberValidation",
                             Result = new TextResult
                             {
                                 Reply = new Reply
                                 {
                                     Text = new LocaleText
                                     {
                                         { "en-TT", "We could not find any insured vehicles for the given date." }
                                     }
                                 }
                             },
                             NextStepConfiguration = new List<NextStepConfiguration>
                             {
                                 new NextStepConfiguration
                                 {
                                     BypassCondition = true,
                                     NextStepDefinitionId = "StepDefinition-Template-Generation",
                                 }
                             },
                         },
                         new StepDefinition
                         {
                            Id = "StepDefinition-Accident-VehicleSelection",
                            Result = new ButtonMenuResult
                            {
                                Reply = new Reply
                                {
                                    Text = new LocaleText
                                    {
                                        { "en-TT", "Please Select the vehicle to which you would like to make the claim on." },
                                    },
                                },
                                Buttons = new List<Button>
                                {
                                }
                            },
                            Type = StepType.SequentialStep,
                            DataMaps = new List<StepDataMap>
                            {
                                new StepDataMap
                                {
                                    Type = DataMapType.ValueToValue,
                                    Source = new DataSource
                                    {
                                        SourceType = DataSourceType.StepInput,
                                    },
                                    Target = new DataTarget
                                    {
                                        Key = "VehicleRegistrationNumber",
                                        TargetType = DataTargetType.ConversationData,
                                    },
                                },
                            },
                            SkipConfiguration = new StepSkipConfiguration
                            {
                                EvaluationType = ConditionEvaluationType.AnyOneCanSatisfy,
                                Conditions = new List<StepFieldCondition>
                                {
                                    new StepFieldCondition
                                    {
                                        ComparisonType = ComparisonType.IsNotNull,
                                        FieldSource = new DataSource
                                        {
                                            Key = "VehicleRegistrationNumber",
                                            SourceType = DataSourceType.ConversationData,
                                        },
                                    }
                                }
                            },
                            NextStepConfiguration = new List<NextStepConfiguration>
                            {
                                new NextStepConfiguration
                                {
                                    BypassCondition = true,
                                    NextStepDefinitionId = "StepDefinition-Template-Generation",
                                }
                            }
                         },
                         //new StepDefinition
                         //{
                         //    Id = "StepDefinition-101",
                         //    Result = new BooleanResult
                         //    {
                         //       Reply = new Reply
                         //       {
                         //           Id = "Reply-12",
                         //           ConversationFlowDefinitionId = "ConversationFlow-1",
                         //           Text = new LocaleText
                         //           {
                         //               { "en-TT", "The license plate number provided is not valid. Do you want to continue? (You can add the correct registration number later)" },
                         //           },
                         //       },
                         //    },
                         //    NextStepConfiguration = new List<NextStepConfiguration>
                         //    {
                         //        new NextStepConfiguration
                         //        {
                         //            NextStepDefinitionId = "StepDefinition-Template-Generation",
                         //            BypassCondition = true,
                         //        },
                         //    },
                         //},
                         // TODO : Refactor the Template Generation Configuration code when the claim submission to
                         // client's api functionality is shifted to back-end
                         new StepDefinition
                         {
                             Id = "StepDefinition-Template-Generation",
                             Type = StepType.SequentialStep,
                             Result = new NoneResult(),
                             Action = new TemplateGenerationAction
                             {
                                 Configuration = new TemplateGenerationActionConfiguration
                                 {
                                     ShouldGenerateObject = false,
                                     Template = @"
                                     {
                                        'Type': '{{Type}}',
                                        'SubType': '{{SubType}}',
                                        'IsTheInsured': '{{IsTheInsured}}',
                                        'RelationshipToInsured': '{{RelationshipToInsured}}',
                                        'DriverFirstName': '{{DriverFirstName}}',
                                        'DriverLastName': '{{DriverLastName}}',
                                        'DriverSex': '{{DriverSex}}',
                                        'DriverDateOfBirth': '{{DriverDateOfBirth}}',
                                        'DriverPermitNumberSuffix': '{{DriverPermitNumberSuffix}}',
                                        'DriverPermitNumber': '{{DriverPermitNumber}}',
                                        'DriverContactNumber': '{{DriverContactNumber}}',
                                        'DriverEmailAddress': '{{DriverEmailAddress}}',
                                        'AllowedVehicleClass': '{{AllowedVehicleClass}}',
                                        'DateOfFirstIssue': '{{DateOfFirstIssue}}',
                                        'DateOfRenewal': '{{DateOfRenewal}}',
                                        'DateOfExpiry': '{{DateOfExpiry}}',
                                        'DateTimeOfLoss': '{{DateTimeOfLoss}}',
                                        'LocationOfLoss': {{JSON LocationOfLoss}},
                                        'CauseOfLoss': '{{CauseOfLoss}}',
                                        'HadThirdPartyDamage': '{{HadThirdPartyDamage}}',
                                        'PolicyNo': '{{PolicyNo}}',
                                        'OtherCauseOfLoss': '{{OtherCauseOfLoss}}',
                                        'LossDescription': '{{LossDescription}}',
                                        'FireAndOtherPerilsLossDescription': '{{FireAndOtherPerilsLossDescription}}',
                                        'BurglaryOrTheftLossDescription': '{{BurglaryOrTheftLossDescription}}',
                                        'ItemLossCount': '{{ItemLossCount}}',
                                        'Coverages': '{{Coverages}}',
                                        'GuardianInsuredVehicleRegistrationNumber': '{{GuardianInsuredVehicleRegistrationNumber}}',
                                        'OtherVehiclesInvolved': '{{OtherVehiclesInvolved}}',
                                        'DamageToVehicleOrProperty': '{{DamageToVehicleOrProperty}}',
                                        'DescriptionOfDamage': '{{DescriptionOfDamage}}',
                                        {{#if CoveredLocations}}
                                            'Locations': {{JSON CoveredLocations}},
                                        {{/if}}

                                        {{#if ThirdPartyDamageCount}}
                                            'ThirdPartyDamageCount': {{ThirdPartyDamageCount}},
                                        {{else}}
                                            'ThirdPartyDamageCount': 0,
                                        {{/if}}
                                        'HadThirdPartyInjury': '{{HadThirdPartyInjury}}',
                                        {{#if ThirdPartyInjuryCount}}
                                            'ThirdPartyInjuryCount': {{ThirdPartyInjuryCount}},
                                        {{else}}
                                            'ThirdPartyInjuryCount': 0,
                                        {{/if}}
                                        'HadWitnesses': '{{HadWitnesses}}',
                                        {{#if WitnessesCount}}
                                            'WitnessesCount': {{WitnessesCount}},
                                        {{else}}
                                            'WitnessesCount': 0,
                                        {{/if}}
                                        'VehicleRegistrationNumber': '{{VehicleRegistrationNumber}}',
                                        'InsuredFirstName': '{{InsuredFirstName}}',
                                        'InsuredLastName': '{{InsuredLastName}}',
                                        'InsuredEmailAddress': '{{InsuredEmailAddress}}',
                                        'InsuredContactNumber': '{{InsuredContactNumber}}',
                                        'InsuredDateOfBirth': '{{InsuredDateOfBirth}}',
                                        'InsuredGender': '{{InsuredGender}}',
                                        'ThirdPartyDamage':[{
                                            'ThirdPartyDamageDriverFirstName':'{{ThirdPartyDamageDriverFirstName}}',
                                            'ThirdPartyDamageDriverLastName':'{{ThirdPartyDamageDriverLastName}}',
                                            'ThirdPartyDamageDriverDateOfBirth':'{{ThirdPartyDamageDriverDateOfBirth}}'
                                        }]
                                     }",
                                     DataSources = new List<TemplateDataSource>
                                     {
                                         new TemplateDataSource
                                         {
                                             DataSource = new DataSource
                                             {
                                                 Key = "Type",
                                                 SourceType = DataSourceType.ConversationData,
                                             },
                                         },
                                         new TemplateDataSource
                                         {
                                             DataSource = new DataSource
                                             {
                                                 Key = "SubType",
                                                 SourceType = DataSourceType.ConversationData,
                                             },
                                         },
                                         new TemplateDataSource
                                         {
                                             DataSource = new DataSource
                                             {
                                                 Key = "IsTheInsured",
                                                 SourceType = DataSourceType.ConversationData,
                                             },
                                         },
                                         new TemplateDataSource
                                         {
                                             DataSource = new DataSource
                                             {
                                                 Key = "RelationshipToInsured",
                                                 SourceType = DataSourceType.ConversationData,
                                             },
                                         },
                                         new TemplateDataSource
                                         {
                                             DataSource = new DataSource
                                             {
                                                 Key = "DriverFirstName",
                                                 SourceType = DataSourceType.ConversationData,
                                             },
                                         },
                                         new TemplateDataSource
                                         {
                                             DataSource = new DataSource
                                             {
                                                 Key = "DriverLastName",
                                                 SourceType = DataSourceType.ConversationData,
                                             },
                                         },
                                         new TemplateDataSource
                                         {
                                             DataSource = new DataSource
                                             {
                                                 Key = "DriverSex",
                                                 SourceType = DataSourceType.ConversationData,
                                             },
                                         },
                                         new TemplateDataSource
                                         {
                                             DataSource = new DataSource
                                             {
                                                 Key = "DriverDateOfBirth",
                                                 SourceType = DataSourceType.ConversationData,
                                             },
                                         },
                                         new TemplateDataSource
                                         {
                                             DataSource = new DataSource
                                             {
                                                 Key = "DriverPermitNumber",
                                                 SourceType = DataSourceType.ConversationData,
                                             },
                                         },
                                         new TemplateDataSource
                                         {
                                             DataSource = new DataSource
                                             {
                                                 Key = "DriverPermitNumberSuffix",
                                                 SourceType = DataSourceType.ConversationData,
                                             },
                                         },
                                         new TemplateDataSource
                                         {
                                             DataSource = new DataSource
                                             {
                                                 Key = "DriverContactNumbers.0.ContactNumber",
                                                 SourceType = DataSourceType.ConversationData,
                                             },
                                             TemplateKey = "DriverContactNumber",
                                             IsKeySameAsSourceKey = false,
                                         },
                                         new TemplateDataSource
                                         {
                                             DataSource = new DataSource
                                             {
                                                 Key = "DriverEmailAddress",
                                                 SourceType = DataSourceType.ConversationData,
                                             },
                                         },
                                         new TemplateDataSource
                                         {
                                             DataSource = new DataSource
                                             {
                                                 Key = "AllowedVehicleClass",
                                                 SourceType = DataSourceType.ConversationData,
                                             },
                                         },
                                         new TemplateDataSource
                                         {
                                             DataSource = new DataSource
                                             {
                                                 Key = "DateOfFirstIssue",
                                                 SourceType = DataSourceType.ConversationData,
                                             },
                                         },
                                         new TemplateDataSource
                                         {
                                             DataSource = new DataSource
                                             {
                                                 Key = "DateOfRenewal",
                                                 SourceType = DataSourceType.ConversationData,
                                             },
                                         },
                                         new TemplateDataSource
                                         {
                                             DataSource = new DataSource
                                             {
                                                 Key = "DateOfExpiry",
                                                 SourceType = DataSourceType.ConversationData,
                                             },
                                         },
                                         new TemplateDataSource
                                         {
                                             DataSource = new DataSource
                                             {
                                                 Key = "DateTimeOfLoss",
                                                 SourceType = DataSourceType.ConversationData,
                                             },
                                         },
                                         new TemplateDataSource
                                         {
                                             DataSource = new DataSource
                                             {
                                                 Key = "LocationOfLoss",
                                                 SourceType = DataSourceType.ConversationData,
                                             },
                                         },
                                         new TemplateDataSource
                                         {
                                             DataSource = new DataSource
                                             {
                                                 Key = "CauseOfLoss",
                                                 SourceType = DataSourceType.ConversationData,
                                             },
                                         },
                                         new TemplateDataSource
                                         {
                                             DataSource = new DataSource
                                             {
                                                 Key = "HadThirdPartyDamage",
                                                 SourceType = DataSourceType.ConversationData,
                                             },
                                         },
                                         new TemplateDataSource
                                         {
                                             DataSource = new DataSource
                                             {
                                                 Key = "ThirdPartyDamageCount",
                                                 SourceType = DataSourceType.ConversationData,
                                             },
                                         },
                                         new TemplateDataSource
                                         {
                                             DataSource = new DataSource
                                             {
                                                 Key = "HadThirdPartyInjury",
                                                 SourceType = DataSourceType.ConversationData,
                                             },
                                         },
                                         new TemplateDataSource
                                         {
                                             DataSource = new DataSource
                                             {
                                                 Key = "ThirdPartyInjuryCount",
                                                 SourceType = DataSourceType.ConversationData,
                                             },
                                         },
                                         new TemplateDataSource
                                         {
                                             DataSource = new DataSource
                                             {
                                                 Key = "HadWitnesses",
                                                 SourceType = DataSourceType.ConversationData,
                                             },
                                         },
                                         new TemplateDataSource
                                         {
                                             DataSource = new DataSource
                                             {
                                                 Key = "WitnessesCount",
                                                 SourceType = DataSourceType.ConversationData,
                                             },
                                         },
                                         new TemplateDataSource
                                         {
                                             DataSource = new DataSource
                                             {
                                                 Key = "VehicleRegistrationNumber",
                                                 SourceType = DataSourceType.ConversationData,
                                             },
                                         },
                                         new TemplateDataSource
                                         {
                                             DataSource = new DataSource
                                             {
                                                 Key = "InsuredFirstName",
                                                 SourceType = DataSourceType.ConversationData,
                                             },
                                         },
                                         new TemplateDataSource
                                         {
                                             DataSource = new DataSource
                                             {
                                                 Key = "InsuredLastName",
                                                 SourceType = DataSourceType.ConversationData,
                                             },
                                         },
                                         new TemplateDataSource
                                         {
                                             DataSource = new DataSource
                                             {
                                                 Key = "InsuredEmailAddress",
                                                 SourceType = DataSourceType.ConversationData,
                                             },
                                         },
                                         new TemplateDataSource
                                         {
                                             DataSource = new DataSource
                                             {
                                                 Key = "InsuredDateOfBirth",
                                                 SourceType = DataSourceType.ConversationData,
                                             },
                                         },
                                         new TemplateDataSource
                                         {
                                             DataSource = new DataSource
                                             {
                                                 Key = "InsuredGender",
                                                 SourceType = DataSourceType.ConversationData,
                                             },
                                         },
                                         new TemplateDataSource
                                         {
                                             DataSource = new DataSource
                                             {
                                                 Key = "PolicyNo",
                                                 SourceType = DataSourceType.ConversationData,
                                             },
                                         },
                                         new TemplateDataSource
                                         {
                                             DataSource = new DataSource
                                             {
                                                 Key = "OtherCauseOfLoss",
                                                 SourceType = DataSourceType.ConversationData,
                                             },
                                         },
                                         new TemplateDataSource
                                         {
                                             DataSource = new DataSource
                                             {
                                                 Key = "FireAndOtherPerilsLossDescription",
                                                 SourceType = DataSourceType.ConversationData,
                                             },
                                         },
                                         new TemplateDataSource
                                         {
                                             DataSource = new DataSource
                                             {
                                                 Key = "BurglaryOrTheftLossDescription",
                                                 SourceType = DataSourceType.ConversationData,
                                             },
                                         },
                                         new TemplateDataSource
                                         {
                                             DataSource = new DataSource
                                             {
                                                 Key = "ItemLossCount",
                                                 SourceType = DataSourceType.ConversationData,
                                             },
                                         },
                                         new TemplateDataSource
                                         {
                                             DataSource = new DataSource
                                             {
                                                 Key = "payload.locations",
                                                 SourceType = DataSourceType.PreviousStepActionResult,
                                                 PreviousStepDefinitionId = "StepDefinition-HomeClaim-LocationFetching",
                                             },
                                             IsKeySameAsSourceKey = false,
                                             TemplateKey = "CoveredLocations",
                                         },
                                         new TemplateDataSource
                                         {
                                             DataSource = new DataSource
                                             {
                                                 Key = "GuardianInsuredVehicleRegistrationNumber",
                                                 SourceType = DataSourceType.ConversationData,
                                             },
                                         },
                                         new TemplateDataSource
                                         {
                                             DataSource = new DataSource
                                             {
                                                 Key = "OtherVehiclesInvolved",
                                                 SourceType = DataSourceType.ConversationData,
                                             },
                                         },
                                         new TemplateDataSource
                                         {
                                             DataSource = new DataSource
                                             {
                                                 Key = "DamageToVehicleOrProperty",
                                                 SourceType = DataSourceType.ConversationData,
                                             },
                                         },
                                         new TemplateDataSource
                                         {
                                             DataSource = new DataSource
                                             {
                                                 Key = "DescriptionOfDamage",
                                                 SourceType = DataSourceType.ConversationData,
                                             },
                                         },
                                         new TemplateDataSource
                                         {
                                             DataSource = new DataSource
                                             {
                                                 Key = "LossDescription",
                                                 SourceType = DataSourceType.ConversationData
                                             }
                                         },
                                         new TemplateDataSource
                                         {
                                             DataSource = new DataSource
                                             {
                                                 Key = "InsuredContactNumbers.0.InsuredContactNumber",
                                                 SourceType = DataSourceType.ConversationData,
                                             },
                                             IsKeySameAsSourceKey = false,
                                             TemplateKey = "InsuredContactNumber",
                                         },
                                         new TemplateDataSource
                                         {
                                            DataSource=new DataSource
                                            {
                                                Key="ThirdPartyDamage[0].ThirdPartyDamageDriverFirstName",
                                                SourceType = DataSourceType.ConversationData,
                                            },
                                            TemplateKey="ThirdPartyDamageDriverFirstName",
                                            IsKeySameAsSourceKey=false
                                         },
                                         new TemplateDataSource
                                         {
                                             DataSource=new DataSource
                                             {
                                                 Key="ThirdPartyDamage[0].ThirdPartyDamageDriverLastName",
                                                 SourceType = DataSourceType.ConversationData,
                                             },
                                             TemplateKey="ThirdPartyDamageDriverLastName",
                                             IsKeySameAsSourceKey=false
                                         },
                                         new TemplateDataSource
                                         {
                                             DataSource=new DataSource
                                             {
                                                 Key="ThirdPartyDamage[0].ThirdPartyDamageDriverDateOfBirth",
                                                 SourceType = DataSourceType.ConversationData,
                                             },
                                             TemplateKey="ThirdPartyDamageDriverDateOfBirth",
                                             IsKeySameAsSourceKey=false
                                         }
                                     }
                                 }
                             },
                             NextStepConfiguration = new List<NextStepConfiguration>
                             {
                                 new NextStepConfiguration
                                 {
                                     BypassCondition = true,
                                     NextStepDefinitionId = "StepDefinition-12"
                                 }
                             }

                         },
                         new StepDefinition
                         {
                             Id = "StepDefinition-12",
                             Result = new ObjectResult(),
                             DataMaps = new List<StepDataMap>
                             {
                                 new StepDataMap
                                 {
                                     Source = new DataSource
                                     {
                                         SourceType = DataSourceType.PreviousStepActionResult,
                                         UseSourceObject = true,
                                         PreviousStepDefinitionId = "StepDefinition-Template-Generation"
                                     },
                                     Target = new DataTarget
                                     {
                                         TargetType = DataTargetType.StepResultValue,
                                     }
                                 }
                             },
                            NextStepConfiguration = new List<NextStepConfiguration>
                            {
                                new NextStepConfiguration
                                {
                                    BypassCondition = true,
                                    NextStepDefinitionId = "TerminationStep"
                                },
                                //new NextStepConfiguration
                                //{
                                //    NextStepDefinitionId = "StepDefinition-Termination-Submit",
                                //    Condition = new StepFieldCondition
                                //    {
                                //        ComparisonType = ComparisonType.IsEqualTo,
                                //        FieldSource = new DataSource
                                //        {
                                //            Key = "UserInput",
                                //            StepDefinitionId = "StepDefinition-12",
                                //            SourceType = DataSourceType.StepInput,
                                //        },
                                //        ValueToCompare = "Submit",
                                //        ValueType = FieldValueType.String,
                                //    }
                                //},
                                //new NextStepConfiguration
                                //{
                                //    NextStepDefinitionId = "StepDefinition-Termination-Cancel",
                                //    Condition = new StepFieldCondition
                                //    {
                                //        ComparisonType = ComparisonType.IsEqualTo,
                                //        FieldSource = new DataSource
                                //        {
                                //            Key = "UserInput",
                                //            StepDefinitionId = "StepDefinition-12",
                                //            SourceType = DataSourceType.StepInput,
                                //        },
                                //        ValueToCompare = "bye",
                                //        ValueType = FieldValueType.String,
                                //    }
                                //}
                            },
                            Type = StepType.SequentialStep
                         },
                         new StepDefinition
                         {
                            Id = "StepDefinition-Interruption-With-Resumption",
                            Result = new BooleanResult
                            {
                                Reply = new Reply
                                {
                                    Id = "Reply-Interruption-With-Resumption",
                                    ConversationFlowDefinitionId = "ConversationFlowDefinition-1",
                                    StepDefinitionId = "StepDefinition-Interruption-With-Resumption",
                                    Text = new LocaleText
                                    {
                                        { "en-TT", "Would you like to pause the ongoing Claim Process?" },
                                    },
                                }
                            },
                             Type = StepType.InterruptConfirmationStep,
                             NextStepConfiguration = new List<NextStepConfiguration>
                             {
                                new NextStepConfiguration
                                {
                                    NextStepDefinitionId = "InterruptionTerminationStep",
                                    Condition = new StepFieldCondition
                                    {
                                        ComparisonType = ComparisonType.IsTrue,
                                        FieldSource = new DataSource
                                        {
                                            // NOTE: This is a predefined and fixed key that holds the value of the user's selection in case of a button step within the step's input data.
                                            // TODO: Implement this in the step execution logic.
                                            Key = "UserInput",
                                            PreviousStepDefinitionId = "StepDefinition-Interruption-With-Resumption", // This value is optional when the SourceType is set to StepDataSourceType.StepInput. It will always refere to the current step.
                                            SourceType = DataSourceType.StepInput,
                                        },
                                        ValueType = FieldValueType.Boolean,

                                    },

                                }
                            }
                         },
                         new StepDefinition
                         {
                            Id = "InterruptionTerminationStep",
                            Result = new InterruptionResult
                            {
                                Reply = new Reply
                                {
                                    Id = "Reply-Interruption-Termination",
                                    ConversationFlowDefinitionId = "ConversationFlowDefinition-1",
                                    StepDefinitionId = "InterruptionTerminationStep",
                                    Text = new LocaleText
                                    {
                                        { "en-TT", "Thank you for the confirmation."},
                                    },
                                }
                            },
                            DataMaps = new List<StepDataMap>
                             {
                                 new StepDataMap
                                 {
                                     Type = DataMapType.ValueToValue,
                                     Source = new DataSource
                                     {
                                         SourceType = DataSourceType.StepInput,
                                     },
                                     Target = new DataTarget
                                     {
                                         TargetType = DataTargetType.StepResultValue,
                                     }
                                 }
                             },
                            Type = StepType.TerminationStep,
                         },
                         new StepDefinition
                         {
                            Id = "TerminationStep",
                            Result = new TerminationResult(),
                            Type = StepType.SequentialStep,
                            NextStepConfiguration = new List<NextStepConfiguration>
                            {
                                new NextStepConfiguration
                                {
                                    NextStepDefinitionId = "StepDefinition-Termination-Submit",
                                    Condition = new StepFieldCondition
                                    {
                                        ComparisonType = ComparisonType.IsEqualTo,
                                        FieldSource = new DataSource
                                        {
                                            Key = "UserInput",
                                            PreviousStepDefinitionId = "TerminationStep",
                                            SourceType = DataSourceType.StepInput,
                                        },
                                        ValueToCompare = "Submit",
                                        ValueType = FieldValueType.String,
                                    }
                                },
                                new NextStepConfiguration
                                {
                                    NextStepDefinitionId = "StepDefinition-Termination-Confirmation",
                                    Condition = new StepFieldCondition
                                    {
                                        ComparisonType = ComparisonType.IsEqualTo,
                                        FieldSource = new DataSource
                                        {
                                            Key = "UserInput",
                                            PreviousStepDefinitionId = "TerminationStep",
                                            SourceType = DataSourceType.StepInput,
                                        },
                                        ValueToCompare = "bye",
                                        ValueType = FieldValueType.String,
                                    }
                                }
                            }
                         },
                         new StepDefinition
                         {
                            Id = "StepDefinition-Termination-Submit",
                            Result = new TextResult
                            {
                                Reply = new Reply
                                {
                                    Id = "Reply-Termination-Submit",
                                    ConversationFlowDefinitionId = "ConversationFlowDefinition-1",
                                    StepDefinitionId = "StepDefinition-Termination-Submit",
                                    Text = new LocaleText
                                    {
                                        { "en-TT", "Your motor claim has been successfully submitted for processing. Thank you." },
                                    },
                                }
                            },
                            NextStepConfiguration = new List<NextStepConfiguration>
                            {
                                new NextStepConfiguration
                                {
                                    NextStepDefinitionId = "StepDefinition-Customer-Invitation",
                                    Condition = new StepFieldCondition
                                    {
                                        ComparisonType = ComparisonType.IsNull,
                                        FieldSource = new DataSource
                                        {
                                            Key = "UserData.AccessToken",
                                            SourceType = DataSourceType.InitialData
                                        },
                                        ValueType = FieldValueType.String
                                    }
                                },
                                new NextStepConfiguration
                                {
                                    NextStepDefinitionId = "StepDefinition-End-Conversation",
                                    Condition = new StepFieldCondition
                                    {
                                        ComparisonType = ComparisonType.IsNotNull,
                                        FieldSource = new DataSource
                                        {
                                            Key = "UserData.AccessToken",
                                            SourceType = DataSourceType.InitialData
                                        },
                                        ValueType = FieldValueType.String
                                    }
                                }
                            },
                            Type = StepType.SequentialStep,
                         },
                         new StepDefinition
                         {
                             Id = "StepDefinition-Customer-Invitation",
                             Result = new ButtonMenuResult
                             {
                                 Reply = new Reply
                                 {
                                     Id = "Reply-Customer-Invitation",
                                     ConversationFlowDefinitionId = "ConversationFlowDefinition-1",
                                     StepDefinitionId = "StepDefinition-Customer-Invitation",
                                     Text = new LocaleText
                                     {
                                         { "en-TT", "Would you like to sign up?" }
                                     }
                                 },
                                 Buttons = new List<Button>
                                 {
                                     new Button
                                     {
                                         Value = "/auth/sign-up-bio",
                                         Title = new LocaleText
                                         {
                                             { "en-TT", "Yes" }
                                         }
                                     },
                                     new Button
                                     {
                                         Value = "No",
                                         Title = new LocaleText
                                         {
                                             { "en-TT", "No" }
                                         }
                                     }
                                 }
                             },
                             Type = StepType.SequentialStep,
                             NextStepConfiguration = new List<NextStepConfiguration>
                             {
                                 new NextStepConfiguration
                                 {
                                     BypassCondition = true,
                                     NextStepDefinitionId = "StepDefinition-End-Conversation"
                                 }
                             }
                         },
                         new StepDefinition
                         {
                             Id = "StepDefinition-End-Conversation",
                             Result = new TextResult
                             {
                                 IsUserInputRequired = false,
                             },
                             Type = StepType.TerminationStep
                         },
                         new StepDefinition
                         {
                            Id = "StepDefinition-Termination-Confirmation",
                            Result = new BooleanResult
                            {
                                Reply = new Reply
                                {
                                    Id = "Reply-Termination-Confirmation",
                                    ConversationFlowDefinitionId = "ConversationFlowDefinition-1",
                                    StepDefinitionId = "StepDefinition-Termination-Cancel",
                                    Text = new LocaleText
                                    {
                                        { "en-TT", "Do you want to cancel the claim? All your progress will be lost." },
                                    },
                                }
                            },
                            NextStepConfiguration = new List<NextStepConfiguration>
                            {
                                new NextStepConfiguration
                                {
                                    NextStepDefinitionId = "StepDefinition-Termination-True",
                                    Condition = new StepFieldCondition
                                    {
                                        ComparisonType = ComparisonType.IsTrue,
                                        FieldSource = new DataSource
                                        {
                                            SourceType = DataSourceType.StepInput,
                                        },
                                        ValueType = FieldValueType.Boolean,
                                    }
                                },
                                new NextStepConfiguration
                                {
                                    NextStepDefinitionId = "StepDefinition-12",
                                    Condition = new StepFieldCondition
                                    {
                                        ComparisonType = ComparisonType.IsFalse,
                                        FieldSource = new DataSource
                                        {
                                            SourceType = DataSourceType.StepInput,
                                        },
                                        ValueType = FieldValueType.Boolean,
                                    },
                                    //ResetStep = true,
                                }
                            },
                            Type = StepType.TerminationConfirmation,
                         },
                         new StepDefinition
                         {
                             Id = "StepDefinition-Termination-True",
                             Result = new TextResult
                             {
                                 Reply = new Reply
                                 {
                                     Text = new LocaleText
                                     {
                                         { "en-TT", "Claim has been cancelled." }
                                     }
                                 }
                             },
                            NextStepConfiguration = new List<NextStepConfiguration>
                            {
                                new NextStepConfiguration
                                {
                                    NextStepDefinitionId = "StepDefinition-Customer-Invitation",
                                    Condition = new StepFieldCondition
                                    {
                                        ComparisonType = ComparisonType.IsNull,
                                        FieldSource = new DataSource
                                        {
                                            Key = "UserData.AccessToken",
                                            SourceType = DataSourceType.InitialData
                                        },
                                        ValueType = FieldValueType.String
                                    }
                                },
                                new NextStepConfiguration
                                {
                                    NextStepDefinitionId = "StepDefinition-End-Conversation",
                                    Condition = new StepFieldCondition
                                    {
                                        ComparisonType = ComparisonType.IsNotNull,
                                        FieldSource = new DataSource
                                        {
                                            Key = "UserData.AccessToken",
                                            SourceType = DataSourceType.InitialData
                                        },
                                        ValueType = FieldValueType.String
                                    }
                                }
                            },
                            Type = StepType.SequentialStep,
                         },
                         new StepDefinition
                         {
                             Id = "StepDefinition-Windscreen-SubTypeDefinition",
                             Result = new LoginResult(),
                             Type = StepType.SequentialStep,
                            SkipConfiguration = new StepSkipConfiguration
                            {
                                EvaluationType = ConditionEvaluationType.AnyOneCanSatisfy,
                                Conditions = new List<StepFieldCondition>
                                {
                                    new StepFieldCondition
                                    {
                                        ComparisonType = ComparisonType.IsNotNull,
                                        FieldSource = new DataSource
                                        {
                                            Key = "AccessToken",
                                            SourceType = DataSourceType.ConversationData,
                                        },
                                        ValueType = FieldValueType.String
                                    }
                                }
                            },
                             NextStepConfiguration = new List<NextStepConfiguration>
                             {
                                new NextStepConfiguration
                                {
                                    NextStepDefinitionId = "StepDefinition-Windscreen-SubTypeDefinition2",
                                    Condition = new StepFieldCondition
                                    {
                                        ComparisonType = ComparisonType.IsNotNull,
                                        FieldSource = new DataSource
                                        {
                                            Key = "AccessToken",
                                            SourceType = DataSourceType.ConversationData,
                                        },
                                        ValueType = FieldValueType.String,
                                    },
                                },
                                new NextStepConfiguration
                                {
                                    NextStepDefinitionId = "StepDefinition-Windscreen-SubTypeDefinition",
                                    Condition = new StepFieldCondition
                                    {
                                        ComparisonType = ComparisonType.IsNull,
                                        FieldSource = new DataSource
                                        {
                                            Key = "AccessToken",
                                            SourceType = DataSourceType.ConversationData,
                                        },
                                        ValueType = FieldValueType.String,
                                    },
                                },
                             }
                         },
                         new StepDefinition
                         {
                             Id = "StepDefinition-Windscreen-SubTypeDefinition2",
                             Result = new NoneResult(),
                             DataMaps = new List<StepDataMap>
                             {
                                 new StepDataMap
                                 {
                                     Source = new DataSource
                                     {
                                         SourceType = DataSourceType.Constant,
                                         ConstantValue = "Windscreen",
                                     },
                                     Target = new DataTarget
                                     {
                                         TargetType = DataTargetType.ConversationData,
                                         Key = "SubType"
                                     }
                                 },
                                 new StepDataMap
                                 {
                                     Source = new DataSource
                                     {
                                         SourceType = DataSourceType.Constant,
                                         ConstantValue = "Windscreen Claim"
                                     },
                                     Target = new DataTarget
                                     {
                                         TargetType = DataTargetType.ConversationData,
                                         Key = "ClaimType"
                                     }
                                 },
                                 new StepDataMap
                                 {
                                     Source = new DataSource
                                     {
                                         SourceType = DataSourceType.Constant,
                                         ConstantValue = "motor",
                                     },
                                     Target = new DataTarget
                                     {
                                         TargetType = DataTargetType.ConversationData,
                                         Key = "Type"
                                     }
                                 },
                                 new StepDataMap
                                 {
                                     Source = new DataSource
                                     {
                                         SourceType = DataSourceType.Constant,
                                         ConstantValue = "Windscreen Damage Only",
                                     },
                                     Target = new DataTarget
                                     {
                                         TargetType = DataTargetType.ConversationData,
                                         Key = "CauseOfLoss"
                                     }
                                 },

                             },
                             Type = StepType.SequentialStep,
                             NextStepConfiguration = new List<NextStepConfiguration>
                             {
                                 new NextStepConfiguration
                                 {
                                     BypassCondition = true,
                                     NextStepDefinitionId = "StepDefinition-Windscreen-AccidentLocationInput"
                                 }
                             }
                         },
                         new StepDefinition
                         {
                            Id = "StepDefinition-Windscreen-AccidentLocationInput",
                            Result = new LocationResult
                            {
                                Reply = new Reply
                                {
                                    Id = "Windscreen-Accident-Location-Reply",
                                    ConversationFlowDefinitionId = "ConversationFlowDefinition-1",
                                    StepDefinitionId = "StepDefinition-Windscreen-AccidentLocationInput",
                                    Text = new LocaleText
                                    {
                                        { "en-TT", "Please Select the accident location." },
                                    },
                                }
                            },
                            DataMaps = new List<StepDataMap>
                            {
                                new StepDataMap
                                {
                                    Source = new DataSource
                                    {
                                        SourceType = DataSourceType.StepInput,
                                        Key = "LocationOfLoss",
                                    },
                                    Target = new DataTarget
                                    {
                                        TargetType = DataTargetType.ConversationData,
                                        Key = "LocationOfLoss",
                                    }
                                },
                            },
                            Type = StepType.SequentialStep,
                            SkipConfiguration = new StepSkipConfiguration
                            {
                                EvaluationType = ConditionEvaluationType.AllMustSatisfy,
                                Conditions = new List<StepFieldCondition>
                                {
                                    new StepFieldCondition
                                    {
                                        ComparisonType = ComparisonType.IsNotNull,
                                        FieldSource = new DataSource
                                        {
                                            Key = "LocationOfLoss",
                                            SourceType = DataSourceType.ConversationData,
                                        },
                                    }
                                }
                            },
                            NextStepConfiguration = new List<NextStepConfiguration>
                            {
                                new NextStepConfiguration
                                {
                                    //BypassCondition = true,
                                    NextStepDefinitionId = "StepDefinition-Windscreen-AccidentDateInput",
                                    Condition = new StepFieldCondition
                                    {
                                        ComparisonType = ComparisonType.IsNotNull,
                                        FieldSource = new DataSource
                                        {
                                            Key = "LocationOfLoss",
                                            PreviousStepDefinitionId = "StepDefinition-Windscreen-AccidentLocationInput",
                                            SourceType = DataSourceType.ConversationData,
                                        },
                                        ValueType = FieldValueType.String,
                                    }
                                }
                            }
                         },
                         new StepDefinition
                         {
                             Id = "StepDefinition-Windscreen-AccidentDateInput",
                             SkipConfiguration = new StepSkipConfiguration
                             {
                                 EvaluationType = ConditionEvaluationType.AnyOneCanSatisfy,
                                 Conditions = new List<StepFieldCondition>
                                 {
                                     new StepFieldCondition
                                     {
                                         ComparisonType = ComparisonType.IsNotNull,
                                         FieldSource = new DataSource
                                         {
                                             SourceType = DataSourceType.ConversationData,
                                             Key = "DateTimeOfLoss",
                                         },
                                     }
                                 },
                             },
                             Result = new DateTimeResult
                             {
                                 Reply = new Reply
                                 {
                                     Id = "WindscreenButtonReply-DateOfLoss",
                                     ConversationFlowDefinitionId = "ConversationFlowDefinition-1",
                                     StepDefinitionId = "StepDefinition-Windscreen-AccidentDateInput",
                                     Text = new LocaleText
                                     {
                                         { "en-TT", "Please select date of the accident." },
                                     },
                                 },
                             },
                             DataMaps = new List<StepDataMap>
                             {
                                 new StepDataMap
                                 {
                                     Source = new DataSource
                                     {
                                         SourceType = DataSourceType.StepInput,
                                     },
                                     Target = new DataTarget
                                     {
                                         Key = "DateTimeOfLoss",
                                         TargetType = DataTargetType.ConversationData,
                                     },
                                 },
                             },
                             NextStepConfiguration = new List<NextStepConfiguration>
                             {
                                 new NextStepConfiguration
                                 {
                                     // If date of loss is not null
                                     NextStepDefinitionId = "StepDefinition-Windscreen-VehicleNumberFetching",
                                     BypassCondition = true,
                                 },
                             },
                         },
                         new StepDefinition
                         {
                             Id = "StepDefinition-Windscreen-VehicleNumberFetching",
                             Action = new ApiRequestAction
                             {
                                 Configuration = new ApiRequestActionConfiguration
                                 {
                                     Request = new Request
                                     {
                                        Headers = new Dictionary<string, string>
                                        {
                                            { "Content-Type", "application/json" },
                                        }
                                     },
                                     EntityMaps = new List<ApiRequestActionEntityMap>
                                     {
                                         new ApiRequestActionEntityMap
                                         {
                                             Source = new DataSource
                                             {
                                                 SourceType = DataSourceType.PreviousStepActionResult,
                                                 PreviousStepDefinitionId = "StepDefinition-Urls-Init",
                                                 Key = "WebstarPolicyRisksUrl",
                                             },
                                             Target = new ApiRequestActionTargetEntity
                                             {
                                                 Type = ApiRequestActionTargetEntityType.Url,
                                             },
                                         },
                                         new ApiRequestActionEntityMap
                                         {
                                             Source = new DataSource
                                             {
                                                 SourceType = DataSourceType.InitialData,
                                                 Key = "UserData.UserType",
                                             },
                                             Target = new ApiRequestActionTargetEntity
                                             {
                                                 Key = "usertype",
                                                 Type = ApiRequestActionTargetEntityType.Headers,
                                             },
                                         },
                                         new ApiRequestActionEntityMap
                                         {
                                             Source = new DataSource
                                             {
                                                 SourceType = DataSourceType.InitialData,
                                                 Key = "ReCaptchaClientId",
                                             },
                                             Target = new ApiRequestActionTargetEntity
                                             {
                                                 Key = "client-id",
                                                 Type = ApiRequestActionTargetEntityType.Headers,
                                             }
                                         },
                                         new ApiRequestActionEntityMap
                                         {
                                             Source = new DataSource
                                             {
                                                 SourceType = DataSourceType.InitialData,
                                                 Key = "ReCaptchaApiKey"
                                             },
                                             Target = new ApiRequestActionTargetEntity
                                             {
                                                 Key = "api-key",
                                                 Type = ApiRequestActionTargetEntityType.Headers
                                             }
                                         },
                                         new ApiRequestActionEntityMap
                                         {
                                             Source = new DataSource
                                             {
                                                 Key = "AccessToken",
                                                 SourceType = DataSourceType.ConversationData,
                                             },
                                             Target = new ApiRequestActionTargetEntity
                                             {
                                                 Key = "accesstoken",
                                                 Type = ApiRequestActionTargetEntityType.Headers,
                                             },
                                         },
                                         new ApiRequestActionEntityMap
                                         {
                                             Source = new DataSource
                                             {
                                                 Key = "SubscriptionKey",
                                                 SourceType = DataSourceType.ConversationData,
                                             },
                                             Target = new ApiRequestActionTargetEntity
                                             {
                                                 Key = "Ocp-Apim-Subscription-Key",
                                                 Type = ApiRequestActionTargetEntityType.Headers,
                                             },
                                         },
                                     },
                                 },
                             },
                             Result = new NoneResult(),
                             NextStepConfiguration = new List<NextStepConfiguration>
                             {
                                 new NextStepConfiguration
                                 {
                                     NextStepDefinitionId = "StepDefinition-Windscreen-VehicleNumberValidation",
                                     Condition = new StepFieldCondition
                                     {
                                         ComparisonType = ComparisonType.IsCollectionEmpty,
                                         FieldSource = new DataSource
                                         {
                                             SourceType = DataSourceType.ConversationData,
                                             Key = "VehicleRegistrationNumbers",
                                             UseSourceObject = true,
                                         },
                                     }
                                 },
                                 new NextStepConfiguration
                                 {
                                     NextStepDefinitionId = "StepDefinition-Windscreen-VehicleSelection",
                                     Condition = new StepFieldCondition
                                     {
                                         ComparisonType = ComparisonType.IsCollectionNotEmpty,
                                         FieldSource = new DataSource
                                         {
                                             SourceType = DataSourceType.ConversationData,
                                             Key = "VehicleRegistrationNumbers",
                                             UseSourceObject = true,
                                         },
                                     }
                                 }
                             },
                             DataMaps = new List<StepDataMap>
                             {
                                 // These maps will map this step's API action result data with the next step's result definitions
                                 new StepDataMap
                                 {
                                     Type = DataMapType.CollectionValuesToButtonControls,
                                     Source = new DataSource
                                     {
                                         SourceType = DataSourceType.StepActionResult,
                                          // NOTE: The indexes of the arrays need not be mentioned when they're taken as a whole.
                                          //       The keys will be generated for each array, based on its size.
                                         Key = "payload.insuredItems.general.registrationNumber",
                                         DataType = DataSourceDataType.Value,
                                     },
                                     Target = new DataTarget
                                     {
                                         TargetType = DataTargetType.NextStepResult,
                                         StepDefinitionId = "StepDefinition-Windscreen-VehicleSelection",
                                     },
                                 },
                                 new StepDataMap
                                 {
                                     Type = DataMapType.CollectionToValue,
                                     Source = new DataSource
                                     {
                                         SourceType = DataSourceType.StepActionResult,
                                         Key = "payload.insuredItems.general.registrationNumber",
                                         DataType = DataSourceDataType.Value,
                                     },
                                     Target = new DataTarget
                                     {
                                         TargetType = DataTargetType.ConversationData,
                                         Key = "VehicleRegistrationNumbers",
                                     },
                                 }
                             },
                         },
                         new StepDefinition
                         {
                             Id = "StepDefinition-Windscreen-VehicleNumberValidation",
                             Result = new TextResult
                             {
                                 Reply = new Reply
                                 {
                                     Text = new LocaleText
                                     {
                                         { "en-TT", "We could not find any insured vehicles for the given date." }
                                     }
                                 }
                             },
                             NextStepConfiguration = new List<NextStepConfiguration>
                             {
                                 new NextStepConfiguration
                                 {
                                     BypassCondition = true,
                                     NextStepDefinitionId = "StepDefinition-Windscreen-DriverSelection", // TODO Ayoun: This should be the step AFTER the VehicleSelection step.
                                 }
                             },
                         },
                         new StepDefinition
                         {
                            Id = "StepDefinition-Windscreen-VehicleSelection",
                            Result = new ButtonMenuResult
                            {
                                Reply = new Reply
                                {
                                    Id = "WindscreenButtonReply-1",
                                    ConversationFlowDefinitionId = "ConversationFlowDefinition-1",
                                    StepDefinitionId = "StepDefinition-Windscreen-VehicleSelection",
                                    Text = new LocaleText
                                    {
                                        { "en-TT", "Please Select the vehicle to which you would like to make the claim on." },
                                    },
                                },
                                Buttons = new List<Button>
                                {
                                    // TODO : Replace the buttons with the dynamic vehicle list - Done
                                }
                            },
                            Type = StepType.SequentialStep,
                            DataMaps = new List<StepDataMap>
                            {
                                new StepDataMap
                                {
                                    Type = DataMapType.ValueToValue,
                                    Source = new DataSource
                                    {
                                        SourceType = DataSourceType.StepInput,
                                    },
                                    Target = new DataTarget
                                    {
                                        Key = "VehicleRegistrationNumber",
                                        TargetType = DataTargetType.ConversationData,
                                    },
                                },
                            },
                            SkipConfiguration = new StepSkipConfiguration
                            {
                                // TODO : Update the SkipConfiguration with proper fields related to this step
                                EvaluationType = ConditionEvaluationType.AnyOneCanSatisfy,
                                Conditions = new List<StepFieldCondition>
                                {
                                    new StepFieldCondition
                                    {
                                        ComparisonType = ComparisonType.IsNotNull,
                                        FieldSource = new DataSource
                                        {
                                            Key = "VehicleRegistrationNumber",
                                            SourceType = DataSourceType.ConversationData,
                                        },
                                    }
                                }
                            },
                            NextStepConfiguration = new List<NextStepConfiguration>
                            {
                                new NextStepConfiguration
                                {
                                    //TODO : Replace ByPass Conditons with relavant field defintion conditions once the fields are known
                                    // The next step shoul be a none result step for mapping the selected vehicle data into the conversation data
                                    BypassCondition = true,
                                    // TODO : Replace the TerminationStep below with WindscreenMapSelectedVehicleDataToConversationDataStep
                                    //        and continue step definitions from there
                                    NextStepDefinitionId = "StepDefinition-Windscreen-DriverSelection",
                                }
                            }
                         },

                         // TODO : Start defining steps from WindscreenMapSelectedVehicleDataToConversationDataStep


                         new StepDefinition
                         {
                            Id = "StepDefinition-Windscreen-DriverSelection",
                            Result = new BooleanResult
                            {
                                Reply = new Reply
                                {
                                    Id = "Windscreen-Reply-IsTheInsured",
                                    ConversationFlowDefinitionId = "ConversationFlowDefinition-1",
                                    StepDefinitionId = "StepDefinition-Windscreen-DriverSelection",
                                    Text = new LocaleText
                                    {
                                        { "en-TT", "Were you driving when the damage to windscreen occurred?" },
                                    },
                                }
                            },
                            DataMaps = new List<StepDataMap>
                            {
                                new StepDataMap
                                {
                                    Source = new DataSource
                                    {
                                        SourceType = DataSourceType.StepInput,
                                        Key = "UserInput",
                                    },
                                    Target = new DataTarget
                                    {
                                        TargetType = DataTargetType.ConversationData,
                                        Key = "IsTheInsured",
                                    }
                                }
                            },
                            Type = StepType.SequentialStep,
                            SkipConfiguration = new StepSkipConfiguration
                            {
                                EvaluationType = ConditionEvaluationType.AnyOneCanSatisfy,
                                Conditions = new List<StepFieldCondition>
                                {
                                    new StepFieldCondition
                                    {
                                        ComparisonType = ComparisonType.IsNotNull,
                                        FieldSource = new DataSource
                                        {
                                            Key = "IsTheInsured",
                                            SourceType = DataSourceType.ConversationData,
                                        },
                                    },
                                    new StepFieldCondition
                                    {
                                        ComparisonType = ComparisonType.IsNotNull,
                                        FieldSource = new DataSource
                                        {
                                            Key = "RelationshipToInsured",
                                            SourceType = DataSourceType.ConversationData,
                                        },
                                    }
                                }
                            },
                            NextStepConfiguration = new List<NextStepConfiguration>
                            {
                                new NextStepConfiguration
                                {
                                    NextStepDefinitionId = "StepDefinition-Windscreen-IsTheInsured-False-Mapping",
                                    Condition = new StepFieldCondition
                                    {
                                        ComparisonType = ComparisonType.IsNotNull,
                                        FieldSource = new DataSource
                                        {
                                            Key = "RelationshipToInsured",
                                            PreviousStepDefinitionId = "StepDefinition-Windscreen-DriverSelection",
                                            SourceType = DataSourceType.ConversationData,
                                        },
                                        ValueType = FieldValueType.String,
                                    }
                                },
                                new NextStepConfiguration
                                {
                                    NextStepDefinitionId = "StepDefinition-Windscreen-IsTheInsured-True-Mapping",
                                    Condition = new StepFieldCondition
                                    {
                                        ComparisonType = ComparisonType.IsTrue,
                                        FieldSource = new DataSource
                                        {
                                            Key = "IsTheInsured",
                                            PreviousStepDefinitionId = "StepDefinition-Windscreen-DriverSelection",
                                            SourceType = DataSourceType.ConversationData,
                                        },
                                        ValueType = FieldValueType.Boolean,
                                    }
                                },
                                new NextStepConfiguration
                                {
                                    NextStepDefinitionId = "StepDefinition-Windscreen-IsTheInsured-False-Mapping",
                                    Condition = new StepFieldCondition
                                    {
                                        ComparisonType = ComparisonType.IsFalse,
                                        FieldSource = new DataSource
                                        {
                                            Key = "IsTheInsured",
                                            PreviousStepDefinitionId = "StepDefinition-Windscreen-DriverSelection",
                                            SourceType = DataSourceType.ConversationData,
                                        },
                                        ValueType = FieldValueType.Boolean,
                                    }
                                }
                            }
                         },
                         new StepDefinition
                         {
                             Id = "StepDefinition-Windscreen-IsTheInsured-True-Mapping",
                             Result = new NoneResult(),
                             DataMaps = new List<StepDataMap>
                             {
                                 new StepDataMap
                                 {
                                     Source = new DataSource
                                     {
                                         SourceType = DataSourceType.Constant,
                                         Key = "IsTheInsured",
                                         ConstantValue = true,
                                     },
                                     Target = new DataTarget
                                     {
                                         TargetType = DataTargetType.ConversationData,
                                         Key = "IsTheInsured"
                                     }
                                 }
                             },
                             Type = StepType.SequentialStep,
                             NextStepConfiguration = new List<NextStepConfiguration>
                             {
                                 new NextStepConfiguration
                                 {
                                     BypassCondition = true,
                                     NextStepDefinitionId = "StepDefinition-Windscreen-Drivers-Permit-Upload"
                                 }
                             }
                         },
                         new StepDefinition
                         {
                             Id = "StepDefinition-Windscreen-IsTheInsured-False-Mapping",
                             Result = new NoneResult(),
                             DataMaps = new List<StepDataMap>
                             {
                                 new StepDataMap
                                 {
                                     Source = new DataSource
                                     {
                                         SourceType = DataSourceType.Constant,
                                         Key = "IsTheInsured",
                                         ConstantValue = false,
                                     },
                                     Target = new DataTarget
                                     {
                                         TargetType = DataTargetType.ConversationData,
                                         Key = "IsTheInsured"
                                     }
                                 }
                             },
                             Type = StepType.SequentialStep,
                             NextStepConfiguration = new List<NextStepConfiguration>
                             {
                                 new NextStepConfiguration
                                 {
                                     BypassCondition = true,
                                     NextStepDefinitionId = "StepDefinition-Windscreen-DriverDetails"
                                 }
                             }
                         },
                         new StepDefinition
                         {
                            Id = "StepDefinition-Windscreen-DriverDetails",
                            Result = new TextResult
                            {
                                Reply = new Reply
                                {
                                    Id = "Windscreen-Driver-Details-Reply",
                                    ConversationFlowDefinitionId = "ConversationFlowDefinition-1",
                                    StepDefinitionId = "StepDefinition-Windscreen-DriverDetails",
                                    Text = new LocaleText
                                    {
                                        { "en-TT", "Please provide details of the driver." },
                                    },
                                },
                                IsUserInputRequired = true,
                            },
                            Type = StepType.SequentialStep,
                            SkipConfiguration = new StepSkipConfiguration
                            {
                                EvaluationType = ConditionEvaluationType.AnyOneCanSatisfy,
                                Conditions = new List<StepFieldCondition>
                                {
                                    new StepFieldCondition
                                    {
                                        ComparisonType = ComparisonType.IsNotNull,
                                        FieldSource = new DataSource
                                        {
                                            Key = "IsTheInsured",
                                            SourceType = DataSourceType.ConversationData,
                                        },
                                    },
                                    new StepFieldCondition
                                    {
                                        ComparisonType = ComparisonType.IsNotNull,
                                        FieldSource = new DataSource
                                        {
                                            Key = "DriverFirstName",
                                            SourceType = DataSourceType.ConversationData,
                                        },
                                    }
                                }
                            },
                            NextStepConfiguration = new List<NextStepConfiguration>
                            {
                                new NextStepConfiguration
                                {
                                    BypassCondition = true,
                                    NextStepDefinitionId = "StepDefinition-Windscreen-Drivers-Permit-Upload",
                                    Condition = new StepFieldCondition
                                    {
                                        ComparisonType = ComparisonType.IsNotNull,
                                        FieldSource = new DataSource
                                        {
                                            Key = "DriverFirstName",
                                            PreviousStepDefinitionId = "StepDefinition-Windscreen-DriverDetails",
                                            SourceType = DataSourceType.ConversationData,
                                        },
                                        ValueType = FieldValueType.String,
                                    }
                                }
                            }
                         },
                         new StepDefinition
                         {
                             Id = "StepDefinition-Windscreen-Drivers-Permit-Upload",
                             Result = new FileUploadResult
                             {
                                 Reply = new Reply
                                 {
                                     Id = "Reply-4",
                                     ConversationFlowDefinitionId = "ConversationFlowDefinition-1",
                                     StepDefinitionId = "StepDefinition-Windscreen-Driver-Permit-Upload",
                                     Text = new LocaleText
                                     {
                                         { "en-TT", "Please upload the Driver's Permit." },
                                     },
                                 }
                             },
                             DataMaps = new List<StepDataMap>
                            {
                                new StepDataMap
                                {
                                    Source = new DataSource
                                    {
                                        SourceType = DataSourceType.StepActionResult,
                                        Key = "permitNumber",
                                    },
                                    Target = new DataTarget
                                    {
                                        TargetType = DataTargetType.ConversationData,
                                        Key = "DriverPermitNumber",
                                    }
                                },
                                 new StepDataMap
                                {
                                    Source = new DataSource
                                    {
                                        SourceType = DataSourceType.StepActionResult,
                                        Key = "firstName",
                                    },
                                    Target = new DataTarget
                                    {
                                        TargetType = DataTargetType.ConversationData,
                                        Key = "DriverFirstName",
                                    }
                                },
                                 new StepDataMap
                                {
                                    Source = new DataSource
                                    {
                                        SourceType = DataSourceType.StepActionResult,
                                        Key = "lastName",
                                    },
                                    Target = new DataTarget
                                    {
                                        TargetType = DataTargetType.ConversationData,
                                        Key = "DriverLastName",
                                    }
                                },
                                new StepDataMap
                                {
                                    Source = new DataSource
                                    {
                                        SourceType = DataSourceType.StepActionResult,
                                        Key = "class",
                                    },
                                    Target = new DataTarget
                                    {
                                        TargetType = DataTargetType.ConversationData,
                                        Key = "AllowedVehicleClass",
                                    }
                                },
                                 new StepDataMap
                                {
                                    Source = new DataSource
                                    {
                                        SourceType = DataSourceType.StepActionResult,
                                        Key = "issueDate",
                                    },
                                    Target = new DataTarget
                                    {
                                        TargetType = DataTargetType.ConversationData,
                                        Key = "DateOfFirstIssue",
                                    }
                                },
                                new StepDataMap
                                {
                                    Source = new DataSource
                                    {
                                        SourceType = DataSourceType.StepActionResult,
                                        Key = "dateOfPayment",
                                    },
                                    Target = new DataTarget
                                    {
                                        TargetType = DataTargetType.ConversationData,
                                        Key = "DateOfRenewal",
                                    }
                                },
                                new StepDataMap
                                {
                                    Source = new DataSource
                                    {
                                        SourceType = DataSourceType.StepActionResult,
                                        Key = "expiryDate",
                                    },
                                    Target = new DataTarget
                                    {
                                        TargetType = DataTargetType.ConversationData,
                                        Key = "DateOfExpiry",
                                    }
                                },
                                new StepDataMap
                                {
                                    Source = new DataSource
                                    {
                                        SourceType = DataSourceType.StepActionResult,
                                        Key = "sex",
                                    },
                                    Target = new DataTarget
                                    {
                                        TargetType = DataTargetType.ConversationData,
                                        Key = "DriverSex",
                                    },
                                },
                                new StepDataMap
                                {
                                    Source = new DataSource
                                    {
                                        SourceType = DataSourceType.StepActionResult,
                                        Key = "dateOfBirth",
                                    },
                                    Target = new DataTarget
                                    {
                                        TargetType = DataTargetType.ConversationData,
                                        Key = "DriverDateOfBirth",
                                    },
                                },
                                new StepDataMap
                                {
                                    Source = new DataSource
                                    {
                                        SourceType = DataSourceType.StepActionResult,
                                        Key = "permitNumberSuffix",
                                    },
                                    Target = new DataTarget
                                    {
                                        TargetType = DataTargetType.ConversationData,
                                        Key = "DriverPermitNumberSuffix",
                                    }
                                },
                            },
                             Action = new ApiRequestAction
                            {
                                Status = StepActionStatus.NotStarted,
                                Configuration = new ApiRequestActionConfiguration
                                {
                                    Request = new Request
                                    {
                                        Headers = new Dictionary<string, string>
                                        {
                                            { "Content-Type", "application/json" },
                                        }
                                    },
                                    EntityMaps = new List<ApiRequestActionEntityMap>
                                    {
                                        new ApiRequestActionEntityMap
                                        {
                                            Source = new DataSource
                                             {
                                                 SourceType = DataSourceType.PreviousStepActionResult,
                                                 PreviousStepDefinitionId = "StepDefinition-Urls-Init",
                                                 Key = "OcrApiUrl",
                                             },
                                             Target = new ApiRequestActionTargetEntity
                                             {
                                                 Type = ApiRequestActionTargetEntityType.Url,
                                             },
                                        },
                                        new ApiRequestActionEntityMap
                                        {
                                            Source = new DataSource
                                            {
                                                SourceType = DataSourceType.StepInput,
                                                Key = "[0].ContentUrl",
                                            },
                                            Target = new ApiRequestActionTargetEntity
                                            {
                                                Key = "licenseUrl",
                                                Type = ApiRequestActionTargetEntityType.Params,
                                            }
                                        },
                                    },
                                }
                            },
                             Type = StepType.SequentialStep,
                             SkipConfiguration = new StepSkipConfiguration
                            {
                                EvaluationType = ConditionEvaluationType.AnyOneCanSatisfy,
                                Conditions = new List<StepFieldCondition>
                                {
                                    new StepFieldCondition
                                    {
                                        ComparisonType = ComparisonType.IsEqualTo,
                                        ValueToCompare = "Skip",
                                        ValueType = FieldValueType.String,
                                        FieldSource = new DataSource
                                        {
                                            SourceType = DataSourceType.StepInput,
                                        }
                                    },
                                    new StepFieldCondition
                                    {
                                        ComparisonType = ComparisonType.IsNotNull,
                                        FieldSource = new DataSource
                                        {
                                            Key = "DriverPermitNumber",
                                            SourceType = DataSourceType.ConversationData,
                                        },
                                    },
                                    new StepFieldCondition
                                    {
                                        ComparisonType = ComparisonType.IsNotNull,
                                        FieldSource = new DataSource
                                        {
                                            Key = "AllowedVehicleClass",
                                            SourceType = DataSourceType.ConversationData,
                                        },
                                    },
                                    new StepFieldCondition
                                    {
                                        ComparisonType = ComparisonType.IsNotNull,
                                        FieldSource = new DataSource
                                        {
                                            Key = "DateOfFirstIssue",
                                            SourceType = DataSourceType.ConversationData,
                                        },
                                    },
                                    new StepFieldCondition
                                    {
                                        ComparisonType = ComparisonType.IsNotNull,
                                        FieldSource = new DataSource
                                        {
                                            Key = "DateOfRenewal",
                                            SourceType = DataSourceType.ConversationData,
                                        },
                                    },
                                    new StepFieldCondition
                                    {
                                        ComparisonType = ComparisonType.IsNotNull,
                                        FieldSource = new DataSource
                                        {
                                            Key = "DateOfExpiry",
                                            SourceType = DataSourceType.ConversationData,
                                        },
                                    },
                                }
                            },
                             NextStepConfiguration = new List<NextStepConfiguration>
                             {
                                 new NextStepConfiguration
                                 {
                                     NextStepDefinitionId = "StepDefinition-Windscreen-PermitUpload-FileUploadAction",
                                     Condition = new StepFieldCondition
                                     {
                                         ComparisonType = ComparisonType.IsEqualTo,
                                         FieldSource = new DataSource
                                         {
                                             SourceType = DataSourceType.StepActionStatus,
                                         },
                                         ValueType = FieldValueType.Enum,
                                         ValueToCompare = StepActionStatus.CompletedSuccessfully,
                                     }
                                 },
                                 new NextStepConfiguration
                                 {
                                     NextStepDefinitionId = "StepDefinition-Windscreen-PermitUpload-FileUploadAction",
                                     Condition = new StepFieldCondition
                                     {
                                         ComparisonType = ComparisonType.IsEqualTo,
                                         FieldSource = new DataSource
                                         {
                                             SourceType = DataSourceType.StepActionStatus,
                                         },
                                         ValueType = FieldValueType.Enum,
                                         ValueToCompare = StepActionStatus.CompletedUnsuccessfully, // TODO: Handle conversion from string to enum (Priority 2).
                                     }
                                 },
                                 new NextStepConfiguration
                                 {
                                     NextStepDefinitionId = "StepDefinition-Windscreen-Third-Party-Damage-Count",
                                     Condition = new StepFieldCondition
                                     {
                                         ComparisonType = ComparisonType.IsEqualTo,
                                         FieldSource = new DataSource
                                         {
                                             SourceType = DataSourceType.StepExecutionStatus,
                                         },
                                         ValueType = FieldValueType.Enum,
                                         ValueToCompare = StepExecutionStatus.Skipped,
                                     },
                                 },
                                 new NextStepConfiguration
                                 {
                                     NextStepDefinitionId = "StepDefinition-Windscreen-PermitUpload-FileUploadAction",
                                     Condition = new StepFieldCondition
                                     {
                                         ComparisonType = ComparisonType.IsNull,
                                         FieldSource = new DataSource
                                         {
                                             Key = "permitNumber",
                                             SourceType = DataSourceType.StepActionResult,
                                         },
                                         ValueType = FieldValueType.String,
                                     },
                                 },
                             }
                         },
                         new StepDefinition
                         {
                             Id = "StepDefinition-Windscreen-PermitUpload-FileUploadAction",
                             Type = StepType.SequentialStep,
                             Result = new NoneResult(),
                             Action = new FileUploadAction
                             {
                                 ShouldExecuteInBackground = true,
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
                                                 SourceType = DataSourceType.PreviousStepActionResult,
                                                  PreviousStepDefinitionId = "StepDefinition-Urls-Init",
                                                  Key = "BlobAccessTimeInDays",
                                             },
                                             Type = FileUploadEntityMapType.AccessTime,
                                         },
                                         new FileUploadEntityMap
                                         {
                                             Source = new DataSource
                                             {
                                                 SourceType = DataSourceType.LastExecutedStepInput,
                                                 DataType = DataSourceDataType.Value,
                                                 Key = "Name"
                                             },
                                             Type = FileUploadEntityMapType.FileName,
                                         },
                                         new FileUploadEntityMap
                                         {
                                             Source = new DataSource
                                             {
                                                 SourceType = DataSourceType.LastExecutedStepInput,
                                                 DataType = DataSourceDataType.Value,
                                                 Key = "ContentUrl"
                                             },
                                             Type = FileUploadEntityMapType.FileUrl,
                                         },
                                         new FileUploadEntityMap
                                         {
                                             Source = new DataSource
                                             {
                                                 SourceType = DataSourceType.LastExecutedStepInput,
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
                                     },
                                     SourceType = FileSourceType.Url,
                                     FileUploadTarget = new FileUploadTarget
                                     {
                                         Type = FileUploadTargetType.AzureBlobStorage,
                                     }
                                 },
                             },
                             NextStepConfiguration = new List<NextStepConfiguration>
                             {
                                 new NextStepConfiguration
                                 {
                                     NextStepDefinitionId = "StepDefinition-Windscreen-Drivers-Permit-Upload-Error",
                                     Condition = new StepFieldCondition
                                     {
                                         FieldSource = new DataSource
                                         {
                                             SourceType = DataSourceType.LastExecutedStepActionStatus,
                                         },
                                         ComparisonType = ComparisonType.IsEqualTo,
                                         ValueToCompare = StepActionStatus.CompletedUnsuccessfully,
                                         ValueType = FieldValueType.Enum,
                                     },
                                 },
                                 new NextStepConfiguration
                                 {
                                     NextStepDefinitionId = "StepDefinition-Windscreen-Third-Party-Damage-Count",
                                     BypassCondition = true,
                                 },
                             },
                         },
                         new StepDefinition
                         {
                             Id = "StepDefinition-Windscreen-Drivers-Permit-Upload-Error",
                             NextStepConfiguration = new List<NextStepConfiguration>
                             {
                                 new NextStepConfiguration
                                 {
                                     NextStepDefinitionId = "StepDefinition-Windscreen-Third-Party-Damage-Count",
                                     BypassCondition = true,
                                 },
                             },
                             Type = StepType.SequentialStep,
                             Result = new TextResult
                             {
                                 IsUserInputRequired = false,
                                 Reply = new Reply
                                 {
                                     Text = new LocaleText
                                     {
                                         // TODO: This can be mitigated when the control can be looped back to current or previous steps.
                                         { "en-TT", "An error occurred while scanning the driver's permit. Please fill in the details manually later." },
                                     },
                                 },
                             },
                         },
                         new StepDefinition
                         {
                            Id = "StepDefinition-Windscreen-Third-Party-Damage-Count",
                            Result = new NumberResult
                            {
                                Reply = new Reply
                                {
                                    Id = "Windscreen-Third-Party-Damage-Count-Reply",
                                    ConversationFlowDefinitionId = "ConversationFlowDefinition-1",
                                    StepDefinitionId = "StepDefinition-Windscreen-Third-Party-Damage-Count",
                                    Text = new LocaleText
                                    {
                                        { "en-TT", "How many other vehicles were involved in the accident? (Enter 0 for none)" },
                                    },
                                }
                            },
                            DataMaps = new List<StepDataMap>
                            {
                                //new StepDataMap
                                //{
                                //    Source = new StepDataSource
                                //    {
                                //        SourceType = StepDataSourceType.Unknown,
                                //        Key = "CountResult",
                                //    },
                                //    Target = new StepDataTarget
                                //    {
                                //        TargetType = StepDataTargetType.ConversationData,
                                //        TargetFieldKey = "HadThirdPartyDamage",
                                //    }
                                //},
                                new StepDataMap
                                {
                                    Source = new DataSource
                                    {
                                        SourceType = DataSourceType.StepInput,
                                        Key = "UserInput",
                                    },
                                    Target = new DataTarget
                                    {
                                        TargetType = DataTargetType.ConversationData,
                                        Key = "ThirdPartyDamageCount", //TODO: Manually add the count property
                                    }
                                }
                            },
                            Type = StepType.SequentialStep,
                            SkipConfiguration = new StepSkipConfiguration
                            {
                                EvaluationType = ConditionEvaluationType.AllMustSatisfy,
                                Conditions = new List<StepFieldCondition>
                                {
                                    new StepFieldCondition
                                    {
                                        ComparisonType = ComparisonType.IsNotNull,
                                        FieldSource = new DataSource
                                        {
                                            Key = "HadThirdPartyDamage",
                                            SourceType = DataSourceType.ConversationData,
                                        },
                                    },
                                    new StepFieldCondition
                                    {
                                        ComparisonType = ComparisonType.IsNotNull,
                                        FieldSource = new DataSource
                                        {
                                            Key = "ThirdPartyDamageCount",
                                            SourceType = DataSourceType.ConversationData,
                                        },
                                    }
                                }
                            },
                            NextStepConfiguration = new List<NextStepConfiguration>
                            {
                                new NextStepConfiguration
                                {
                                    NextStepDefinitionId = "StepDefinition-Windscreen-ThirdPartyDamage-PermitUpload",
                                    Condition = new StepFieldCondition
                                    {
                                        ComparisonType = ComparisonType.IsNotNull,
                                        FieldSource = new DataSource
                                        {
                                            Key = "ThirdPartyDamageCount",
                                            SourceType = DataSourceType.ConversationData,
                                        },
                                        ValueType = FieldValueType.Integer,
                                    },
                                },
                                new NextStepConfiguration
                                {
                                    NextStepDefinitionId = "StepDefinition-Windscreen-Damage-Image-Upload",
                                    Condition = new StepFieldCondition
                                    {
                                        ComparisonType = ComparisonType.IsGreaterThan,
                                        FieldSource = new DataSource
                                        {
                                            Key = "ThirdPartyDamageCount",
                                            SourceType = DataSourceType.ConversationData,
                                        },
                                        ValueType = FieldValueType.Integer,
                                        ValueToCompare = 1,
                                    }
                                },
                            }
                         },
                         new StepDefinition
                         {
                             Id = "StepDefinition-Windscreen-ThirdPartyDamage-PermitUpload",
                             SkipConfiguration = new StepSkipConfiguration
                             {
                                 EvaluationType = ConditionEvaluationType.AnyOneCanSatisfy,
                                 Conditions = new List<StepFieldCondition>
                                 {
                                     new StepFieldCondition
                                     {
                                         ComparisonType = ComparisonType.IsEqualTo,
                                         ValueToCompare = "Skip",
                                         ValueType = FieldValueType.String,
                                         FieldSource = new DataSource
                                         {
                                             SourceType = DataSourceType.StepInput,
                                         }
                                     },
                                     new StepFieldCondition
                                     {
                                         ComparisonType = ComparisonType.IsNull,
                                         FieldSource = new DataSource
                                         {
                                             SourceType = DataSourceType.ConversationData,
                                             Key = "ThirdPartyDamageCount",
                                         },
                                         ValueType = FieldValueType.Integer,
                                     },
                                     new StepFieldCondition
                                     {
                                         ComparisonType = ComparisonType.IsEqualTo,
                                         FieldSource = new DataSource
                                         {
                                             SourceType = DataSourceType.ConversationData,
                                             Key = "ThirdPartyDamageCount",
                                         },
                                         ValueToCompare = 0,
                                         ValueType = FieldValueType.Integer,
                                     },
                                     new StepFieldCondition
                                     {
                                         ComparisonType = ComparisonType.IsGreaterThan,
                                         FieldSource = new DataSource
                                         {
                                             SourceType = DataSourceType.ConversationData,
                                             Key = "ThirdPartyDamageCount",
                                         },
                                         ValueToCompare = 1,
                                         ValueType = FieldValueType.Integer,
                                     },
                                 },
                             },
                             Result = new FileUploadResult
                             {
                                 Reply = new Reply
                                {
                                    Id = "Windscreen-Third-Party-Drivers-License-Reply",
                                    ConversationFlowDefinitionId = "ConversationFlowDefinition-1",
                                    StepDefinitionId = "StepDefinition-Windscreen-ThirdPartyDamage-PermitUpload",
                                    Text = new LocaleText
                                    {
                                        { "en-TT", "Please upload third party Driver's Permit." },
                                    },
                                }
                             },
                             Action = new ApiRequestAction
                             {
                                Status = StepActionStatus.NotStarted,
                                Configuration = new ApiRequestActionConfiguration
                                {
                                    Request = new Request
                                    {
                                        Headers = new Dictionary<string, string>
                                        {
                                            { "Content-Type", "application/json" },
                                        }
                                    },
                                    EntityMaps = new List<ApiRequestActionEntityMap>
                                    {
                                        new ApiRequestActionEntityMap
                                        {
                                            Source = new DataSource
                                             {
                                                 SourceType = DataSourceType.PreviousStepActionResult,
                                                 PreviousStepDefinitionId = "StepDefinition-Urls-Init",
                                                 Key = "OcrApiUrl",
                                             },
                                             Target = new ApiRequestActionTargetEntity
                                             {
                                                 Type = ApiRequestActionTargetEntityType.Url,
                                             },
                                        },
                                        new ApiRequestActionEntityMap
                                        {
                                            Source = new DataSource
                                            {
                                                SourceType = DataSourceType.StepInput,
                                                Key = "[0].ContentUrl",
                                            },
                                            Target = new ApiRequestActionTargetEntity
                                            {
                                                Key = "licenseUrl",
                                                Type = ApiRequestActionTargetEntityType.Params,
                                            }
                                        }
                                    },
                                }
                             },
                             DataMaps = new List<StepDataMap>
                             {
                                 // TODO: These indices should also be dynamic using a placeholder like {index}
                                 new StepDataMap
                                 {
                                    Source = new DataSource
                                    {
                                        SourceType = DataSourceType.StepActionResult,
                                        Key = "firstName",
                                    },
                                    Target = new DataTarget
                                    {
                                        TargetType = DataTargetType.ConversationData,
                                        Key = "ThirdPartyDamage[0].ThirdPartyDamageDriverFirstName",
                                    }
                                 },
                                 new StepDataMap
                                 {
                                    Source = new DataSource
                                    {
                                        SourceType = DataSourceType.StepActionResult,
                                        Key = "lastName",
                                    },
                                    Target = new DataTarget
                                    {
                                        TargetType = DataTargetType.ConversationData,
                                        Key = "ThirdPartyDamage[0].ThirdPartyDamageDriverLastName",
                                    }
                                 },
                                new StepDataMap
                                {
                                    Source = new DataSource
                                    {
                                        SourceType = DataSourceType.StepActionResult,
                                        Key = "dateOfBirth",
                                    },
                                    Target = new DataTarget
                                    {
                                        TargetType = DataTargetType.ConversationData,
                                        Key = "ThirdPartyDamage[0].ThirdPartyDamageDriverDateOfBirth",
                                    },
                                },
                            },
                             Type = StepType.SequentialStep,
                             NextStepConfiguration = new List<NextStepConfiguration>
                             {
                                 new NextStepConfiguration
                                 {
                                     NextStepDefinitionId = "StepDefinition-Windscreen-ThirdPartyDamage-FileUploadAction",
                                     Condition = new StepFieldCondition
                                     {
                                         ComparisonType = ComparisonType.IsEqualTo,
                                         FieldSource = new DataSource
                                         {
                                             SourceType = DataSourceType.StepActionStatus,
                                         },
                                         ValueType = FieldValueType.Enum,
                                         ValueToCompare = StepActionStatus.CompletedSuccessfully,
                                     }
                                 },
                                 new NextStepConfiguration
                                 {
                                     NextStepDefinitionId = "StepDefinition-Windscreen-ThirdPartyDamage-FileUploadAction",
                                     Condition = new StepFieldCondition
                                     {
                                         ComparisonType = ComparisonType.IsEqualTo,
                                         FieldSource = new DataSource
                                         {
                                             SourceType = DataSourceType.StepActionStatus,
                                         },
                                         ValueType = FieldValueType.Enum,
                                         ValueToCompare = StepActionStatus.CompletedUnsuccessfully, // TODO: Handle conversion from string to enum (Priority 2).
                                     }
                                 },
                                 new NextStepConfiguration
                                 {
                                     NextStepDefinitionId = "StepDefinition-Windscreen-Damage-Image-Upload",
                                     Condition = new StepFieldCondition
                                     {
                                         ComparisonType = ComparisonType.IsEqualTo,
                                         FieldSource = new DataSource
                                         {
                                             SourceType = DataSourceType.StepExecutionStatus,
                                         },
                                         ValueType = FieldValueType.Enum,
                                         ValueToCompare = StepExecutionStatus.Skipped,
                                     },
                                 },
                                 new NextStepConfiguration
                                 {
                                     NextStepDefinitionId = "StepDefinition-Windscreen-ThirdPartyDamage-FileUploadAction",
                                     Condition = new StepFieldCondition
                                     {
                                         ComparisonType = ComparisonType.IsNull,
                                         FieldSource = new DataSource
                                         {
                                             Key = "firstName",
                                             SourceType = DataSourceType.StepActionResult,
                                         },
                                         ValueType = FieldValueType.String,
                                     }
                                 },
                             }
                         },
                         new StepDefinition
                         {
                             Id = "StepDefinition-Windscreen-ThirdPartyDamage-FileUploadAction",
                             Type = StepType.SequentialStep,
                             Result = new NoneResult(),
                             Action = new FileUploadAction
                             {
                                 ShouldExecuteInBackground = true,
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
                                                 SourceType = DataSourceType.PreviousStepActionResult,
                                                  PreviousStepDefinitionId = "StepDefinition-Urls-Init",
                                                  Key = "BlobAccessTimeInDays",
                                             },
                                             Type = FileUploadEntityMapType.AccessTime,
                                         },
                                         new FileUploadEntityMap
                                         {
                                             Source = new DataSource
                                             {
                                                 SourceType = DataSourceType.LastExecutedStepInput,
                                                 DataType = DataSourceDataType.Value,
                                                 Key = "Name"
                                             },
                                             Type = FileUploadEntityMapType.FileName,
                                         },
                                         new FileUploadEntityMap
                                         {
                                             Source = new DataSource
                                             {
                                                 SourceType = DataSourceType.LastExecutedStepInput,
                                                 DataType = DataSourceDataType.Value,
                                                 Key = "ContentUrl"
                                             },
                                             Type = FileUploadEntityMapType.FileUrl,
                                         },
                                         new FileUploadEntityMap
                                         {
                                             Source = new DataSource
                                             {
                                                 SourceType = DataSourceType.LastExecutedStepInput,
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
                                     },
                                     SourceType = FileSourceType.Url,
                                     FileUploadTarget = new FileUploadTarget
                                     {
                                         Type = FileUploadTargetType.AzureBlobStorage,
                                     }
                                 },
                             },
                             NextStepConfiguration = new List<NextStepConfiguration>
                             {
                                 new NextStepConfiguration
                                 {
                                     NextStepDefinitionId = "StepDefinition-Windscreen-ThirdPartyDamage-PermitUpload-Error",
                                     Condition = new StepFieldCondition
                                     {
                                         FieldSource = new DataSource
                                         {
                                             SourceType = DataSourceType.LastExecutedStepActionStatus,
                                         },
                                         ComparisonType = ComparisonType.IsEqualTo,
                                         ValueToCompare = StepActionStatus.CompletedUnsuccessfully,
                                         ValueType = FieldValueType.Enum,
                                     },
                                 },
                                 new NextStepConfiguration
                                 {
                                     NextStepDefinitionId = "StepDefinition-Windscreen-Damage-Image-Upload",
                                     BypassCondition = true,
                                 },
                             },
                         },
                         new StepDefinition
                         {
                             Id = "StepDefinition-Windscreen-ThirdPartyDamage-PermitUpload-Error",
                             NextStepConfiguration = new List<NextStepConfiguration>
                             {
                                 new NextStepConfiguration
                                 {
                                     NextStepDefinitionId = "StepDefinition-Windscreen-Damage-Image-Upload",
                                     BypassCondition = true,
                                 },
                             },
                             Type = StepType.SequentialStep,
                             Result = new TextResult
                             {
                                 IsUserInputRequired = false,
                                 Reply = new Reply
                                 {
                                     Text = new LocaleText
                                     {
                                         // TODO: This can be mitigated when the control can be looped back to current or previous steps.
                                         { "en-TT", "An error occurred while scanning the driver's permit. Please fill in the details manually later." },
                                     },
                                 },
                             },
                         },
                         new StepDefinition
                         {
                            Id = "StepDefinition-Windscreen-Damage-Image-Upload",
                            Result = new FileUploadResult
                            {
                                Reply = new Reply
                                {
                                    Id = "Windscreen-Damage-Image-Upload-Reply",
                                    ConversationFlowDefinitionId = "ConversationFlowDefinition-1",
                                    StepDefinitionId = "StepDefinition-Windscreen-Damage-Image-Upload",
                                    Text = new LocaleText
                                    {
                                        { "en-TT", "Please upload image of the Damage on Windshield." },
                                    },
                                }
                            },
                            Type = StepType.SequentialStep,
                            NextStepConfiguration = new List<NextStepConfiguration>
                            {
                                new NextStepConfiguration
                                {
                                    BypassCondition = true,
                                    NextStepDefinitionId = "StepDefinition-Windscreen-Damage-Image-Upload-FileUploadAction",
                                }
                            }
                         },
                         new StepDefinition
                         {
                             Id = "StepDefinition-Windscreen-Damage-Image-Upload-FileUploadAction",
                             Type = StepType.SequentialStep,
                             Result = new NoneResult(),
                             Action = new FileUploadAction
                             {
                                 ShouldExecuteInBackground = true,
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
                                                 SourceType = DataSourceType.PreviousStepActionResult,
                                                  PreviousStepDefinitionId = "StepDefinition-Urls-Init",
                                                  Key = "BlobAccessTimeInDays",
                                             },
                                             Type = FileUploadEntityMapType.AccessTime,
                                         },
                                         new FileUploadEntityMap
                                         {
                                             Source = new DataSource
                                             {
                                                 SourceType = DataSourceType.LastExecutedStepInput,
                                                 DataType = DataSourceDataType.Value,
                                                 Key = "Name"
                                             },
                                             Type = FileUploadEntityMapType.FileName,
                                         },
                                         new FileUploadEntityMap
                                         {
                                             Source = new DataSource
                                             {
                                                 SourceType = DataSourceType.LastExecutedStepInput,
                                                 DataType = DataSourceDataType.Value,
                                                 Key = "ContentUrl"
                                             },
                                             Type = FileUploadEntityMapType.FileUrl,
                                         },
                                         new FileUploadEntityMap
                                         {
                                             Source = new DataSource
                                             {
                                                 SourceType = DataSourceType.LastExecutedStepInput,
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
                                     },
                                     SourceType = FileSourceType.Url,
                                     FileUploadTarget = new FileUploadTarget
                                     {
                                         Type = FileUploadTargetType.AzureBlobStorage,
                                     }
                                 },
                             },
                             NextStepConfiguration = new List<NextStepConfiguration>
                             {
                                 new NextStepConfiguration
                                 {
                                     NextStepDefinitionId = "StepDefinition-Template-Generation",
                                     BypassCondition = true,
                                 },
                             },
                         },
                         new StepDefinition
                         {
                             Id = "StepDefinition-HomeClaim-TypeMapping",
                             Result = new NoneResult(),
                             DataMaps = new List<StepDataMap>
                             {
                                 new StepDataMap
                                 {
                                     Source = new DataSource
                                     {
                                         SourceType = DataSourceType.Constant,
                                         ConstantValue = "home",
                                     },
                                     Target = new DataTarget
                                     {
                                         TargetType = DataTargetType.ConversationData,
                                         Key = "Type"
                                     }
                                 },
                                 new StepDataMap
                                 {
                                     Source = new DataSource
                                     {
                                         SourceType = DataSourceType.Constant,
                                         ConstantValue = "Private",
                                     },
                                     Target = new DataTarget
                                     {
                                         TargetType = DataTargetType.ConversationData,
                                         Key = "SubType"
                                     }
                                 },
                                 new StepDataMap
                                 {
                                     Source = new DataSource
                                     {
                                         SourceType = DataSourceType.Constant,
                                         ConstantValue = "Home Claim"
                                     },
                                     Target = new DataTarget
                                     {
                                         TargetType = DataTargetType.ConversationData,
                                         Key = "ClaimType"
                                     }
                                 },
                             },
                             Type = StepType.SequentialStep,
                             NextStepConfiguration = new List<NextStepConfiguration>
                             {
                                 new NextStepConfiguration
                                 {
                                     NextStepDefinitionId = "StepDefinition-HomeClaim-PolicyNumberInput",
                                     BypassCondition = true,
                                 }
                             }
                         },
                         //new StepDefinition
                         //{
                         //    Id = "StepDefinition-HomeClaim-PolicyNumberFetching",
                         //    Action = new ApiRequestAction
                         //    {
                         //        Configuration = new ApiRequestActionConfiguration
                         //        {
                         //            Request = new Request
                         //            {
                         //                Url = "",      //TODO : Add the respective url for fetching Policy Numbers
                         //                Headers = new Dictionary<string, string>
                         //                {
                         //                    { "Content-Type", "application/json" },
                         //                }
                         //            },
                         //            EntityMaps = new List<ApiRequestActionEntityMap>
                         //            {
                         //                new ApiRequestActionEntityMap
                         //                {
                         //                    Source = new DataSource
                         //                    {
                         //                        SourceType = DataSourceType.ConversationData,
                         //                        Key = "",     //TODO : Add the respective property key for fetching Policy Numbers
                         //                    },
                         //                    Target = new ApiRequestActionTargetEntity
                         //                    {
                         //                        Key = "",     //TODO : Add the respective Key for Policy Number Api Request Target
                         //                        Type = ApiRequestActionTargetEntityType.Params,
                         //                    }
                         //                }
                         //            }
                         //        }
                         //    },
                         //    Result = new NoneResult(),
                         //    SkipConfiguration = new StepSkipConfiguration
                         //    {
                         //        EvaluationType = ConditionEvaluationType.AnyOneCanSatisfy,
                         //        Conditions = new List<StepFieldCondition>
                         //        {
                         //            new StepFieldCondition
                         //            {
                         //                ComparisonType = ComparisonType.IsNotNull,
                         //                FieldSource = new DataSource
                         //                {
                         //                    Key = "PolicyNo",
                         //                    SourceType = DataSourceType.ConversationData,
                         //                },
                         //            },
                         //        }
                         //    },
                         //    NextStepConfiguration = new List<NextStepConfiguration>
                         //    {
                         //        new NextStepConfiguration
                         //        {
                         //            NextStepDefinitionId = "StepDefinition-HomeClaim-DateTimeOfLoss",
                         //            Condition = new StepFieldCondition
                         //            {
                         //                ComparisonType = ComparisonType.IsNotNull,
                         //                FieldSource = new DataSource
                         //                {
                         //                    Key = "PolicyNo",
                         //                    SourceType = DataSourceType.ConversationData,
                         //                },
                         //                ValueType = FieldValueType.String,
                         //            }
                         //        },
                         //        new NextStepConfiguration
                         //        {
                         //            NextStepDefinitionId = "StepDefinition-HomeClaim-PolicyNumberInput",
                         //            Condition = new StepFieldCondition
                         //            {
                         //                ComparisonType = ComparisonType.IsCollectionEmpty,
                         //                FieldSource = new DataSource
                         //                {
                         //                    SourceType = DataSourceType.StepActionResult,
                         //                    Key = "PolicyNumbers",
                         //                    UseSourceObject = true,
                         //                }
                         //            }
                         //        },
                         //        new NextStepConfiguration
                         //        {
                         //            NextStepDefinitionId = "StepDefinition-HomeClaim-PolicyNumberSelection",
                         //            Condition = new StepFieldCondition
                         //            {
                         //                ComparisonType = ComparisonType.IsCollectionNotEmpty,
                         //                FieldSource = new DataSource
                         //                {
                         //                    SourceType = DataSourceType.StepActionResult,
                         //                    Key = "PolicyNumbers",
                         //                    UseSourceObject = true,
                         //                }
                         //            }
                         //        }
                         //    },
                         //    DataMaps = new List<StepDataMap>
                         //    {
                         //        new StepDataMap
                         //        {
                         //            Type = DataMapType.CollectionValuesToButtonControls,
                         //            Source = new DataSource
                         //            {
                         //                SourceType = DataSourceType.StepActionResult,
                         //                Key = "PolicyNumbers[{index}].number", //TODO : This should change according to API Response
                         //                DataType = DataSourceDataType.Value,
                         //            },
                         //            Target = new DataTarget
                         //            {
                         //                TargetType = DataTargetType.NextStepResult,
                         //                StepDefinitionId = "StepDefinition-HomeClaim-PolicyNumberSelection",
                         //            },
                         //        }
                         //    },
                         //},
                         new StepDefinition
                         {
                             Id = "StepDefinition-HomeClaim-PolicyNumberInput",
                             Result = new TextResult
                             {
                                 Reply = new Reply
                                 {
                                     Id = "Reply-HomeClaim-PolicyNumberInput",
                                     ConversationFlowDefinitionId = "ConversationFlowDefinition-1",
                                     StepDefinitionId = "StepDefinition-HomeClaim-PolicyNumberInput",
                                     Text = new LocaleText
                                     {
                                         { "en-TT", "Please enter your Policy Number (eg. XXFHO1234567)" }
                                     },
                                 },
                                 IsUserInputRequired = true,
                             },
                             DataMaps = new List<StepDataMap>
                             {
                                 new StepDataMap
                                 {
                                     Source = new DataSource
                                     {
                                         SourceType = DataSourceType.StepInput,
                                         Key = "UserInput",
                                     },
                                     Target = new DataTarget
                                     {
                                         TargetType = DataTargetType.ConversationData,
                                         Key = "PolicyNo"
                                     }
                                 }
                             },
                             Type = StepType.SequentialStep,
                             SkipConfiguration = new StepSkipConfiguration
                             {
                                 EvaluationType = ConditionEvaluationType.AnyOneCanSatisfy,
                                 Conditions = new List<StepFieldCondition>
                                 {
                                     new StepFieldCondition
                                     {
                                         ComparisonType = ComparisonType.IsNotNull,
                                         ValueType = FieldValueType.String,
                                         FieldSource = new DataSource
                                         {
                                             Key = "PolicyNo",
                                             SourceType = DataSourceType.ConversationData,
                                         },
                                     },
                                 }
                             },
                             NextStepConfiguration = new List<NextStepConfiguration>
                             {
                                 new NextStepConfiguration
                                 {
                                     BypassCondition = true,
                                     NextStepDefinitionId = "StepDefinition-HomeClaim-DateTimeOfLoss"
                                 }
                             }
                         },
                         //new StepDefinition
                         //{
                         //    Id = "StepDefiniton-HomeClaim-PolicyNumberSelection",
                         //    Result = new ButtonMenuResult
                         //    {
                         //        Reply = new Reply
                         //        {
                         //            Id = "Reply-HomeClaim-PolicyNumberSelection",
                         //            ConversationFlowDefinitionId = "ConversationFlowDefiniton-1",
                         //            StepDefinitionId = "StepDefinition-HomeClaim-PolicyNumberSelection",
                         //            Text = new LocaleText
                         //            {
                         //                { "en-TT", "Please select the Policy Number for which you would like to make the claim on" }
                         //            },
                         //        },
                         //        Buttons = new List<Button>
                         //        {

                         //        }
                         //    },
                         //    Type = StepType.SequentialStep,
                         //    DataMaps = new List<StepDataMap>
                         //    {
                         //        new StepDataMap
                         //        {
                         //            Type = DataMapType.ValueToValue,
                         //            Source = new DataSource
                         //            {
                         //                SourceType = DataSourceType.StepInput,
                         //            },
                         //            Target = new DataTarget
                         //            {
                         //                Key = "PolicyNo",
                         //                TargetType = DataTargetType.ConversationData,
                         //            },
                         //        },
                         //    },
                         //    SkipConfiguration = new StepSkipConfiguration
                         //    {
                         //        EvaluationType = ConditionEvaluationType.AnyOneCanSatisfy,
                         //        Conditions = new List<StepFieldCondition>
                         //        {
                         //            new StepFieldCondition
                         //            {
                         //                ComparisonType = ComparisonType.IsNotNull,
                         //                FieldSource = new DataSource
                         //                {
                         //                    Key = "PolicyNo",
                         //                    SourceType = DataSourceType.ConversationData,
                         //                },
                         //            },
                         //        }
                         //    },
                         //    NextStepConfiguration = new List<NextStepConfiguration>
                         //    {
                         //        new NextStepConfiguration
                         //        {
                         //            BypassCondition = true,
                         //            NextStepDefinitionId = "StepDefinition-HomeClaim-DateTimeOfLoss"
                         //        }
                         //    }
                         //},
                         new StepDefinition
                         {
                            Id = "StepDefinition-HomeClaim-DateTimeOfLoss",
                            Result = new DateTimeResult
                            {
                                Reply = new Reply
                                {
                                    Id = "Reply-HomeClaim-DateTimeOfLoss",
                                    ConversationFlowDefinitionId = "ConversationFlowDefinition-1",
                                    StepDefinitionId = "StepDefinition-HomeClaim-DateTimeOfLoss",
                                    Text = new LocaleText
                                    {
                                        { "en-TT", "Please Select the Date of Incident" },
                                    },
                                }
                            },
                            DataMaps = new List<StepDataMap>
                            {
                                new StepDataMap
                                {
                                    Source = new DataSource
                                    {
                                        SourceType = DataSourceType.StepInput,
                                        Key = "UserInput",
                                    },
                                    Target = new DataTarget
                                    {
                                        TargetType = DataTargetType.ConversationData,
                                        Key = "DateTimeOfLoss",
                                    }
                                }
                            },
                            Type = StepType.SequentialStep,
                            SkipConfiguration = new StepSkipConfiguration
                            {
                                EvaluationType = ConditionEvaluationType.AllMustSatisfy,
                                Conditions = new List<StepFieldCondition>
                                {
                                    new StepFieldCondition
                                    {
                                        ComparisonType = ComparisonType.IsNotNull,
                                        FieldSource = new DataSource
                                        {
                                            Key = "DateTimeOfLoss",
                                            SourceType = DataSourceType.ConversationData,
                                        },
                                    }
                                }
                            },
                            NextStepConfiguration = new List<NextStepConfiguration>
                            {
                                new NextStepConfiguration
                                {
                                    NextStepDefinitionId = "StepDefinition-HomeClaim-LocationFetching-APIParamsInit",
                                    Condition = new StepFieldCondition
                                    {
                                        ComparisonType = ComparisonType.IsNotNull,
                                        FieldSource = new DataSource
                                        {
                                            Key = "DateTimeOfLoss",
                                            SourceType = DataSourceType.ConversationData,
                                        },
                                        ValueType = FieldValueType.String,
                                    }
                                }
                            }
                         },
                         new StepDefinition
                         {
                             Id = "StepDefinition-HomeClaim-LocationFetching-APIParamsInit",
                             Action = new TemplateGenerationAction
                             {
                                 Configuration = new TemplateGenerationActionConfiguration
                                 {
                                     Template = @"
                                     {
                                        'LocationUrl': '{{BaseUrl}}/account-services/policies/home/{{PolicyNo}}/insured-properties',
                                     }",
                                     ShouldGenerateObject = true,
                                     DataSources = new List<TemplateDataSource>
                                     {
                                         new TemplateDataSource
                                         {
                                             DataSource = new DataSource
                                             {
                                                 Key = "BaseUrl",
                                                 SourceType = DataSourceType.InitialData,
                                             },
                                         },
                                         new TemplateDataSource
                                         {
                                             DataSource = new DataSource
                                             {
                                                 Key = "PolicyNo",
                                                 SourceType = DataSourceType.ConversationData,
                                             }
                                         }
                                     },
                                 },
                             },
                             Type = StepType.SequentialStep,
                             Result = new NoneResult(),
                             NextStepConfiguration = new List<NextStepConfiguration>
                             {
                                 new NextStepConfiguration
                                 {
                                     BypassCondition = true,
                                     NextStepDefinitionId = "StepDefinition-HomeClaim-LocationFetching",
                                 },
                             },
                         },
                         new StepDefinition
                         {
                             Id = "StepDefinition-HomeClaim-LocationFetching",
                             Action = new ApiRequestAction
                             {
                                 Configuration = new ApiRequestActionConfiguration
                                 {
                                     Request = new Request
                                     {
                                         Headers = new Dictionary<string, string>
                                         {
                                             { "Content-Type", "application/json" },
                                         }
                                     },
                                     EntityMaps = new List<ApiRequestActionEntityMap>
                                     {
                                         new ApiRequestActionEntityMap
                                         {
                                             Source = new DataSource
                                             {
                                                 SourceType = DataSourceType.ConversationData,
                                                 Key = "DateTimeOfLoss",
                                                 TransformConfiguration = new DataTransformConfiguration
                                                 {
                                                     Arguments = new List<object> { "yyyy'-'MM'-'dd'T'HH':'mm':'ss'.'fff'Z'" },
                                                     OutputType = FieldValueType.String,
                                                     Type = DataTransformOperationType.DateTimeToString,
                                                 },
                                             },
                                             Target = new ApiRequestActionTargetEntity
                                             {
                                                 Key = "dateOfLoss",
                                                 Type = ApiRequestActionTargetEntityType.Params,
                                             }
                                         },
                                         new ApiRequestActionEntityMap
                                         {
                                             Source = new DataSource
                                             {
                                                 SourceType = DataSourceType.PreviousStepActionResult,
                                                 PreviousStepDefinitionId = "StepDefinition-HomeClaim-LocationFetching-APIParamsInit",
                                                 Key = "LocationUrl",
                                             },
                                             Target = new ApiRequestActionTargetEntity
                                             {
                                                 Type = ApiRequestActionTargetEntityType.Url
                                             },
                                         },
                                         //new ApiRequestActionEntityMap
                                         //{
                                         //    Source = new DataSource
                                         //    {
                                         //        SourceType = DataSourceType.InitialData,
                                         //        Key = "UserData.UserType",
                                         //    },
                                         //    Target = new ApiRequestActionTargetEntity
                                         //    {
                                         //        Key = "usertype",
                                         //        Type = ApiRequestActionTargetEntityType.Headers,
                                         //    },
                                         //},
                                         new ApiRequestActionEntityMap
                                         {
                                             Source = new DataSource
                                             {
                                                 Key = "SubscriptionKey",
                                                 SourceType = DataSourceType.InitialData,
                                             },
                                             Target = new ApiRequestActionTargetEntity
                                             {
                                                 Key = "Ocp-Apim-Subscription-Key",
                                                 Type = ApiRequestActionTargetEntityType.Headers,
                                             },
                                         },
                                         new ApiRequestActionEntityMap
                                         {
                                             Source = new DataSource
                                             {
                                                 SourceType = DataSourceType.InitialData,
                                                 Key = "ReCaptchaClientId",
                                             },
                                             Target = new ApiRequestActionTargetEntity
                                             {
                                                 Key = "client-id",
                                                 Type = ApiRequestActionTargetEntityType.Headers,
                                             }
                                         },
                                         new ApiRequestActionEntityMap
                                         {
                                             Source = new DataSource
                                             {
                                                 SourceType = DataSourceType.InitialData,
                                                 Key = "ReCaptchaApiKey"
                                             },
                                             Target = new ApiRequestActionTargetEntity
                                             {
                                                 Key = "api-key",
                                                 Type = ApiRequestActionTargetEntityType.Headers
                                             }
                                         },
                                         //new ApiRequestActionEntityMap
                                         //{
                                         //    Source = new DataSource
                                         //    {
                                         //        SourceType = DataSourceType.InitialData,
                                         //        Key = "UserData.IsAgentString",
                                         //    },
                                         //    Target = new ApiRequestActionTargetEntity
                                         //    {
                                         //        Key = "isagent",
                                         //        Type = ApiRequestActionTargetEntityType.Headers,
                                         //    },
                                         //},
                                         //new ApiRequestActionEntityMap
                                         //{
                                         //    Source = new DataSource
                                         //    {
                                         //        SourceType = DataSourceType.Constant,
                                         //        ConstantValue = "TTO",
                                         //    },
                                         //    Target = new ApiRequestActionTargetEntity
                                         //    {
                                         //        Key = "territory",
                                         //        Type = ApiRequestActionTargetEntityType.Headers,
                                         //    },
                                         //},
                                     },
                                 }
                             },
                             Result = new NoneResult(),
                             SkipConfiguration = new StepSkipConfiguration
                             {
                                 EvaluationType = ConditionEvaluationType.AnyOneCanSatisfy,
                                 Conditions = new List<StepFieldCondition>
                                 {
                                     new StepFieldCondition
                                     {
                                         ComparisonType = ComparisonType.IsNotNull,
                                         FieldSource = new DataSource
                                         {
                                             Key = "LocationOfLoss",
                                             SourceType = DataSourceType.ConversationData,
                                         },
                                     },
                                 }
                             },
                             NextStepConfiguration = new List<NextStepConfiguration>
                             {
                                 new NextStepConfiguration
                                 {
                                     NextStepDefinitionId = "StepDefinition-HomeClaim-CauseOfLoss",
                                     Condition = new StepFieldCondition
                                     {
                                         ComparisonType = ComparisonType.IsNotNull,
                                         FieldSource = new DataSource
                                         {
                                             Key = "LocationOfLoss",
                                             SourceType = DataSourceType.ConversationData,
                                         },
                                         ValueType = FieldValueType.String,
                                     }
                                 },
                                 new NextStepConfiguration
                                 {
                                     NextStepDefinitionId = "StepDefinition-HomeClaim-LocationValidation",
                                     Condition = new StepFieldCondition
                                     {
                                         ComparisonType = ComparisonType.IsCollectionEmpty,
                                         FieldSource = new DataSource
                                         {
                                             SourceType = DataSourceType.ConversationData,
                                             Key = "Locations",
                                             UseSourceObject = true,
                                         }
                                     }
                                 },
                                 new NextStepConfiguration
                                 {
                                     NextStepDefinitionId = "StepDefinition-HomeClaim-LocationSelection",
                                     Condition = new StepFieldCondition
                                     {
                                         ComparisonType = ComparisonType.IsCollectionNotEmpty,
                                         FieldSource = new DataSource
                                         {
                                             SourceType = DataSourceType.ConversationData,
                                             Key = "Locations",
                                             UseSourceObject = true,
                                         }
                                     }
                                 }
                             },
                             DataMaps = new List<StepDataMap>
                             {
                                 new StepDataMap
                                 {
                                     Type = DataMapType.CollectionValuesToButtonControls,
                                     Source = new DataSource
                                     {
                                         SourceType = DataSourceType.StepActionResult,
                                         Key = "payload.locations.address",
                                         DataType = DataSourceDataType.Value,
                                     },
                                     Target = new DataTarget
                                     {
                                         TargetType = DataTargetType.NextStepResult,
                                         StepDefinitionId = "StepDefinition-HomeClaim-LocationSelection",
                                     },
                                 },
                                 new StepDataMap
                                 {
                                     Type = DataMapType.CollectionToValue,
                                     Source = new DataSource
                                     {
                                         SourceType = DataSourceType.StepActionResult,
                                         Key = "payload.locations.address",
                                         DataType = DataSourceDataType.Value,
                                     },
                                     Target = new DataTarget
                                     {
                                         TargetType = DataTargetType.ConversationData,
                                         Key = "Locations",
                                     }
                                 },
                             },
                         },
                         new StepDefinition
                         {
                             Id = "StepDefinition-HomeClaim-LocationValidation",
                             Result = new TextResult
                             {
                                 Reply = new Reply
                                 {
                                    Id = "Reply-HomeClaim-ReplyValidation",
                                    ConversationFlowDefinitionId = "ConversationFlowDefinition-1",
                                    StepDefinitionId = "StepDefinition-Windscreen-LocationValidation",
                                     Text = new LocaleText
                                     {
                                         { "en-TT", "We could not find any locations for the given and policy number. Please enter again." }
                                     }
                                 }
                             },
                             NextStepConfiguration = new List<NextStepConfiguration>
                             {
                                 new NextStepConfiguration
                                 {
                                     BypassCondition = true,
                                     NextStepDefinitionId = "StepDefinition-HomeClaim-PolicyNumberInput",
                                     ResetStep = true,
                                 }
                             },
                         },
                         new StepDefinition
                         {
                            Id = "StepDefinition-HomeClaim-LocationSelection",
                            Result = new ButtonMenuResult
                            {
                                Reply = new Reply
                                {
                                    Id = "Reply-HomeClaim-LocationSelection",
                                    ConversationFlowDefinitionId = "ConversationFlowDefinition-1",
                                    StepDefinitionId = "StepDefinition-Windscreen-LocationSelection",
                                    Text = new LocaleText
                                    {
                                        { "en-TT", "Please Select the location where the incident took place." },
                                    },
                                },
                                Buttons = new List<Button>
                                {

                                }
                            },
                            Type = StepType.SequentialStep,
                            DataMaps = new List<StepDataMap>
                            {
                                new StepDataMap
                                {
                                    Type = DataMapType.ValueToValue,
                                    Source = new DataSource
                                    {
                                        SourceType = DataSourceType.StepInput,
                                    },
                                    Target = new DataTarget
                                    {
                                        Key = "LocationOfLoss",
                                        TargetType = DataTargetType.ConversationData,
                                    },
                                },
                            },
                            SkipConfiguration = new StepSkipConfiguration
                            {
                                EvaluationType = ConditionEvaluationType.AnyOneCanSatisfy,
                                Conditions = new List<StepFieldCondition>
                                {
                                    new StepFieldCondition
                                    {
                                        ComparisonType = ComparisonType.IsNotNull,
                                        FieldSource = new DataSource
                                        {
                                            Key = "LocationOfLoss",
                                            SourceType = DataSourceType.ConversationData,
                                        },
                                    }
                                }
                            },
                            NextStepConfiguration = new List<NextStepConfiguration>
                            {
                                new NextStepConfiguration
                                {
                                    BypassCondition = true,
                                    NextStepDefinitionId = "StepDefinition-HomeClaim-CauseOfLoss",
                                }
                            }
                         },
                         new StepDefinition
                         {
                             Id = "StepDefinition-HomeClaim-CauseOfLoss",
                             Type = StepType.SequentialStep,
                             Result = new ButtonMenuResult
                             {
                                 Reply = new Reply
                                 {
                                     Text = new LocaleText
                                     {
                                         { "en-TT", "What was the cause of the occurence?" }
                                     }
                                 },
                                 Buttons = new List<Button>
                                 {
                                     new Button
                                     {
                                         Value = "Fire or Lightning",
                                         Title = new LocaleText
                                         {
                                             { "en-TT", "Fire or Lightning" },
                                         },
                                     },
                                     new Button
                                     {
                                         Value = "Flood",
                                         Title = new LocaleText
                                         {
                                             { "en-TT", "Flood" },
                                         },
                                     },
                                     new Button
                                     {
                                         Value = "Burst Pipe or Escape of Water",
                                         Title = new LocaleText
                                         {
                                             { "en-TT", "Burst Pipe or Escape of Water" },
                                         },
                                     },
                                     new Button
                                     {
                                         Value = "Theft or Burglary",
                                         Title = new LocaleText
                                         {
                                             { "en-TT", "Theft or Burglary" },
                                         },
                                     },
                                     new Button
                                     {
                                         Value = "Landslip, Subsidence or Heave",
                                         Title = new LocaleText
                                         {
                                             { "en-TT", "Landslip, Subsidence or Heave" },
                                         },
                                     },
                                     new Button
                                     {
                                         Value = "Other",
                                         Title = new LocaleText
                                         {
                                             { "en-TT", "Other" },
                                         },
                                     },
                                 },
                             },
                             DataMaps = new List<StepDataMap>
                             {
                                 new StepDataMap
                                 {
                                     Source = new DataSource
                                     {
                                         SourceType = DataSourceType.StepInput,
                                     },
                                     Target = new DataTarget
                                     {
                                         TargetType = DataTargetType.ConversationData,
                                         Key = "CauseOfLoss",
                                     }
                                 }
                             },
                             //SkipConfiguration = new StepSkipConfiguration
                             //{
                             //    EvaluationType = ConditionEvaluationType.AnyOneCanSatisfy,
                             //    Conditions = new List<StepFieldCondition>
                             //    {
                             //        new StepFieldCondition
                             //        {
                             //            ComparisonType = ComparisonType.IsNotNull,
                             //            FieldSource = new DataSource
                             //            {
                             //                SourceType = DataSourceType.ConversationData,
                             //                Key = "CauseOfLoss",
                             //            },
                             //        },
                             //    },
                             //},
                             NextStepConfiguration = new List<NextStepConfiguration>
                             {
                                 new NextStepConfiguration
                                 {
                                    NextStepDefinitionId = "StepDefinition-HomeClaim-OtherCauseOfLoss",
                                    Condition = new StepFieldCondition
                                    {
                                        ComparisonType = ComparisonType.IsEqualTo,
                                        FieldSource = new DataSource
                                        {
                                            Key = "UserInput",
                                            PreviousStepDefinitionId = "StepDefinition-HomeClaim-CauseOfLoss",
                                            SourceType = DataSourceType.StepInput,
                                        },
                                        ValueToCompare = "Other",
                                        ValueType = FieldValueType.String,
                                    }
                                 },
                                 new NextStepConfiguration
                                 {
                                    NextStepDefinitionId = "StepDefinition-HomeClaim-BurglaryOrTheftLossDescription",
                                    Condition = new StepFieldCondition
                                    {
                                        ComparisonType = ComparisonType.IsEqualTo,
                                        FieldSource = new DataSource
                                        {
                                            Key = "UserInput",
                                            PreviousStepDefinitionId = "StepDefinition-HomeClaim-CauseOfLoss",
                                            SourceType = DataSourceType.StepInput,
                                        },
                                        ValueToCompare = "Theft or Burglary",
                                        ValueType = FieldValueType.String,
                                    }
                                 },
                                 new NextStepConfiguration
                                 {
                                    NextStepDefinitionId = "StepDefinition-HomeClaim-FireAndOtherPerilsLossDescription",
                                    Condition = new StepFieldCondition
                                    {
                                        ComparisonType = ComparisonType.IsNotNull,
                                        FieldSource = new DataSource
                                        {
                                            Key = "CauseOfLoss",
                                            SourceType = DataSourceType.ConversationData,
                                        },
                                        ValueType = FieldValueType.String,
                                    }
                                 },

                             },
                         },
                         new StepDefinition
                         {
                             Id = "StepDefinition-HomeClaim-OtherCauseOfLoss",
                             Result = new TextResult
                             {
                                 Reply = new Reply
                                 {
                                     Id = "Reply-HomeClaim-OtherCauseOfLoss",
                                     ConversationFlowDefinitionId = "ConversationFlowDefinition-1",
                                     StepDefinitionId = "StepDefinition-HomeClaim-OtherCauseOfLoss",
                                     Text = new LocaleText
                                     {
                                         { "en-TT", "Since you selected \"Other\", please state the cause of loss." }
                                     },
                                 },
                                 IsUserInputRequired = true,
                             },
                             DataMaps = new List<StepDataMap>
                             {
                                 new StepDataMap
                                 {
                                     Source = new DataSource
                                     {
                                         SourceType = DataSourceType.StepInput,
                                         Key = "UserInput",
                                     },
                                     Target = new DataTarget
                                     {
                                         TargetType = DataTargetType.ConversationData,
                                         Key = "OtherCauseOfLoss"
                                     }
                                 }
                             },
                             Type = StepType.SequentialStep,
                             SkipConfiguration = new StepSkipConfiguration
                             {
                                 EvaluationType = ConditionEvaluationType.AnyOneCanSatisfy,
                                 Conditions = new List<StepFieldCondition>
                                 {
                                     new StepFieldCondition
                                     {
                                         ComparisonType = ComparisonType.IsNotNull,
                                         FieldSource = new DataSource
                                         {
                                             Key = "OtherCauseOfLoss",
                                             SourceType = DataSourceType.ConversationData,
                                         },
                                     },
                                 }
                             },
                             NextStepConfiguration = new List<NextStepConfiguration>
                             {
                                 new NextStepConfiguration
                                 {
                                     BypassCondition = true,
                                     NextStepDefinitionId = "StepDefinition-HomeClaim-FireAndOtherPerilsLossDescription"
                                 }
                             }
                         },
                         new StepDefinition
                         {
                             Id = "StepDefinition-HomeClaim-BurglaryOrTheftLossDescription",
                             Result = new TextResult
                             {
                                 Reply = new Reply
                                 {
                                     Id = "Reply-HomeClaim-BurglaryOrTheftLossDescription",
                                     ConversationFlowDefinitionId = "ConversationFlowDefinition-1",
                                     StepDefinitionId = "StepDefinition-HomeClaim-BurglaryOrtheftLossDescription",
                                     Text = new LocaleText
                                     {
                                         { "en-TT", "Please provide a description of your loss." }
                                     },
                                 },
                                 IsUserInputRequired = true,
                             },
                             DataMaps = new List<StepDataMap>
                             {
                                 new StepDataMap
                                 {
                                     Source = new DataSource
                                     {
                                         SourceType = DataSourceType.StepInput,
                                         Key = "UserInput",
                                     },
                                     Target = new DataTarget
                                     {
                                         TargetType = DataTargetType.ConversationData,
                                         Key = "BurglaryOrTheftLossDescription"
                                     }
                                 }
                             },
                             Type = StepType.SequentialStep,
                             SkipConfiguration = new StepSkipConfiguration
                             {
                                 EvaluationType = ConditionEvaluationType.AnyOneCanSatisfy,
                                 Conditions = new List<StepFieldCondition>
                                 {
                                     new StepFieldCondition
                                     {
                                         ComparisonType = ComparisonType.IsNotNull,
                                         FieldSource = new DataSource
                                         {
                                             Key = "BurglaryOrTheftLossDescription",
                                             SourceType = DataSourceType.ConversationData,
                                         },
                                     },
                                 }
                             },
                             NextStepConfiguration = new List<NextStepConfiguration>
                             {
                                 new NextStepConfiguration
                                 {
                                     BypassCondition = true,
                                     NextStepDefinitionId = "StepDefinition-HomeClaim-ItemLossCount"
                                 }
                             }
                         },
                         new StepDefinition
                         {
                             Id = "StepDefinition-HomeClaim-FireAndOtherPerilsLossDescription",
                             Result = new TextResult
                             {
                                 Reply = new Reply
                                 {
                                     Id = "Reply-HomeClaim-FireAndOtherPerilsLossDescription",
                                     ConversationFlowDefinitionId = "ConversationFlowDefinition-1",
                                     StepDefinitionId = "StepDefinition-HomeClaim-FireAndOtherPerilsLossDescription",
                                     Text = new LocaleText
                                     {
                                         { "en-TT", "Please provide a description of your loss." }
                                     },
                                 },
                                 IsUserInputRequired = true,
                             },
                             DataMaps = new List<StepDataMap>
                             {
                                 new StepDataMap
                                 {
                                     Source = new DataSource
                                     {
                                         SourceType = DataSourceType.StepInput,
                                         Key = "UserInput",
                                     },
                                     Target = new DataTarget
                                     {
                                         TargetType = DataTargetType.ConversationData,
                                         Key = "FireAndOtherPerilsLossDescription"
                                     }
                                 }
                             },
                             Type = StepType.SequentialStep,
                             SkipConfiguration = new StepSkipConfiguration
                             {
                                 EvaluationType = ConditionEvaluationType.AnyOneCanSatisfy,
                                 Conditions = new List<StepFieldCondition>
                                 {
                                     new StepFieldCondition
                                     {
                                         ComparisonType = ComparisonType.IsNotNull,
                                         FieldSource = new DataSource
                                         {
                                             Key = "FireAndOtherPerilsLossDescription",
                                             SourceType = DataSourceType.ConversationData,
                                         },
                                     },
                                 }
                             },
                             NextStepConfiguration = new List<NextStepConfiguration>
                             {
                                 new NextStepConfiguration
                                 {
                                     BypassCondition = true,
                                     NextStepDefinitionId = "StepDefinition-HomeClaim-ItemLossCount"
                                 }
                             }
                         },
                         new StepDefinition
                         {
                            Id = "StepDefinition-HomeClaim-ItemLossCount",
                            Result = new NumberResult
                            {
                                Reply = new Reply
                                {
                                    Id = "Reply-HomeClaim-ItemLossCount",
                                    ConversationFlowDefinitionId = "ConversationFlowDefinition-1",
                                    StepDefinitionId = "StepDefinition-HomeClaim-ItemLossCount",
                                    Text = new LocaleText
                                    {
                                        { "en-TT", "How many items got lost/destroyed in the incident? (Enter 0 for none)" },
                                    },
                                }
                            },
                            DataMaps = new List<StepDataMap>
                            {
                                new StepDataMap
                                {
                                    Source = new DataSource
                                    {
                                        SourceType = DataSourceType.StepInput,
                                        Key = "UserInput",
                                    },
                                    Target = new DataTarget
                                    {
                                        TargetType = DataTargetType.ConversationData,
                                        Key = "ItemLossCount",
                                    }
                                }
                            },
                            Type = StepType.SequentialStep,
                            SkipConfiguration = new StepSkipConfiguration
                            {
                                EvaluationType = ConditionEvaluationType.AllMustSatisfy,
                                Conditions = new List<StepFieldCondition>
                                {
                                    new StepFieldCondition
                                    {
                                        ComparisonType = ComparisonType.IsNotNull,
                                        FieldSource = new DataSource
                                        {
                                            Key = "ItemLossCount",
                                            SourceType = DataSourceType.ConversationData,
                                        },
                                    }
                                }
                            },
                            NextStepConfiguration = new List<NextStepConfiguration>
                            {
                                new NextStepConfiguration
                                {
                                    BypassCondition = true,
                                    NextStepDefinitionId = "StepDefinition-Template-Generation",
                                }
                            }
                         },
                         new StepDefinition
                         {
                             Id = "StepDefinition-ThirdParty-SubTypeMapping",
                             Result = new NoneResult(),
                             DataMaps = new List<StepDataMap>
                             {
                                 new StepDataMap
                                 {
                                     Source = new DataSource
                                     {
                                         SourceType = DataSourceType.Constant,
                                         ConstantValue = "Third Party",
                                     },
                                     Target = new DataTarget
                                     {
                                         TargetType = DataTargetType.ConversationData,
                                         Key = "SubType"
                                     }
                                 },
                                 new StepDataMap
                                 {
                                     Source = new DataSource
                                     {
                                         SourceType = DataSourceType.Constant,
                                         ConstantValue = "Third Party Claim"
                                     },
                                     Target = new DataTarget
                                     {
                                         TargetType = DataTargetType.ConversationData,
                                         Key = "ClaimType"
                                     }
                                 },
                                 new StepDataMap
                                 {
                                     Source = new DataSource
                                     {
                                         SourceType = DataSourceType.Constant,
                                         ConstantValue = "motor",
                                     },
                                     Target = new DataTarget
                                     {
                                         TargetType = DataTargetType.ConversationData,
                                         Key = "Type",
                                     }
                                 },
                             },
                             Type = StepType.SequentialStep,
                             NextStepConfiguration = new List<NextStepConfiguration>
                             {
                                 new NextStepConfiguration
                                 {
                                     NextStepDefinitionId = "StepDefinition-ThirdParty-Defendant-Email",
                                     Condition = new StepFieldCondition
                                     {
                                         ComparisonType = ComparisonType.IsNull,
                                         ValueType = FieldValueType.String,
                                         FieldSource = new DataSource
                                         {
                                             Key = "InsuredEmailAddress",
                                             SourceType = DataSourceType.ConversationData,
                                         },
                                     },
                                 },
                                 new NextStepConfiguration
                                 {
                                     NextStepDefinitionId = "StepDefinition-ThirdParty-Defendant-VehicleRegistrationNumber",
                                     Condition = new StepFieldCondition
                                     {
                                         ComparisonType = ComparisonType.IsNotNull,
                                         ValueType = FieldValueType.String,
                                         FieldSource = new DataSource
                                         {
                                             Key = "InsuredEmailAddress",
                                             SourceType = DataSourceType.ConversationData,
                                         },
                                     },
                                 },
                             }
                         },
                         new StepDefinition
                         {
                             Id = "StepDefinition-ThirdParty-Defendant-Email",
                             Type = StepType.SequentialStep,
                             Result = new EmailResult
                             {
                                 Reply = new Reply
                                 {
                                     Text = new LocaleText
                                     {
                                         { "en-TT", "Please provide your email" }
                                     }
                                 },
                                 IsUserInputRequired = true,
                             },
                             DataMaps = new List<StepDataMap>
                             {
                                 new StepDataMap
                                 {
                                     Source = new DataSource
                                     {
                                         SourceType = DataSourceType.StepInput,
                                     },
                                     Target = new DataTarget
                                     {
                                         TargetType = DataTargetType.ConversationData,
                                         Key = "InsuredEmailAddress"
                                     }
                                 },
                             },
                             NextStepConfiguration = new List<NextStepConfiguration>
                             {
                                 new NextStepConfiguration
                                 {
                                     NextStepDefinitionId = "StepDefinition-ThirdParty-Defendant-Email-Confirmation",
                                     BypassCondition = true,
                                 }
                             },
                         },
                         new StepDefinition
                         {
                             Id = "StepDefinition-ThirdParty-Defendant-Email-Confirmation",
                             Result = new BooleanResult
                             {
                                 Reply = new Reply
                                 {
                                     Text = new LocaleText
                                     {
                                         { "en-TT", "Do you confirm the email?" }
                                     }
                                 },
                             },
                             Type = StepType.SequentialStep,
                             NextStepConfiguration = new List<NextStepConfiguration>
                             {
                                 new NextStepConfiguration
                                 {
                                     NextStepDefinitionId = "StepDefinition-ThirdParty-Defendant-VehicleRegistrationNumber",
                                     Condition = new StepFieldCondition
                                     {
                                         ComparisonType = ComparisonType.IsTrue,
                                         FieldSource = new DataSource
                                         {
                                             SourceType = DataSourceType.StepInput,
                                         },
                                         ValueType = FieldValueType.Boolean
                                     }
                                 },
                                 new NextStepConfiguration
                                 {
                                     NextStepDefinitionId = "StepDefinition-ThirdParty-Defendant-Email",
                                     Condition = new StepFieldCondition
                                     {
                                         ComparisonType = ComparisonType.IsFalse,
                                         FieldSource = new DataSource
                                         {
                                             SourceType = DataSourceType.StepInput,
                                         },
                                         ValueType = FieldValueType.Boolean
                                     },
                                     ResetStep = true,
                                 },
                             },
                         },
                         new StepDefinition
                         {
                             Id = "StepDefinition-ThirdParty-Defendant-VehicleRegistrationNumber",
                             Result = new TextResult
                             {
                                 Reply = new Reply
                                 {
                                     Id = "Reply-ThirdParty-Defendant-VehicleRegistrationNumber",
                                     ConversationFlowDefinitionId = "ConversationFlowDefinition-1",
                                     StepDefinitionId = "StepDefinition-ThirdParty-Defendant-VehicleRegistrationNumber",
                                     Text = new LocaleText
                                     {
                                         { "en-TT", "Please provide Registration Number of the vehicle that hit you." }
                                     },
                                 },
                                 IsUserInputRequired = true,
                             },
                             DataMaps = new List<StepDataMap>
                             {
                                 new StepDataMap
                                 {
                                     Source = new DataSource
                                     {
                                         SourceType = DataSourceType.StepInput,
                                         Key = "UserInput",
                                     },
                                     Target = new DataTarget
                                     {
                                         TargetType = DataTargetType.ConversationData,
                                         Key = "GuardianInsuredVehicleRegistrationNumber",
                                     }
                                 }
                             },
                             Type = StepType.SequentialStep,
                             SkipConfiguration = new StepSkipConfiguration
                             {
                                 EvaluationType = ConditionEvaluationType.AllMustSatisfy,
                                 Conditions = new List<StepFieldCondition>
                                 {
                                     new StepFieldCondition
                                     {
                                         ComparisonType = ComparisonType.IsNotNull,
                                         FieldSource = new DataSource
                                         {
                                             Key = "GuardianInsuredVehicleRegistrationNumber",
                                             SourceType = DataSourceType.ConversationData,
                                         },
                                     }
                                 }
                             },
                             NextStepConfiguration = new List<NextStepConfiguration>
                             {
                                 new NextStepConfiguration
                                 {
                                     BypassCondition = true,
                                     NextStepDefinitionId = "StepDefinition-ThirdParty-DateTimeOfLoss",
                                 },
                             }
                         },
                         new StepDefinition
                         {
                             Id = "StepDefinition-ThirdParty-DateTimeOfLoss",
                             Result = new DateTimeResult
                             {
                                 Reply = new Reply
                                 {
                                     Id = "Reply-ThirdParty-DateTimeOfLoss",
                                     ConversationFlowDefinitionId = "ConversationFlowDefinition-1",
                                     StepDefinitionId = "StepDefinition-ThirdParty-DateTimeOfLoss",
                                     Text = new LocaleText
                                     {
                                         { "en-TT", "Please select the date and time of accident." }
                                     }
                                 }
                             },
                             DataMaps = new List<StepDataMap>
                             {
                                 new StepDataMap
                                 {
                                     Source = new DataSource
                                     {
                                         SourceType = DataSourceType.StepInput,
                                         Key = "UserInput"
                                     },
                                     Target = new DataTarget
                                     {
                                         TargetType = DataTargetType.ConversationData,
                                         Key = "DateTimeOfLoss"
                                     }
                                 },
                             },
                             Type = StepType.SequentialStep,
                             SkipConfiguration = new StepSkipConfiguration
                             {
                                 EvaluationType = ConditionEvaluationType.AllMustSatisfy,
                                 Conditions = new List<StepFieldCondition>
                                 {
                                     new StepFieldCondition
                                     {
                                         ComparisonType = ComparisonType.IsNotNull,
                                         FieldSource = new DataSource
                                         {
                                             Key = "DateTimeOfLoss",
                                             SourceType = DataSourceType.ConversationData,
                                         }
                                     },
                                 }
                             },
                             NextStepConfiguration = new List<NextStepConfiguration>
                             {
                                 new NextStepConfiguration
                                 {
                                     BypassCondition = true,
                                     NextStepDefinitionId = "StepDefinition-ThirdParty-IsTheInsured"
                                 },
                             },
                         },
                         new StepDefinition
                         {
                             Id = "StepDefinition-ThirdParty-IsTheInsured",
                             Result = new BooleanResult
                             {
                                 Reply = new Reply
                                 {
                                     Id = "Reply-ThirdParty-IsTheInsured",
                                     ConversationFlowDefinitionId = "ConversationFlowDefiniton-1",
                                     StepDefinitionId = "StepDefinition-ThirdParty-IsTheInsured",
                                     Text = new LocaleText
                                     {
                                         { "en-TT", "Were you driving when the vehicle hit you?" }
                                     }
                                 }
                             },
                             DataMaps = new List<StepDataMap>
                             {
                                 new StepDataMap
                                 {
                                     Source = new DataSource
                                     {
                                         SourceType = DataSourceType.StepInput,
                                         Key = "UserInput"
                                     },
                                     Target = new DataTarget
                                     {
                                         TargetType = DataTargetType.ConversationData,
                                         Key = "IsTheInsured"
                                     }
                                 }
                             },
                             Type = StepType.SequentialStep,
                             SkipConfiguration = new StepSkipConfiguration
                             {
                                 EvaluationType = ConditionEvaluationType.AllMustSatisfy,
                                 Conditions = new List<StepFieldCondition>
                                 {
                                     new StepFieldCondition
                                     {
                                         ComparisonType = ComparisonType.IsNotNull,
                                         FieldSource = new DataSource
                                         {
                                             Key = "IsTheInsured",
                                             SourceType = DataSourceType.ConversationData
                                         }
                                     },
                                 }
                             },
                             NextStepConfiguration = new List<NextStepConfiguration>
                             {
                                 new NextStepConfiguration
                                 {
                                     NextStepDefinitionId = "StepDefinition-ThirdParty-Owner-Permit-Upload",
                                     Condition = new StepFieldCondition
                                     {
                                         ComparisonType = ComparisonType.IsTrue,
                                         FieldSource = new DataSource
                                         {
                                             Key = "IsTheInsured",
                                             PreviousStepDefinitionId = "StepDefinition-ThirdParty-IsTheInsured",
                                             SourceType = DataSourceType.ConversationData
                                         },
                                         ValueType = FieldValueType.Boolean
                                     }
                                 },
                                 new NextStepConfiguration
                                 {
                                     NextStepDefinitionId = "StepDefinition-ThirdParty-Driver-Permit-Upload",
                                     Condition = new StepFieldCondition
                                     {
                                         ComparisonType = ComparisonType.IsFalse,
                                         FieldSource = new DataSource
                                         {
                                             Key = "IsTheInsured",
                                             PreviousStepDefinitionId = "StepDefinition-ThirdParty-IsTheInsured",
                                             SourceType = DataSourceType.ConversationData
                                         },
                                         ValueType = FieldValueType.Boolean
                                     }
                                 },
                             }
                         },
                         new StepDefinition
                         {
                             Id = "StepDefinition-ThirdParty-Owner-Permit-Upload",
                             Result = new FileUploadResult
                             {
                                 Reply = new Reply
                                 {
                                     Id = "Reply-ThirdParty-Owner-Permit-Upload",
                                     ConversationFlowDefinitionId = "ConversationFlowDefiniton-1",
                                     StepDefinitionId = "StepDefinition-ThirdParty-Owner-Permit-Upload",
                                     Text = new LocaleText
                                     {
                                         { "en-TT", "Please Upload your Driver's Permit." }
                                     }
                                 }
                             },
                             DataMaps = new List<StepDataMap>
                             {
                                 new StepDataMap
                                 {
                                     Source = new DataSource
                                     {
                                         SourceType = DataSourceType.StepActionResult,
                                         Key = "permitNumber",
                                     },
                                     Target = new DataTarget
                                     {
                                         TargetType = DataTargetType.ConversationData,
                                         Key = "DriverPermitNumber"
                                     }
                                 },
                                 new StepDataMap
                                 {
                                     Source = new DataSource
                                     {
                                         SourceType = DataSourceType.StepActionResult,
                                         Key = "firstName"
                                     },
                                     Target = new DataTarget
                                     {
                                         TargetType = DataTargetType.ConversationData,
                                         Key = "DriverFirstName"
                                     }
                                 },
                                 new StepDataMap
                                 {
                                     Source = new DataSource
                                     {
                                         SourceType = DataSourceType.StepActionResult,
                                         Key = "firstName"
                                     },
                                     Target = new DataTarget
                                     {
                                         TargetType = DataTargetType.ConversationData,
                                         Key = "InsuredFirstName"
                                     }
                                 },
                                 new StepDataMap
                                 {
                                     Source = new DataSource
                                     {
                                         SourceType = DataSourceType.StepActionResult,
                                         Key = "lastName"
                                     },
                                     Target = new DataTarget
                                     {
                                         TargetType = DataTargetType.ConversationData,
                                         Key = "DriverLastName"
                                     }
                                 },
                                 new StepDataMap
                                 {
                                     Source = new DataSource
                                     {
                                         SourceType = DataSourceType.StepActionResult,
                                         Key = "lastName"
                                     },
                                     Target = new DataTarget
                                     {
                                         TargetType = DataTargetType.ConversationData,
                                         Key = "InsuredLastName"
                                     }
                                 },
                                 new StepDataMap
                                 {
                                     Source = new DataSource
                                     {
                                         SourceType = DataSourceType.StepActionResult,
                                         Key = "class"
                                     },
                                     Target = new DataTarget
                                     {
                                         TargetType = DataTargetType.ConversationData,
                                         Key = "AllowedVehicleClass"
                                     }
                                 },
                                 new StepDataMap
                                 {
                                     Source = new DataSource
                                     {
                                         SourceType = DataSourceType.StepActionResult,
                                         Key = "issueDate"
                                     },
                                     Target = new DataTarget
                                     {
                                         TargetType = DataTargetType.ConversationData,
                                         Key = "DateOfFirstIssue"
                                     }
                                 },
                                 new StepDataMap
                                 {
                                     Source = new DataSource
                                     {
                                         SourceType = DataSourceType.StepActionResult,
                                         Key = "dateOfPayment"
                                     },
                                     Target = new DataTarget
                                     {
                                         TargetType = DataTargetType.ConversationData,
                                         Key = "DateOfRenewal"
                                     }
                                 },
                                 new StepDataMap
                                 {
                                     Source = new DataSource
                                     {
                                         SourceType  = DataSourceType.StepActionResult,
                                         Key = "expiryDate"
                                     },
                                     Target = new DataTarget
                                     {
                                         TargetType = DataTargetType.ConversationData,
                                         Key = "DateOfExpiry"
                                     }
                                 },
                                 new StepDataMap
                                 {
                                     Source = new DataSource
                                     {
                                         SourceType  = DataSourceType.StepActionResult,
                                         Key = "sex"
                                     },
                                     Target = new DataTarget
                                     {
                                         TargetType = DataTargetType.ConversationData,
                                         Key = "DriverSex"
                                     }
                                 },
                                 new StepDataMap
                                 {
                                     Source = new DataSource
                                     {
                                         SourceType  = DataSourceType.StepActionResult,
                                         Key = "sex"
                                     },
                                     Target = new DataTarget
                                     {
                                         TargetType = DataTargetType.ConversationData,
                                         Key = "InsuredGender"
                                     }
                                 },
                                 new StepDataMap
                                 {
                                     Source = new DataSource
                                     {
                                         SourceType = DataSourceType.StepActionResult,
                                         Key = "dateOfBirth"
                                     },
                                     Target = new DataTarget
                                     {
                                         TargetType = DataTargetType.ConversationData,
                                         Key = "DriverDateOfBirth"
                                     }
                                 },
                                 new StepDataMap
                                 {
                                     Source = new DataSource
                                     {
                                         SourceType = DataSourceType.StepActionResult,
                                         Key = "dateOfBirth"
                                     },
                                     Target = new DataTarget
                                     {
                                         TargetType = DataTargetType.ConversationData,
                                         Key = "InsuredDateOfBirth"
                                     }
                                 },
                                 new StepDataMap
                                 {
                                     Source = new DataSource
                                     {
                                         SourceType = DataSourceType.StepActionResult,
                                         Key = "permitNumberSuffix"
                                     },
                                     Target = new DataTarget
                                     {
                                         TargetType = DataTargetType.ConversationData,
                                         Key = "DriverPermitNumberSuffix"
                                     }
                                 },
                             },
                             Action = new ApiRequestAction
                            {
                                Status = StepActionStatus.NotStarted,
                                Configuration = new ApiRequestActionConfiguration
                                {
                                    Request = new Request
                                    {
                                        Headers = new Dictionary<string, string>
                                        {
                                            { "Content-Type", "application/json" },
                                        }
                                    },
                                    EntityMaps = new List<ApiRequestActionEntityMap>
                                    {
                                        new ApiRequestActionEntityMap
                                        {
                                            Source = new DataSource
                                             {
                                                 SourceType = DataSourceType.PreviousStepActionResult,
                                                 PreviousStepDefinitionId = "StepDefinition-Urls-Init",
                                                 Key = "OcrApiUrl",
                                             },
                                             Target = new ApiRequestActionTargetEntity
                                             {
                                                 Type = ApiRequestActionTargetEntityType.Url,
                                             },
                                        },
                                        new ApiRequestActionEntityMap
                                        {
                                            Source = new DataSource
                                            {
                                                SourceType = DataSourceType.StepInput,
                                                Key = "[0].ContentUrl",
                                            },
                                            Target = new ApiRequestActionTargetEntity
                                            {
                                                Key = "licenseUrl",
                                                Type = ApiRequestActionTargetEntityType.Params,
                                            }
                                        }
                                    },
                                }
                            },
                             Type = StepType.SequentialStep,
                             SkipConfiguration = new StepSkipConfiguration
                            {
                                EvaluationType = ConditionEvaluationType.AnyOneCanSatisfy,
                                Conditions = new List<StepFieldCondition>
                                {
                                    new StepFieldCondition
                                    {
                                        ComparisonType = ComparisonType.IsEqualTo,
                                        ValueToCompare = "Skip",
                                        ValueType = FieldValueType.String,
                                        FieldSource = new DataSource
                                        {
                                            SourceType = DataSourceType.StepInput
                                        }
                                    },
                                    new StepFieldCondition
                                    {
                                        ComparisonType = ComparisonType.IsNotNull,
                                        FieldSource = new DataSource
                                        {
                                            Key = "DriverPermitNumber",
                                            SourceType = DataSourceType.ConversationData
                                        }
                                    },
                                    new StepFieldCondition
                                    {
                                        ComparisonType = ComparisonType.IsNotNull,
                                        FieldSource = new DataSource
                                        {
                                            Key = "AllowedVehicleClass",
                                            SourceType = DataSourceType.ConversationData
                                        }
                                    },
                                    new StepFieldCondition
                                    {
                                        ComparisonType = ComparisonType.IsNotNull,
                                        FieldSource = new DataSource
                                        {
                                            Key = "DateOfFirstIssue",
                                            SourceType = DataSourceType.ConversationData
                                        }
                                    },
                                    new StepFieldCondition
                                    {
                                        ComparisonType = ComparisonType.IsNotNull,
                                        FieldSource = new DataSource
                                        {
                                            Key = "DateOfRenewal",
                                            SourceType = DataSourceType.ConversationData
                                        }
                                    },
                                    new StepFieldCondition
                                    {
                                        ComparisonType = ComparisonType.IsNotNull,
                                        FieldSource = new DataSource
                                        {
                                            Key = "DateOfExpiry",
                                            SourceType = DataSourceType.ConversationData
                                        }
                                    },
                                }
                            },
                             NextStepConfiguration = new List<NextStepConfiguration>
                            {
                                new NextStepConfiguration
                                {
                                    NextStepDefinitionId = "StepDefinition-ThirdParty-PermitUpload-FileUploadAction",
                                    Condition = new StepFieldCondition
                                    {
                                        ComparisonType = ComparisonType.IsEqualTo,
                                        FieldSource = new DataSource
                                        {
                                            SourceType = DataSourceType.StepActionStatus
                                        },
                                        ValueType = FieldValueType.Enum,
                                        ValueToCompare = StepActionStatus.CompletedSuccessfully
                                    }
                                },
                                new NextStepConfiguration
                                {
                                    NextStepDefinitionId = "StepDefinition-ThirdParty-PermitUpload-FileUploadAction",
                                    Condition = new StepFieldCondition
                                    {
                                        ComparisonType = ComparisonType.IsEqualTo,
                                        FieldSource = new DataSource
                                        {
                                            SourceType = DataSourceType.StepActionStatus
                                        },
                                        ValueType = FieldValueType.Enum,
                                        ValueToCompare = StepActionStatus.CompletedUnsuccessfully
                                    }
                                },
                                new NextStepConfiguration
                                {
                                    NextStepDefinitionId = "StepDefinition-ThirdParty-Claimant-VehicleRegistrationNumber",
                                    Condition = new StepFieldCondition
                                    {
                                        ComparisonType = ComparisonType.IsEqualTo,
                                        FieldSource = new DataSource
                                        {
                                            SourceType = DataSourceType.StepExecutionStatus
                                        },
                                        ValueType = FieldValueType.Enum,
                                        ValueToCompare = StepExecutionStatus.Skipped
                                    }
                                },
                                new NextStepConfiguration
                                {
                                    NextStepDefinitionId = "StepDefinition-ThirdParty-PermitUpload-FileUploadAction",
                                    Condition = new StepFieldCondition
                                    {
                                        ComparisonType = ComparisonType.IsNull,
                                        FieldSource = new DataSource
                                        {
                                            Key = "permitNumber",
                                            SourceType = DataSourceType.StepActionResult
                                        },
                                        ValueType = FieldValueType.String
                                    }
                                },
                            }
                         },

                         new StepDefinition
                         {
                             Id = "StepDefinition-ThirdParty-Driver-Permit-Upload",
                             Result = new FileUploadResult
                             {
                                 Reply = new Reply
                                 {
                                     Id = "Reply-ThirdParty-Owner-Permit-Upload",
                                     ConversationFlowDefinitionId = "ConversationFlowDefiniton-1",
                                     StepDefinitionId = "StepDefinition-ThirdParty-Owner-Permit-Upload",
                                     Text = new LocaleText
                                     {
                                         { "en-TT", "Please Upload Driver's Permit of the person driving your car." }
                                     }
                                 }
                             },
                             DataMaps = new List<StepDataMap>
                             {
                                 new StepDataMap
                                 {
                                     Source = new DataSource
                                     {
                                         SourceType = DataSourceType.StepActionResult,
                                         Key = "permitNumber",
                                     },
                                     Target = new DataTarget
                                     {
                                         TargetType = DataTargetType.ConversationData,
                                         Key = "DriverPermitNumber"
                                     }
                                 },
                                 new StepDataMap
                                 {
                                     Source = new DataSource
                                     {
                                         SourceType = DataSourceType.StepActionResult,
                                         Key = "firstName"
                                     },
                                     Target = new DataTarget
                                     {
                                         TargetType = DataTargetType.ConversationData,
                                         Key = "DriverFirstName"
                                     }
                                 },
                                 new StepDataMap
                                 {
                                     Source = new DataSource
                                     {
                                         SourceType = DataSourceType.StepActionResult,
                                         Key = "lastName"
                                     },
                                     Target = new DataTarget
                                     {
                                         TargetType = DataTargetType.ConversationData,
                                         Key = "DriverLastName"
                                     }
                                 },
                                 new StepDataMap
                                 {
                                     Source = new DataSource
                                     {
                                         SourceType = DataSourceType.StepActionResult,
                                         Key = "class"
                                     },
                                     Target = new DataTarget
                                     {
                                         TargetType = DataTargetType.ConversationData,
                                         Key = "AllowedVehicleClass"
                                     }
                                 },
                                 new StepDataMap
                                 {
                                     Source = new DataSource
                                     {
                                         SourceType = DataSourceType.StepActionResult,
                                         Key = "issueDate"
                                     },
                                     Target = new DataTarget
                                     {
                                         TargetType = DataTargetType.ConversationData,
                                         Key = "DateOfFirstIssue"
                                     }
                                 },
                                 new StepDataMap
                                 {
                                     Source = new DataSource
                                     {
                                         SourceType = DataSourceType.StepActionResult,
                                         Key = "dateOfPayment"
                                     },
                                     Target = new DataTarget
                                     {
                                         TargetType = DataTargetType.ConversationData,
                                         Key = "DateOfRenewal"
                                     }
                                 },
                                 new StepDataMap
                                 {
                                     Source = new DataSource
                                     {
                                         SourceType  = DataSourceType.StepActionResult,
                                         Key = "expiryDate"
                                     },
                                     Target = new DataTarget
                                     {
                                         TargetType = DataTargetType.ConversationData,
                                         Key = "DateOfExpiry"
                                     }
                                 },
                                 new StepDataMap
                                 {
                                     Source = new DataSource
                                     {
                                         SourceType  = DataSourceType.StepActionResult,
                                         Key = "sex"
                                     },
                                     Target = new DataTarget
                                     {
                                         TargetType = DataTargetType.ConversationData,
                                         Key = "DriverSex"
                                     }
                                 },
                                 new StepDataMap
                                 {
                                     Source = new DataSource
                                     {
                                         SourceType = DataSourceType.StepActionResult,
                                         Key = "dateOfBirth"
                                     },
                                     Target = new DataTarget
                                     {
                                         TargetType = DataTargetType.ConversationData,
                                         Key = "DriverDateOfBirth"
                                     }
                                 },
                                 new StepDataMap
                                 {
                                     Source = new DataSource
                                     {
                                         SourceType = DataSourceType.StepActionResult,
                                         Key = "permitNumberSuffix"
                                     },
                                     Target = new DataTarget
                                     {
                                         TargetType = DataTargetType.ConversationData,
                                         Key = "DriverPermitNumberSuffix"
                                     }
                                 },
                             },
                            Action = new ApiRequestAction
                            {
                                Status = StepActionStatus.NotStarted,
                                Configuration = new ApiRequestActionConfiguration
                                {
                                    Request = new Request
                                    {
                                        Headers = new Dictionary<string, string>
                                        {
                                            { "Content-Type", "application/json" },
                                        }
                                    },
                                    EntityMaps = new List<ApiRequestActionEntityMap>
                                    {
                                        new ApiRequestActionEntityMap
                                        {
                                            Source = new DataSource
                                             {
                                                 SourceType = DataSourceType.PreviousStepActionResult,
                                                 PreviousStepDefinitionId = "StepDefinition-Urls-Init",
                                                 Key = "OcrApiUrl",
                                             },
                                             Target = new ApiRequestActionTargetEntity
                                             {
                                                 Type = ApiRequestActionTargetEntityType.Url,
                                             },
                                        },
                                        new ApiRequestActionEntityMap
                                        {
                                            Source = new DataSource
                                            {
                                                SourceType = DataSourceType.StepInput,
                                                Key = "[0].ContentUrl",
                                            },
                                            Target = new ApiRequestActionTargetEntity
                                            {
                                                Key = "licenseUrl",
                                                Type = ApiRequestActionTargetEntityType.Params,
                                            }
                                        }
                                    },
                                }
                            },
                            Type = StepType.SequentialStep,
                            SkipConfiguration = new StepSkipConfiguration
                            {
                                EvaluationType = ConditionEvaluationType.AnyOneCanSatisfy,
                                Conditions = new List<StepFieldCondition>
                                {
                                    new StepFieldCondition
                                    {
                                        ComparisonType = ComparisonType.IsEqualTo,
                                        ValueToCompare = "Skip",
                                        ValueType = FieldValueType.String,
                                        FieldSource = new DataSource
                                        {
                                            SourceType = DataSourceType.StepInput
                                        }
                                    },
                                    new StepFieldCondition
                                    {
                                        ComparisonType = ComparisonType.IsNotNull,
                                        FieldSource = new DataSource
                                        {
                                            Key = "DriverPermitNumber",
                                            SourceType = DataSourceType.ConversationData
                                        }
                                    },
                                    new StepFieldCondition
                                    {
                                        ComparisonType = ComparisonType.IsNotNull,
                                        FieldSource = new DataSource
                                        {
                                            Key = "AllowedVehicleClass",
                                            SourceType = DataSourceType.ConversationData
                                        }
                                    },
                                    new StepFieldCondition
                                    {
                                        ComparisonType = ComparisonType.IsNotNull,
                                        FieldSource = new DataSource
                                        {
                                            Key = "DateOfFirstIssue",
                                            SourceType = DataSourceType.ConversationData
                                        }
                                    },
                                    new StepFieldCondition
                                    {
                                        ComparisonType = ComparisonType.IsNotNull,
                                        FieldSource = new DataSource
                                        {
                                            Key = "DateOfRenewal",
                                            SourceType = DataSourceType.ConversationData
                                        }
                                    },
                                    new StepFieldCondition
                                    {
                                        ComparisonType = ComparisonType.IsNotNull,
                                        FieldSource = new DataSource
                                        {
                                            Key = "DateOfExpiry",
                                            SourceType = DataSourceType.ConversationData
                                        }
                                    },
                                }
                            },
                            NextStepConfiguration = new List<NextStepConfiguration>
                            {
                                new NextStepConfiguration
                                {
                                    NextStepDefinitionId = "StepDefinition-ThirdParty-PermitUpload-FileUploadAction",
                                    Condition = new StepFieldCondition
                                    {
                                        ComparisonType = ComparisonType.IsEqualTo,
                                        FieldSource = new DataSource
                                        {
                                            SourceType = DataSourceType.StepActionStatus
                                        },
                                        ValueType = FieldValueType.Enum,
                                        ValueToCompare = StepActionStatus.CompletedSuccessfully
                                    }
                                },
                                new NextStepConfiguration
                                {
                                    NextStepDefinitionId = "StepDefinition-ThirdParty-PermitUpload-FileUploadAction",
                                    Condition = new StepFieldCondition
                                    {
                                        ComparisonType = ComparisonType.IsEqualTo,
                                        FieldSource = new DataSource
                                        {
                                            SourceType = DataSourceType.StepActionStatus
                                        },
                                        ValueType = FieldValueType.Enum,
                                        ValueToCompare = StepActionStatus.CompletedUnsuccessfully
                                    }
                                },
                                new NextStepConfiguration
                                {
                                    NextStepDefinitionId = "StepDefinition-ThirdParty-Claimant-VehicleRegistrationNumber",
                                    Condition = new StepFieldCondition
                                    {
                                        ComparisonType = ComparisonType.IsEqualTo,
                                        FieldSource = new DataSource
                                        {
                                            SourceType = DataSourceType.StepExecutionStatus
                                        },
                                        ValueType = FieldValueType.Enum,
                                        ValueToCompare = StepExecutionStatus.Skipped
                                    }
                                },
                                new NextStepConfiguration
                                {
                                    NextStepDefinitionId = "StepDefinition-ThirdParty-PermitUpload-FileUploadAction",
                                    Condition = new StepFieldCondition
                                    {
                                        ComparisonType = ComparisonType.IsNull,
                                        FieldSource = new DataSource
                                        {
                                            Key = "permitNumber",
                                            SourceType = DataSourceType.StepActionResult
                                        },
                                        ValueType = FieldValueType.String
                                    }
                                },
                            }
                         },
                         new StepDefinition
                         {
                             Id = "StepDefinition-ThirdParty-PermitUpload-FileUploadAction",
                             Type = StepType.SequentialStep,
                             Result = new NoneResult(),
                             Action = new FileUploadAction
                             {
                                 ShouldExecuteInBackground = true,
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
                                                 SourceType = DataSourceType.PreviousStepActionResult,
                                                  PreviousStepDefinitionId = "StepDefinition-Urls-Init",
                                                  Key = "BlobAccessTimeInDays",
                                             },
                                             Type = FileUploadEntityMapType.AccessTime,
                                         },
                                         new FileUploadEntityMap
                                         {
                                             Source = new DataSource
                                             {
                                                 SourceType = DataSourceType.LastExecutedStepInput,
                                                 DataType = DataSourceDataType.Value,
                                                 Key = "Name"
                                             },
                                             Type = FileUploadEntityMapType.FileName,
                                         },
                                         new FileUploadEntityMap
                                         {
                                             Source = new DataSource
                                             {
                                                 SourceType = DataSourceType.LastExecutedStepInput,
                                                 DataType = DataSourceDataType.Value,
                                                 Key = "ContentUrl"
                                             },
                                             Type = FileUploadEntityMapType.FileUrl,
                                         },
                                         new FileUploadEntityMap
                                         {
                                             Source = new DataSource
                                             {
                                                 SourceType = DataSourceType.LastExecutedStepInput,
                                                 DataType = DataSourceDataType.Value,
                                                 Key = "ContentType"
                                             },
                                             Type = FileUploadEntityMapType.ContentType,
                                         },
                                         new FileUploadEntityMap
                                         {
                                             Source = new DataSource
                                             {
                                                 Key = "InsuredEmailAddress",
                                                 SourceType = DataSourceType.ConversationData,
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
                                     },
                                     SourceType = FileSourceType.Url,
                                     FileUploadTarget = new FileUploadTarget
                                     {
                                         Type = FileUploadTargetType.AzureBlobStorage,
                                     }
                                 },
                             },
                             NextStepConfiguration = new List<NextStepConfiguration>
                             {
                                 new NextStepConfiguration
                                 {
                                     NextStepDefinitionId = "StepDefinition-ThirdParty-Permit-Upload-Error",
                                     Condition = new StepFieldCondition
                                     {
                                         FieldSource = new DataSource
                                         {
                                             SourceType = DataSourceType.LastExecutedStepActionStatus,
                                         },
                                         ComparisonType = ComparisonType.IsEqualTo,
                                         ValueToCompare = StepActionStatus.CompletedUnsuccessfully,
                                         ValueType = FieldValueType.Enum,
                                     },
                                 },
                                 new NextStepConfiguration
                                 {
                                     NextStepDefinitionId = "StepDefinition-ThirdParty-Claimant-VehicleRegistrationNumber",
                                     BypassCondition = true,
                                 },
                             },
                         },
                         new StepDefinition
                         {
                             Id = "StepDefinition-ThirdParty-Permit-Upload-Error",
                             NextStepConfiguration = new List<NextStepConfiguration>
                             {
                                 new NextStepConfiguration
                                 {
                                     NextStepDefinitionId = "StepDefinition-ThirdParty-Claimant-VehicleRegistrationNumber",
                                     BypassCondition = true
                                 }
                             },
                             Type = StepType.SequentialStep,
                             Result = new TextResult
                             {
                                 IsUserInputRequired = false,
                                 Reply = new Reply
                                 {
                                     Text = new LocaleText
                                     {
                                         { "en-TT", "An error ocurred while scanning the driver's permit. Please fill in the details manually in form." }
                                     }
                                 }
                             }
                         },
                         new StepDefinition
                         {
                             Id = "StepDefinition-ThirdParty-Claimant-VehicleRegistrationNumber",
                             Result = new TextResult
                             {
                                 Reply = new Reply
                                 {
                                     Id = "Reply-ThirdParty-Defendant-VehicleRegistrationNumber",
                                     ConversationFlowDefinitionId = "ConversationFlowDefinition-1",
                                     StepDefinitionId = "StepDefinition-ThirdParty-Claimant-VehicleRegistrationNumber",
                                     Text = new LocaleText
                                     {
                                         { "en-TT", "Please provide your Vehicle Registration Number." }
                                     },
                                 },
                                 IsUserInputRequired = true,
                             },
                             DataMaps = new List<StepDataMap>
                             {
                                 new StepDataMap
                                 {
                                     Source = new DataSource
                                     {
                                         SourceType = DataSourceType.StepInput,
                                         Key = "UserInput",
                                     },
                                     Target = new DataTarget
                                     {
                                         TargetType = DataTargetType.ConversationData,
                                         Key = "VehicleRegistrationNumber",
                                     }
                                 }
                             },
                             Type = StepType.SequentialStep,
                             SkipConfiguration = new StepSkipConfiguration
                             {
                                 EvaluationType = ConditionEvaluationType.AllMustSatisfy,
                                 Conditions = new List<StepFieldCondition>
                                 {
                                     new StepFieldCondition
                                     {
                                         ComparisonType = ComparisonType.IsNotNull,
                                         FieldSource = new DataSource
                                         {
                                             Key = "VehicleRegistrationNumber",
                                             SourceType = DataSourceType.ConversationData,
                                         },
                                     }
                                 }
                             },
                             NextStepConfiguration = new List<NextStepConfiguration>
                             {
                                 new NextStepConfiguration
                                 {
                                     BypassCondition = true,
                                     NextStepDefinitionId = "StepDefinition-ThirdParty-LocationOfLoss",
                                 },
                             }
                         },
                         new StepDefinition
                         {
                             Id = "StepDefinition-ThirdParty-LocationOfLoss",
                             Result = new LocationResult
                             {
                                 Reply = new Reply
                                 {
                                     Id = "Reply-ThirdParty-LocationOfLoss",
                                     ConversationFlowDefinitionId =  "ConversationFlowDefinition-1",
                                     StepDefinitionId = "StepDefinition-ThirdParty-LocationOfLoss",
                                     Text = new LocaleText
                                     {
                                         { "en-TT", "Please Select the accident location." }
                                     }
                                 }
                             },
                             DataMaps = new List<StepDataMap>
                             {
                                 new StepDataMap
                                {
                                    Source = new DataSource
                                    {
                                        SourceType = DataSourceType.StepInput,
                                        Key = "LocationOfLoss",
                                    },
                                    Target = new DataTarget
                                    {
                                        TargetType = DataTargetType.ConversationData,
                                        Key = "LocationOfLoss",
                                    }
                                },
                             },
                             Type = StepType.SequentialStep,
                             SkipConfiguration = new StepSkipConfiguration
                             {
                                 EvaluationType = ConditionEvaluationType.AllMustSatisfy,
                                 Conditions = new List<StepFieldCondition>
                                 {
                                     new StepFieldCondition
                                     {
                                         ComparisonType = ComparisonType.IsNotNull,
                                         FieldSource = new DataSource
                                         {
                                             Key = "LocationOfLoss",
                                             SourceType = DataSourceType.ConversationData
                                         }
                                     },
                                 }
                             },
                             NextStepConfiguration = new List<NextStepConfiguration>
                             {
                                 new NextStepConfiguration
                                 {
                                     BypassCondition = true,
                                     NextStepDefinitionId = "StepDefinition-ThirdParty-CauseOfLoss",
                                 }
                             }
                         },
                         new StepDefinition
                         {
                             Id = "StepDefinition-ThirdParty-CauseOfLoss",
                             Type = StepType.SequentialStep,
                             Result = new ButtonMenuResult
                             {
                                 Reply = new Reply
                                 {
                                     Text = new LocaleText
                                     {
                                         { "en-TT", "What was the cause of Loss?" }
                                     }
                                 },
                                 Buttons = new List<Button>
                                 {
                                     new Button
                                     {
                                         Value = "GGIL insured caused damage to my vehicle/property",
                                         Title = new LocaleText
                                         {
                                             { "en-TT", "GGIL insured caused damage to my vehicle/property" }
                                         }
                                     },
                                     new Button
                                     {
                                         Value = "GGIL insured vehicle caused injury",
                                         Title = new LocaleText
                                         {
                                             { "en-TT", "GGIL insured vehicle caused injury" }
                                         }
                                     },
                                 },
                             },
                             DataMaps = new List<StepDataMap>
                             {
                                new StepDataMap
                                {
                                    Source = new DataSource
                                    {
                                        SourceType = DataSourceType.StepInput
                                    },
                                    Target = new DataTarget
                                    {
                                        TargetType = DataTargetType.ConversationData,
                                        Key = "CauseOfLoss"
                                    }
                                }
                             },
                             SkipConfiguration = new StepSkipConfiguration
                             {
                                 EvaluationType = ConditionEvaluationType.AnyOneCanSatisfy,
                                 Conditions = new List<StepFieldCondition>
                                 {
                                     new StepFieldCondition
                                     {
                                         ComparisonType = ComparisonType.IsNotNull,
                                         FieldSource = new DataSource
                                         {
                                             SourceType = DataSourceType.ConversationData,
                                             Key = "CauseOfLoss"
                                         }
                                     },
                                 },
                             },
                             NextStepConfiguration = new List<NextStepConfiguration>
                             {
                                 new NextStepConfiguration
                                 {
                                     BypassCondition = true,
                                     NextStepDefinitionId = "StepDefinition-ThirdParty-OtherVehicleCount"
                                 }
                             }
                         },
                         new StepDefinition
                         {
                             Id = "StepDefinition-ThirdParty-OtherVehicleCount",
                             Result = new NumberResult
                             {
                                 Reply = new Reply
                                 {
                                     Id = "Reply-ThirdParty-OtherVehicleCount",
                                     ConversationFlowDefinitionId = "ConversationFlowDefinition-1",
                                     StepDefinitionId = "StepDefinition-ThirdParty-OtherVehicleCount",
                                     Text = new LocaleText
                                     {
                                         { "en-TT", "How many other vehicles were involved in the accident? (Enter 0 for none)" }
                                     }
                                 }
                             },
                             DataMaps = new List<StepDataMap>
                             {
                                 new StepDataMap
                                 {
                                     Source = new DataSource
                                     {
                                         SourceType = DataSourceType.StepInput,
                                         Key = "UserInput"
                                     },
                                     Target = new DataTarget
                                     {
                                         TargetType = DataTargetType.ConversationData,
                                         Key = "OtherVehiclesInvolved"
                                     }
                                 },
                             },
                             Type = StepType.SequentialStep,
                             SkipConfiguration = new StepSkipConfiguration
                             {
                                 EvaluationType = ConditionEvaluationType.AnyOneCanSatisfy,
                                 Conditions = new List<StepFieldCondition>
                                 {
                                     new StepFieldCondition
                                     {
                                         ComparisonType = ComparisonType.IsNotNull,
                                         FieldSource = new DataSource
                                         {
                                             Key = "OtherVehiclesInvolved",
                                             SourceType = DataSourceType.ConversationData
                                         }
                                     },
                                 }
                             },
                             NextStepConfiguration = new List<NextStepConfiguration>
                             {
                                 new NextStepConfiguration
                                 {
                                     BypassCondition = true,
                                     NextStepDefinitionId = "StepDefinition-ThirdParty-LossDescription"
                                 }
                             }
                         },
                         new StepDefinition
                         {
                             Id = "StepDefinition-ThirdParty-LossDescription",
                             Result = new TextResult
                             {
                                 Reply = new Reply
                                 {
                                     Id = "Reply-ThirdParty-LossDescription",
                                     ConversationFlowDefinitionId = "ConversationFlowDefinition-1",
                                     StepDefinitionId = "StepDefinition-ThirdParty-LossDescription",
                                     Text = new LocaleText
                                     {
                                         { "en-TT", "Please give a brief description of Accident." }
                                     },
                                 },
                                 IsUserInputRequired = true,
                             },
                             DataMaps = new List<StepDataMap>
                             {
                                 new StepDataMap
                                 {
                                     Source = new DataSource
                                     {
                                         SourceType = DataSourceType.StepInput,
                                         Key = "UserInput",
                                     },
                                     Target = new DataTarget
                                     {
                                         TargetType = DataTargetType.ConversationData,
                                         Key = "LossDescription",
                                     }
                                 }
                             },
                             Type = StepType.SequentialStep,
                             SkipConfiguration = new StepSkipConfiguration
                             {
                                 EvaluationType = ConditionEvaluationType.AllMustSatisfy,
                                 Conditions = new List<StepFieldCondition>
                                 {
                                     new StepFieldCondition
                                     {
                                         ComparisonType = ComparisonType.IsNotNull,
                                         FieldSource = new DataSource
                                         {
                                             Key = "LossDescription",
                                             SourceType = DataSourceType.ConversationData,
                                         },
                                     }
                                 }
                             },
                             NextStepConfiguration = new List<NextStepConfiguration>
                             {
                                 new NextStepConfiguration
                                 {
                                     BypassCondition = true,
                                     NextStepDefinitionId = "StepDefinition-ThirdParty-DamageToVehicleOrProperty",
                                 },
                             }
                         },
                         new StepDefinition
                         {
                             Id = "StepDefinition-ThirdParty-DamageToVehicleOrProperty",
                             Result = new BooleanResult
                             {
                                 Reply = new Reply
                                 {
                                     Id = "Reply-ThirdParty-DamageToVehicleOrProperty",
                                     ConversationFlowDefinitionId = "ConversationFlowDefiniton-1",
                                     StepDefinitionId = "StepDefinition-ThirdParty-DamageToVehicleOrProperty",
                                     Text = new LocaleText
                                     {
                                         { "en-TT", "Was there damage to your Vehicle/Property (eg. perimeter wall)?" }
                                     }
                                 }
                             },
                             DataMaps = new List<StepDataMap>
                             {
                                 new StepDataMap
                                 {
                                     Source = new DataSource
                                     {
                                         SourceType = DataSourceType.StepInput,
                                         Key = "UserInput"
                                     },
                                     Target = new DataTarget
                                     {
                                         TargetType = DataTargetType.ConversationData,
                                         Key = "DamageToVehicleOrProperty"
                                     }
                                 }
                             },
                             Type = StepType.SequentialStep,
                             SkipConfiguration = new StepSkipConfiguration
                             {
                                 EvaluationType = ConditionEvaluationType.AllMustSatisfy,
                                 Conditions = new List<StepFieldCondition>
                                 {
                                     new StepFieldCondition
                                     {
                                         ComparisonType = ComparisonType.IsNotNull,
                                         FieldSource = new DataSource
                                         {
                                             Key = "DamageToVehicleOrProperty",
                                             SourceType = DataSourceType.ConversationData
                                         }
                                     },
                                 }
                             },
                             NextStepConfiguration = new List<NextStepConfiguration>
                             {
                                 new NextStepConfiguration
                                 {
                                     NextStepDefinitionId = "StepDefinition-ThirdParty-DescriptionOfDamage",
                                     Condition = new StepFieldCondition
                                     {
                                         ComparisonType = ComparisonType.IsTrue,
                                         FieldSource = new DataSource
                                         {
                                             Key = "DamageToVehicleOrProperty",
                                             PreviousStepDefinitionId = "StepDefinition-ThirdParty-DamageToVehicleOrProperty",
                                             SourceType = DataSourceType.ConversationData
                                         },
                                         ValueType = FieldValueType.Boolean
                                     }
                                 },
                                 new NextStepConfiguration
                                 {
                                     NextStepDefinitionId = "StepDefinition-ThirdParty-InjuryCount",
                                     Condition = new StepFieldCondition
                                     {
                                         ComparisonType = ComparisonType.IsFalse,
                                         FieldSource = new DataSource
                                         {
                                             Key = "DamageToVehicleOrProperty",
                                             PreviousStepDefinitionId = "StepDefinition-ThirdParty-DamageToVehicleOrProperty",
                                             SourceType = DataSourceType.ConversationData
                                         },
                                         ValueType = FieldValueType.Boolean
                                     }
                                 },
                             }
                         },
                         new StepDefinition
                         {
                             Id = "StepDefinition-ThirdParty-DescriptionOfDamage",
                             Result = new TextResult
                             {
                                 Reply = new Reply
                                 {
                                     Id = "Reply-ThirdParty-DescriptionOfDamage",
                                     ConversationFlowDefinitionId = "ConversationFlowDefinition-1",
                                     StepDefinitionId = "StepDefinition-ThirdParty-DescriptionOfDamage",
                                     Text = new LocaleText
                                     {
                                         { "en-TT", "Please give a brief description of Damage occurred to your Vehicle/Property." }
                                     },
                                 },
                                 IsUserInputRequired = true,
                             },
                             DataMaps = new List<StepDataMap>
                             {
                                 new StepDataMap
                                 {
                                     Source = new DataSource
                                     {
                                         SourceType = DataSourceType.StepInput,
                                         Key = "UserInput",
                                     },
                                     Target = new DataTarget
                                     {
                                         TargetType = DataTargetType.ConversationData,
                                         Key = "DescriptionOfDamage",
                                     }
                                 }
                             },
                             Type = StepType.SequentialStep,
                             SkipConfiguration = new StepSkipConfiguration
                             {
                                 EvaluationType = ConditionEvaluationType.AllMustSatisfy,
                                 Conditions = new List<StepFieldCondition>
                                 {
                                     new StepFieldCondition
                                     {
                                         ComparisonType = ComparisonType.IsNotNull,
                                         FieldSource = new DataSource
                                         {
                                             Key = "DescriptionOfDamage",
                                             SourceType = DataSourceType.ConversationData,
                                         },
                                     }
                                 }
                             },
                             NextStepConfiguration = new List<NextStepConfiguration>
                             {
                                 new NextStepConfiguration
                                 {
                                     BypassCondition = true,
                                     NextStepDefinitionId = "StepDefinition-ThirdParty-InjuryCount",
                                 },
                             }
                         },
                         new StepDefinition
                         {
                            Id = "StepDefinition-ThirdParty-InjuryCount",
                            Result = new NumberResult
                            {
                                Reply = new Reply
                                {
                                    Id = "Reply-ThirdParty-InjuryCount",
                                    ConversationFlowDefinitionId = "ConversationFlowDefinition-1",
                                    StepDefinitionId = "StepDefinition-ThirdParty-InjuryCount",
                                    Text = new LocaleText
                                    {
                                        { "en-TT", "How many third party injuries have occurred? (Enter 0 for none)" },
                                    },
                                }
                            },
                            DataMaps = new List<StepDataMap>
                            {
                                new StepDataMap
                                {
                                    Source = new DataSource
                                    {
                                        SourceType = DataSourceType.StepInput,
                                        Key = "UserInput",
                                    },
                                    Target = new DataTarget
                                    {
                                        TargetType = DataTargetType.ConversationData,
                                        Key = "ThirdPartyInjuryCount",
                                    }
                                }
                            },
                            Type = StepType.SequentialStep,
                            SkipConfiguration = new StepSkipConfiguration
                            {
                                EvaluationType = ConditionEvaluationType.AnyOneCanSatisfy,
                                Conditions = new List<StepFieldCondition>
                                {
                                    new StepFieldCondition
                                    {
                                        ComparisonType = ComparisonType.IsNotNull,
                                        FieldSource = new DataSource
                                        {
                                            Key = "ThirdPartyInjuryCount",
                                            SourceType = DataSourceType.ConversationData,
                                        },
                                    },
                                }
                            },
                            NextStepConfiguration = new List<NextStepConfiguration>
                            {
                                new NextStepConfiguration
                                {
                                    BypassCondition = true,
                                    NextStepDefinitionId = "StepDefinition-ThirdParty-WitnessCount",
                                }
                            }
                         },
                         new StepDefinition
                         {
                            Id = "StepDefinition-ThirdParty-WitnessCount",
                            Result = new NumberResult
                            {
                                Reply = new Reply
                                {
                                    Id = "Reply-ThirdParty-WitnessCount",
                                    ConversationFlowDefinitionId = "ConversationFlowDefinition-1",
                                    StepDefinitionId = "StepDefinition-ThirdParty-WitnessCount",
                                    Text = new LocaleText
                                    {
                                        { "en-TT", "How many people witnessed the accident? (Enter 0 for none)" },
                                    },
                                }
                            },
                            DataMaps = new List<StepDataMap>
                            {
                                new StepDataMap
                                {
                                    Source = new DataSource
                                    {
                                        SourceType = DataSourceType.StepInput,
                                        Key = "UserInput",
                                    },
                                    Target = new DataTarget
                                    {
                                        TargetType = DataTargetType.ConversationData,
                                        Key = "WitnessesCount",
                                    }
                                }
                            },
                            Type = StepType.SequentialStep,
                            SkipConfiguration = new StepSkipConfiguration
                            {
                                EvaluationType = ConditionEvaluationType.AllMustSatisfy,
                                Conditions = new List<StepFieldCondition>
                                {
                                    new StepFieldCondition
                                    {
                                        ComparisonType = ComparisonType.IsNotNull,
                                        FieldSource = new DataSource
                                        {
                                            Key = "WitnessesCount",
                                            SourceType = DataSourceType.ConversationData,
                                        },
                                    }
                                }
                            },
                            NextStepConfiguration = new List<NextStepConfiguration>
                            {
                                new NextStepConfiguration
                                {
                                    BypassCondition = true,
                                    NextStepDefinitionId = "StepDefinition-ThirdParty-Accident-Image-Upload"
                                }
                            }
                         },
                         new StepDefinition
                         {
                            Id = "StepDefinition-ThirdParty-Accident-Image-Upload",
                            Result = new FileUploadResult
                            {
                                Reply = new Reply
                                {
                                    Id = "Reply-ThirdParty-Accident-Image-Upload",
                                    ConversationFlowDefinitionId = "ConversationFlowDefinition-1",
                                    StepDefinitionId = "StepDefinition-ThirdParty-Accident-Image-Upload",
                                    Text = new LocaleText
                                    {
                                        { "en-TT", "Please upload sketches of the accident. Show directions and positions of vehicles" +
                                        "involved, designating clearly point of contact." },
                                    },
                                }
                            },
                            Type = StepType.SequentialStep,
                            NextStepConfiguration = new List<NextStepConfiguration>
                            {
                                new NextStepConfiguration
                                {
                                    BypassCondition = true,
                                    NextStepDefinitionId = "StepDefinition-ThirdParty-Accident-Image-Upload-FileUploadAction",
                                }
                            }
                         },
                         new StepDefinition
                         {
                             Id = "StepDefinition-ThirdParty-Accident-Image-Upload-FileUploadAction",
                             Type = StepType.SequentialStep,
                             Result = new NoneResult(),
                             Action = new FileUploadAction
                             {
                                 ShouldExecuteInBackground = true,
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
                                                 SourceType = DataSourceType.PreviousStepActionResult,
                                                  PreviousStepDefinitionId = "StepDefinition-Urls-Init",
                                                  Key = "BlobAccessTimeInDays",
                                             },
                                             Type = FileUploadEntityMapType.AccessTime,
                                         },
                                         new FileUploadEntityMap
                                         {
                                             Source = new DataSource
                                             {
                                                 SourceType = DataSourceType.LastExecutedStepInput,
                                                 DataType = DataSourceDataType.Value,
                                                 Key = "Name"
                                             },
                                             Type = FileUploadEntityMapType.FileName,
                                         },
                                         new FileUploadEntityMap
                                         {
                                             Source = new DataSource
                                             {
                                                 SourceType = DataSourceType.LastExecutedStepInput,
                                                 DataType = DataSourceDataType.Value,
                                                 Key = "ContentUrl"
                                             },
                                             Type = FileUploadEntityMapType.FileUrl,
                                         },
                                         new FileUploadEntityMap
                                         {
                                             Source = new DataSource
                                             {
                                                 SourceType = DataSourceType.LastExecutedStepInput,
                                                 DataType = DataSourceDataType.Value,
                                                 Key = "ContentType"
                                             },
                                             Type = FileUploadEntityMapType.ContentType,
                                         },
                                         new FileUploadEntityMap
                                         {
                                             Source = new DataSource
                                             {
                                                 Key = "InsuredEmailAddress",
                                                 SourceType = DataSourceType.ConversationData,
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
                                     },
                                     SourceType = FileSourceType.Url,
                                     FileUploadTarget = new FileUploadTarget
                                     {
                                         Type = FileUploadTargetType.AzureBlobStorage,
                                     }
                                 },
                             },
                             NextStepConfiguration = new List<NextStepConfiguration>
                             {
                                 new NextStepConfiguration
                                 {
                                     NextStepDefinitionId = "StepDefinition-Template-Generation",
                                     BypassCondition = true,
                                 },
                             },
                         },
                         new StepDefinition
                         {
                             Id = "StepDefinition-Claim-Resumption-Confirmation",
                             Result = new ButtonMenuResult
                             {
                                 Reply = new Reply
                                 {
                                     Id = "Reply-Claim-Resumption-Confirmation",
                                     ConversationFlowDefinitionId = "ConversationFlowDefinition-1",
                                     StepDefinitionId = "StepDefinition-Claim-Resumption-Confirmation",
                                     Text = new LocaleText
                                     {
                                         { "en-TT", "I found a pending Claim on you. Would you like to resume filing it?" }
                                     }
                                 },
                                 Buttons = new List<Button>
                                 {
                                     new Button
                                     {
                                         Value = true,
                                         Title = new LocaleText
                                         {
                                             { "en-TT", "Yes, resume my claim" }
                                         }
                                     },
                                     new Button
                                     {
                                         Value = false,
                                         Title = new LocaleText
                                         {
                                             { "en-TT", "No, start new claim" }
                                         }
                                     }
                                 }
                             },
                             Type = StepType.PendingClaimConfirmationStep
                         },
                         // TODO VALIDATION: There should be exactly one logout step per flow. Not more not less.
                         // TODO: Can we attach all the mandatory steps directly to the conversation flow?
                         new StepDefinition
                         {
                             Id = "StepDefinition-Claim-Logout-Notification",
                             Result = new ButtonMenuResult
                             {
                                 Reply = new Reply
                                 {
                                     Text = new LocaleText
                                     {
                                         { "en-TT", "You have been logged out. Don't worry though, all the data you've given so far has been saved. Please Login again to continue." },
                                     },
                                 },
                                 Buttons = new List<Button>
                                 {
                                     new Button
                                     {
                                         Title = new LocaleText
                                         {
                                             { "en-TT", "Login" },
                                         },
                                         Value = new LocaleText
                                         {
                                             { "en-TT", "Login" },
                                         },
                                     },
                                 },
                             },
                             Type = StepType.LogoutNotificationStep,
                         },
                    },
                }
            };
        }
    }
}
