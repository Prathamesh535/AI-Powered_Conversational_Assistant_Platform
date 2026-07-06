using COE.AI.Flow.Core.Fields;
using COE.AI.Flow.Contracts.Fields;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Text;

namespace COE.AI.Flow.Tests.Fields
{
    [TestClass]
    public class ObjectFieldMapperTest
    {
        private IFieldsResolver FieldsResolverService { get; set; }

        public ObjectFieldMapperTest()
        {
            this.FieldsResolverService = new FieldsResolver(null);
        }

        [TestMethod]
        public void TestAccessingFromJsonString()
        {
            var jsonString = FieldDataProvider.GetTestUserJsonText();
            Assert.IsNotNull(jsonString);

            var jsonObject = (object)JObject.Parse(jsonString);

            var key1 = "firstName";
            var key2 = "lastLoggedInTime";
            var key3 = "customerDetails.customer.linkedAuth";
            var key4 = "customerDetails.customer.addresses.res.city";
            var key5 = "customerDetails.customer.employers[0].title";
            var key6 = "clientExpiresIn";
            var key7 = "testFloatProp";
            var key8 = "customerDetails.customer.originalSourceIds[0].id";
            var key9 = "customerDetails.customer.originalSourceIds[1].source";
            var key0 = "customerDetails.customer.testStringArray[1]";

            var key = "customerDetails.customer.title";

            var value1 = this.FieldsResolverService.GetValueFromObject(jsonObject, key1);
            var value2 = this.FieldsResolverService.GetValueFromObject(jsonObject, key2);
            var value3 = this.FieldsResolverService.GetValueFromObject(jsonObject, key3);
            var value4 = this.FieldsResolverService.GetValueFromObject(jsonObject, key4);
            var value5 = this.FieldsResolverService.GetValueFromObject(jsonObject, key5);
            var value6 = this.FieldsResolverService.GetValueFromObject(jsonObject, key6);
            var value7 = this.FieldsResolverService.GetValueFromObject(jsonObject, key7);
            var value8 = this.FieldsResolverService.GetValueFromObject(jsonObject, key8);
            var value9 = this.FieldsResolverService.GetValueFromObject(jsonObject, key9);
            var value0 = this.FieldsResolverService.GetValueFromObject(jsonObject, key0);

            var value = this.FieldsResolverService.GetValueFromObject(jsonObject, key);


            Assert.IsNotNull(value1);
            Assert.IsNotNull(value2);
            Assert.IsNotNull(value3);
            Assert.IsNotNull(value4);
            Assert.IsNotNull(value5);
            Assert.IsNotNull(value6);
            Assert.IsNotNull(value7);
            Assert.IsNotNull(value8);
            Assert.IsNotNull(value9);
            Assert.IsNotNull(value0);

            Assert.IsNull(value);

            Assert.IsTrue((string)value1 == "Manuela");
            Assert.IsTrue(((DateTime)value2).Year == 2022);
            Assert.IsTrue(((DateTime)value2).Month == 5);
            Assert.IsTrue(((DateTime)value2).Day == 11);
            Assert.IsTrue((bool)value3 == false);
            Assert.IsTrue((string)value4 == "PORT-OF-SPAIN");
            Assert.IsTrue((string)value5 == "teacher");
            Assert.IsTrue((int)value6 == 60);
            Assert.IsTrue((float)value7 == 1.25);
            Assert.IsTrue((string) value8 == "0000664244");
            Assert.IsTrue((string) value9 == "MDM");
            Assert.IsTrue((string) value0 == "EFGH");
        }

