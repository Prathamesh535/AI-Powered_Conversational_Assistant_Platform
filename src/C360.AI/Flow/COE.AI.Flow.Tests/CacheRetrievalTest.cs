using COE.AI.Flow.Models;
using COE.AI.Flow.Models.Steps.Results.ButtonMenu;
using COE.AI.Infra.Contracts.Caching;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;

namespace COE.AI.Flow.Tests
{
    [TestClass]
    public class CacheRetrievalTest : FlowTestBase
    {
        private ICacheProvider CacheProvider { get; set; }

        public CacheRetrievalTest()
        {
            this.CacheProvider = this.GetService<ICacheProvider>();
        }

        [TestMethod]
        public void TestStepResults()
        {
            ConversationFlowDefinition flowDefinition = null; // ConversationFlowDataProvider.GetMotorAccidentClaimFlowDefinition();
            var cacheKey = "FlowDefinitionExample";

            this.CacheProvider.AddOrUpdate(cacheKey, () => flowDefinition);

            var cachedDefintion = this.CacheProvider.Get<ConversationFlowDefinition>(cacheKey);

            Assert.IsNotNull(cachedDefintion);
            Assert.IsTrue(cachedDefintion.StepDefinitions.Any());
            Assert.IsTrue(cachedDefintion.StepDefinitions.First().Result.Type == StepResultType.ButtonSelect);
            Assert.IsTrue(((ButtonMenuResult)cachedDefintion.StepDefinitions.First().Result).Buttons.Count == 4);
        }

        [TestMethod]
        public void TestConversationFlowData()
        {
            var userIdentifier = "TestUser";
            var keyPrefix = $"{CacheKeyPrefixes.ConversationFormData}:{userIdentifier}";
            var cacheKey1 = $"{keyPrefix}:Motor";
            var cacheKey2 = $"{keyPrefix}:Home";

            var obj1 = new { type = "Motor", data = "test" };

            var obj2 = new { type = "Home", data = "test" };

            this.CacheProvider.AddOrUpdate(cacheKey1, () => obj1);
            this.CacheProvider.AddOrUpdate(cacheKey2, () => obj2);

            dynamic val1 = this.CacheProvider.Get<dynamic>(cacheKey1);
            dynamic val2 = this.CacheProvider.Get<dynamic>(cacheKey2);

            Assert.IsNotNull(val1);
            Assert.IsNotNull(val2);
            Assert.AreEqual(val1.type?.ToString(), "Motor");
            Assert.AreEqual(val2.type?.ToString(), "Home");

            this.CacheProvider.RemoveInBulk(keyPrefix);

            val1 = this.CacheProvider.Get<dynamic>(cacheKey1);
            val2 = this.CacheProvider.Get<dynamic>(cacheKey2);

            Assert.IsNull(val1);
            Assert.IsNull(val2);
        }

        [TestMethod]
        public void TestGettingBulkData()
        {
            var cacheKeyPrefix = "Bulk:Get";

            var cacheKeys = new List<string>();

            // Delete all the keys in bulk before starting the test for getting.
            this.CacheProvider.RemoveInBulk(cacheKeyPrefix);

            // Create a bunch of keys with the required prefix.
            for (int i = 0; i < 10; i++)
            {
                cacheKeys.Add($"{cacheKeyPrefix}:{i}");
            }

            // Add a bunch of entries in the cache, one for each key.
            foreach (var key in cacheKeys)
            {
                var index = cacheKeys.IndexOf(key);
                this.CacheProvider.AddOrUpdate(key, () => $"Entry {index}");
            }

            // Get all the entries in bulk.
            var entries = this.CacheProvider.GetInBulk<string>(cacheKeyPrefix)?.ToList();

            // Test the entries retrieved in bulk.
            Assert.IsNotNull(entries);
            Assert.IsTrue(entries.Any());
            Assert.AreEqual(10, entries.Count());

            foreach (var entry in entries)
            {
                var index = entries.IndexOf(entry);
                Assert.IsTrue(Regex.IsMatch(entry, @"Entry [0-9]"));
            }
        }
    }
}
