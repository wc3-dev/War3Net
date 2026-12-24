namespace War3Net.Build.Core.Tests.Providers
{
    [TestClass]
    public class RandomItemProviderTests
    {
        [TestMethod]
        [DynamicData(nameof(GetRandomItems), DynamicDataSourceType.Method)]
        public void TestGetRandomItemTypeCode(string expectedRawcode, ItemClass itemClass, int level)
        {
            var actualTypeCode = RandomItemProvider.GetRandomItemTypeCode(itemClass, level);
            Assert.AreEqual(expectedRawcode, actualTypeCode.ToRawcode());

            Assert.IsTrue(RandomItemProvider.IsRandomItem(actualTypeCode, out var actualItemClass, out var actualLevel));
            Assert.AreEqual(itemClass, actualItemClass);
            Assert.AreEqual(level, actualLevel);
        }

        [DataTestMethod]
        [DataRow("YhI1")]
        [DataRow("YqI1")]
        [DataRow("YZI1")]
        [DataRow("YYU1")]
        [DataRow("ratf")]
        public void TestIsNotRandomItem(string rawcode)
        {
            Assert.IsFalse(RandomItemProvider.IsRandomItem(rawcode.FromRawcode(), out _, out _));
        }

        private static IEnumerable<object[]> GetRandomItems()
        {
            yield return new object[] { "YiI5", ItemClass.Permanent, 5 };
            yield return new object[] { "YjI1", ItemClass.Charged, 1 };
            yield return new object[] { "YkI2", ItemClass.PowerUp, 2 };
            yield return new object[] { "YlI2", ItemClass.Artifact, 2 };
            yield return new object[] { "YmI4", ItemClass.Purchasable, 4 };
            yield return new object[] { "YnI5", ItemClass.Campaign, 5 };
            yield return new object[] { "YoI6", ItemClass.Miscellaneous, 6 };
            yield return new object[] { "YpI8", ItemClass.Equipment, 8 };
            yield return new object[] { "YYI7", ItemClass.Any, 7 };
            yield return new object[] { "YYI/", ItemClass.Any, -1 };
        }
    }
}