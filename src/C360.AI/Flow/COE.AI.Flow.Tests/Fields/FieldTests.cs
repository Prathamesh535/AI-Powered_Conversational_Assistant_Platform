using COE.AI.Common.Exceptions.Data;
using COE.AI.Common.Exceptions.Fields;
using COE.AI.Flow.Contracts.Fields;
using COE.AI.Flow.Core.Fields;
using COE.AI.Flow.Data.Static.ConversationFlow;
using COE.AI.Flow.Models.Fields;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;

namespace COE.AI.Flow.Tests.Fields
{
    [TestClass]
    public class FieldTests
    {
        private List<Field> ConversationData { get; set; }

        private IFieldsResolver FieldsResolverService { get; set; }

        public FieldTests()
        {
            this.ConversationData = FieldDataProvider.GetGenericFields();
            this.FieldsResolverService = new FieldsResolver(null);
        }   

        [TestMethod]
        public void TestSerialization()
        {
            var jsonString = JsonConvert.SerializeObject(this.ConversationData);
            Assert.IsNotNull(jsonString);
        }

        [TestMethod]
        public void TestGettingValueFromField()
        {
            var jsonString = JsonConvert.SerializeObject(this.ConversationData);

            // Test deserialization using the model
            var fields = JsonConvert.DeserializeObject<List<Field>>(jsonString);

            // Keys to success
            var key0 = "InsuranceCost";
            var key1 = "HadThirdPartyInjury";
            var key2 = "ThirdPartyInjuries[0].Role";
            var key3 = "ThirdPartyInjuries[0].ContactNumbers[0].IsPrimary";
            var key4 = "ThirdPartyInjuries[0].ContactNumbers[1].ContactNumber";
            var key5 = "ThirdPartyInjuries[0].ContactNumbers[1].Type";
            var key6 = "PhoneNumbers[0]";
            var key7 = "PhoneNumbers[3]";
            var key8 = "PhoneNumbers[5]";
            var key9 = "ThirdPartyInjuries[0].ContactNumbers[1].CreatedOn";

            // Keys to failure
            var key10 = "ThirdPartyInjuries[0]";
            var key11 = "ThirdPartyInjuries[0].ContactNumbers[1]";
            var key12 = "driver";
            var key13 = "PhoneNumbers[6]";
            var key14 = "ThirdPartyInjuries[0].ContactNumbers[1].ContactNumber.Test";

            // Asserting success
            var value0 = this.FieldsResolverService.GetValueFromField(fields, key0);
            var value1 = this.FieldsResolverService.GetValueFromField(fields, key1);
            var value2 = this.FieldsResolverService.GetValueFromField(fields, key2);
            var value3 = this.FieldsResolverService.GetValueFromField(fields, key3);
            var value4 = this.FieldsResolverService.GetValueFromField(fields, key4);
            var value5 = this.FieldsResolverService.GetValueFromField(fields, key5);
            var value6 = this.FieldsResolverService.GetValueFromField(fields, key6);
            var value7 = this.FieldsResolverService.GetValueFromField(fields, key7);
            var value8 = this.FieldsResolverService.GetValueFromField(fields, key8);
            var value9 = this.FieldsResolverService.GetValueFromField(fields, key9);

            Assert.AreEqual(value0, 123.45);
            Assert.IsTrue((bool)value1);
            Assert.AreEqual(value2, "Passenger");
            Assert.AreEqual(value3, true);
            Assert.AreEqual(value4, "123456879");
            Assert.AreEqual(value5, "Home");
            Assert.AreEqual(value6, "1234");
            Assert.AreEqual(value7, "0123");
            Assert.AreEqual(value8, "6789");
            Assert.AreEqual(((DateTime)value9).Year, 2022);
            Assert.AreEqual(((DateTime)value9).Month, 10);
            Assert.AreEqual(((DateTime)value9).Day, 3);

            object value10, value11, value12, value13, value14;
            // Asserting failure
            Assert.ThrowsException<DataOverflowException>(()  => value10 = this.FieldsResolverService.GetValueFromField(fields, key10));
            Assert.ThrowsException<DataOverflowException>(()  => value11 = this.FieldsResolverService.GetValueFromField(fields, key11));
            Assert.ThrowsException<FieldNotFoundException>(() => value12 = this.FieldsResolverService.GetValueFromField(fields, key12));
            Assert.ThrowsException<FieldNotFoundException>(() => value13 = this.FieldsResolverService.GetValueFromField(fields, key13));
            Assert.ThrowsException<KeyOverflowException>(()   => value14 = this.FieldsResolverService.GetValueFromField(fields, key14));
        }