        [TestMethod]
        public void TestSettingInObject()
        {
            var jsonString = FieldDataProvider.GetTestUserJsonText();
            var arrayString = @"[1, 2, 3, 4]";

            Assert.IsNotNull(jsonString);

            var jsonObject = (object)JObject.Parse(jsonString);
            var jsonArray = JArray.Parse(arrayString);

            var key1 = "firstName";
            var key2 = "lastLoggedInTime";
            var key3 = "customerDetails.customer.linkedAuth";
            var key4 = "customerDetails.customer.addresses.res.city";
            var key5 = "customerDetails.customer.employers[0].title";
            var key6 = "clientExpiresIn";
            var key7 = "testFloatProp";
            var key8 = "customerDetails.customer.originalSourceIds[0].id";
            var key9 = "customerDetails.customer.originalSourceIds[1].source";
            var key0 = "customerDetails.customer.testStringArray[1]";

            var key11 = "[0]";

            var key = "customerDetails.customer.title";

            var value1 = this.FieldsResolverService.GetValueFromObject(jsonObject, key1);
            Assert.IsTrue((string)value1 == "Manuela");
            var newFirst1 = "John";
            jsonObject = this.FieldsResolverService.SetValueInObject(jsonObject, key1, newFirst1);
            value1 = this.FieldsResolverService.GetValueFromObject(jsonObject, key1);
            Assert.IsTrue((string)value1 == newFirst1);

            var value2 = this.FieldsResolverService.GetValueFromObject(jsonObject, key2);
            Assert.IsTrue(((DateTime)value2).Year == 2022);
            Assert.IsTrue(((DateTime)value2).Month == 5);
            Assert.IsTrue(((DateTime)value2).Day == 11);
            var newValue2 = "2023-06-21T07:26:41.618Z";
            jsonObject = this.FieldsResolverService.SetValueInObject(jsonObject, key2, newValue2);
            value2 = this.FieldsResolverService.GetValueFromObject(jsonObject, key2);
            Assert.IsTrue(((DateTime)value2).Year == 2023);
            Assert.IsTrue(((DateTime)value2).Month == 6);
            Assert.IsTrue(((DateTime)value2).Day == 21);

            var value3 = this.FieldsResolverService.GetValueFromObject(jsonObject, key3);
            Assert.IsTrue(!(bool)value3);
            var newValue3 = true;
            jsonObject = this.FieldsResolverService.SetValueInObject(jsonObject, key3, newValue3);
            value3 = this.FieldsResolverService.GetValueFromObject(jsonObject, key3);
            Assert.IsTrue((bool)value3);

            var value4 = this.FieldsResolverService.GetValueFromObject(jsonObject, key4);
            Assert.IsTrue((string)value4 == "PORT-OF-SPAIN");
            var newValue4 = "New York";
            jsonObject = this.FieldsResolverService.SetValueInObject(jsonObject, key4, newValue4);
            value4 = this.FieldsResolverService.GetValueFromObject(jsonObject, key4);
            Assert.IsTrue((string)value4 == newValue4);

            var value5 = this.FieldsResolverService.GetValueFromObject(jsonObject, key5);
            Assert.IsTrue((string)value5 == "teacher");
            var newValue5 = "Professor";
            jsonObject = this.FieldsResolverService.SetValueInObject(jsonObject, key5, newValue5);
            value5 = this.FieldsResolverService.GetValueFromObject(jsonObject, key5);
            Assert.IsTrue((string)value5 == newValue5);

            var value6 = this.FieldsResolverService.GetValueFromObject(jsonObject, key6);
            Assert.IsTrue((int)value6 == 60);
            var newValue6 = 75;
            jsonObject = this.FieldsResolverService.SetValueInObject(jsonObject, key6, newValue6);
            value6 = this.FieldsResolverService.GetValueFromObject(jsonObject, key6);
            Assert.IsTrue((int)value6 == newValue6);

            var value7 = this.FieldsResolverService.GetValueFromObject(jsonObject, key7);
            Assert.IsTrue((float)value7 == 1.25);
            var newValue7 = 2.5;
            jsonObject = this.FieldsResolverService.SetValueInObject(jsonObject, key7, newValue7);
            value7 = this.FieldsResolverService.GetValueFromObject(jsonObject, key7);
            Assert.IsTrue((float)value7 == newValue7);

            var value8 = this.FieldsResolverService.GetValueFromObject(jsonObject, key8);
            Assert.IsTrue((string)value8 == "0000664244");
            var newValue8 = "012300";
            jsonObject = this.FieldsResolverService.SetValueInObject(jsonObject, key8, newValue8);
            value8 = this.FieldsResolverService.GetValueFromObject(jsonObject, key8);
            Assert.IsTrue((string)value8 == newValue8);

            var value9 = this.FieldsResolverService.GetValueFromObject(jsonObject, key9);
            Assert.IsTrue((string)value9 == "MDM");
            var newValue9 = "MSM";
            jsonObject = this.FieldsResolverService.SetValueInObject(jsonObject, key9, newValue9);
            value9 = this.FieldsResolverService.GetValueFromObject(jsonObject, key9);
            Assert.IsTrue((string)value9 == newValue9);

            var value0 = this.FieldsResolverService.GetValueFromObject(jsonObject, key0);
            Assert.IsTrue((string)value0 == "EFGH");
            var newValue0 = "IJKL";
            jsonObject = this.FieldsResolverService.SetValueInObject(jsonObject, key0, newValue0);
            value0 = this.FieldsResolverService.GetValueFromObject(jsonObject, key0);
            Assert.IsTrue((string)value0 == newValue0);

            var value = this.FieldsResolverService.GetValueFromObject(jsonObject, key);
            Assert.IsNull(value);
            var newValue = "Not Null";
            jsonObject = this.FieldsResolverService.SetValueInObject(jsonObject, key, newValue);
            value = this.FieldsResolverService.GetValueFromObject(jsonObject, key);
            Assert.IsNotNull(value);
            Assert.IsTrue((string)value == newValue);

            var value11 = this.FieldsResolverService.GetValueFromObject(jsonArray, key11);
            Assert.AreEqual(value11, 1);
            var newValue11 = 10;
            jsonObject = this.FieldsResolverService.SetValueInObject(jsonArray, key11, newValue11);
            value11 = this.FieldsResolverService.GetValueFromObject(jsonObject, key11);
            Assert.AreEqual(value11, newValue11);
        }
    }
}
