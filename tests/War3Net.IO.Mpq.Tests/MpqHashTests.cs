namespace War3Net.IO.Mpq.Tests
{
    [TestClass]
    public class MpqHashTests
    {
        [TestMethod]
        [DataRow("EXAMPLE", 6869011987399665552UL)]
        [DataRow("example", 6869011987399665552UL)]
        [DataRow("war3mapImported\\F\u00e4rg.txt", 0xa05554fe1a561434UL)] // World Editor 3.0.1 finds a file under it.
        public void TestGetHashedFileName(string fileName, ulong expectedHash)
        {
            Assert.AreEqual(expectedHash, MpqHash.GetHashedFileName(fileName));
        }

        [TestMethod]
        public void TestOnlyAsciiLettersAreHashedAsCapitals()
        {
            Assert.AreEqual(MpqHash.GetHashedFileName("f\u00e4rg.txt"), MpqHash.GetHashedFileName("F\u00e4RG.TXT"));
            Assert.AreNotEqual(MpqHash.GetHashedFileName("f\u00e4rg.txt"), MpqHash.GetHashedFileName("f\u00c4rg.txt"));
        }
    }
}