        [TestMethod]
        public void TestSettingValueInField()
        {
            var jsonString = JsonConvert.SerializeObject(this.ConversationData);

            // Test deserialization using the model
            var fields = JsonConvert.DeserializeObject<List<Field>>(jsonString);

            // Keys to success
            var key0 = "InsuranceCost";
            var key1 = "HadThirdPartyInjury";
            var key2 = "ThirdPartyInjuries[0].Role";
            var key3 = "ThirdPartyInjuries[0].ContactNumbers[0].IsPrimary";
            var key4 = "ThirdPartyInjuries[0].ContactNumbers[1].ContactNumber";
            var key5 = "ThirdPartyInjuries[0].ContactNumbers[1].Type";
            var key6 = "PhoneNumbers[0]";
            var key7 = "PhoneNumbers[3]";
            var key8 = "PhoneNumbers[5]";
            var key9 = "ThirdPartyInjuries[0].ContactNumbers[1].CreatedOn";

            // Asserting success
            var value0 = this.FieldsResolverService.GetValueFromField(fields, key0);
            Assert.AreEqual(value0, 123.45);
            var newValue0 = 234.56;
            this.FieldsResolverService.SetValueInField(fields, key0, newValue0);
            value0 = this.FieldsResolverService.GetValueFromField(fields, key0);
            Assert.AreEqual(value0, newValue0);

            var value1 = this.FieldsResolverService.GetValueFromField(fields, key1);
            Assert.IsTrue((bool)value1);
            var newValue1 = false;
            this.FieldsResolverService.SetValueInField(fields, key1, newValue1);
            value1 = this.FieldsResolverService.GetValueFromField(fields, key1);
            Assert.AreEqual((bool)value1, newValue1);

            var value2 = this.FieldsResolverService.GetValueFromField(fields, key2);
            Assert.AreEqual(value2, "Passenger");
            var newValue2 = "Driver";
            this.FieldsResolverService.SetValueInField(fields, key2, newValue2);
            value2 = this.FieldsResolverService.GetValueFromField(fields, key2);
            Assert.AreEqual(value2, newValue2);

            var value3 = this.FieldsResolverService.GetValueFromField(fields, key3);
            Assert.AreEqual(value3, true);
            var newValue3 = false;
            this.FieldsResolverService.SetValueInField(fields, key3, newValue3);
            value3 = this.FieldsResolverService.GetValueFromField(fields, key3);
            Assert.AreEqual(value3, newValue3);

            var value4 = this.FieldsResolverService.GetValueFromField(fields, key4);
            Assert.AreEqual(value4, "123456879");
            var newValue4 = "987654321";
            this.FieldsResolverService.SetValueInField(fields, key4, newValue4);
            value4 = this.FieldsResolverService.GetValueFromField(fields, key4);
            Assert.AreEqual(value4, newValue4);

            var value5 = this.FieldsResolverService.GetValueFromField(fields, key5);
            Assert.AreEqual(value5, "Home");
            var newValue5 = "Work";
            this.FieldsResolverService.SetValueInField(fields, key5, newValue5);
            value5 = this.FieldsResolverService.GetValueFromField(fields, key5);
            Assert.AreEqual(value5, newValue5);

            var value6 = this.FieldsResolverService.GetValueFromField(fields, key6);
            Assert.AreEqual(value6, "1234");
            var newValue6 = "4321";
            this.FieldsResolverService.SetValueInField(fields, key6, newValue6);
            value6 = this.FieldsResolverService.GetValueFromField(fields, key6);
            Assert.AreEqual(value6, newValue6);

            var value7 = this.FieldsResolverService.GetValueFromField(fields, key7);
            Assert.AreEqual(value7, "0123");
            var newValue7 = "3210";
            this.FieldsResolverService.SetValueInField(fields, key7, newValue7);
            value7 = this.FieldsResolverService.GetValueFromField(fields, key7);
            Assert.AreEqual(value7, newValue7);

            var value8 = this.FieldsResolverService.GetValueFromField(fields, key8);
            Assert.AreEqual(value8, "6789");
            var newValue8 = "9876";
            this.FieldsResolverService.SetValueInField(fields, key8, newValue8);
            value8 = this.FieldsResolverService.GetValueFromField(fields, key8);
            Assert.AreEqual(value8, newValue8);

            var value9 = this.FieldsResolverService.GetValueFromField(fields, key9);
            Assert.AreEqual(((DateTime)value9).Year, 2022);
            Assert.AreEqual(((DateTime)value9).Month, 10);
            Assert.AreEqual(((DateTime)value9).Day, 3);
            var newValue9 = "2021-12-07";
            this.FieldsResolverService.SetValueInField(fields, key9, newValue9);
            value9 = this.FieldsResolverService.GetValueFromField(fields, key9);
            Assert.AreEqual(((DateTime)value9).Year, 2021);
            Assert.AreEqual(((DateTime)value9).Month, 12);
            Assert.AreEqual(((DateTime)value9).Day, 7);
        }

        [TestMethod]
        public void TestGettingFieldsFromDefinitions()
        {
            var definitions = ConversationFlowStaticDataProvider.CreateStaticDataSchema();
            var fields = this.FieldsResolverService.GetFieldsFromDefinitions(definitions);

            Assert.IsNotNull(fields);
            Assert.AreEqual(definitions.Count, fields.Count);

            for (int i = 0; i < fields.Count; i++)
            {
                var field = fields[i];
                var definition = definitions[i];

                Assert.IsNotNull(field);
                Assert.IsNotNull(definition);

                Assert.AreEqual(field.Key, definition.Key);
                Assert.AreEqual(field.Type, definition.Type);
                Assert.AreEqual(field.ValueType, definition.ValueType);
                
                if (field.Subfields == null)
                {
                    Assert.IsNull(definition.Subfields);
                }
                else
                {
                    Assert.AreEqual(field.Subfields.Count, definition.Subfields.Count);
                }
            }
        }
    }
}
