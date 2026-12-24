namespace War3Net.Build.Core.Tests.Widget
{
    [TestClass]
    public class MapUnitsRoundTripTests
    {
        [TestMethod]
        public void TestRandomItemsHaveTheClassWorldEditorGaveThem()
        {
            // World Editor's script beside the file has the same levels and classes: ChooseRandomItemEx( ITEM_TYPE_PERMANENT, 0 ).
            var mapUnits = SerializationTestHelper<MapUnits>.AssertRoundTrip(
                File.ReadAllBytes(TestDataProvider.GetPath("MapFiles/TestGenerateUnitData/war3mapUnits.doo")));

            var expected = new[]
            {
                (0, ItemClass.Permanent),
                (1, ItemClass.Charged),
                (2, ItemClass.PowerUp),
                (3, ItemClass.Artifact),
                (4, ItemClass.Purchasable),
                (5, ItemClass.Campaign),
                (6, ItemClass.Miscellaneous),
                (-1, ItemClass.Any),
            };

            var actual = mapUnits.Units
                .Where(unit => unit.IsRandomItem())
                .Select(unit => unit.RandomData)
                .OfType<RandomUnitAny>()
                .Select(randomItem => (randomItem.Level, randomItem.Class))
                .ToArray();

            CollectionAssert.AreEqual(expected, actual);
        }

        [DataTestMethod]
        [DataRow((byte)0, ItemClass.Any)]
        [DataRow((byte)7, ItemClass.Miscellaneous)]
        [DataRow((byte)8, ItemClass.Equipment)]
        [DataRow((byte)9, (ItemClass)9)]
        [DataRow((byte)255, (ItemClass)255)]
        public void TestEveryItemClassIsRead(byte number, ItemClass itemClass)
        {
            var mapUnits = SerializationTestHelper<MapUnits>.AssertRoundTrip(TwoUnits(0, 5, 0, 0, number));

            var randomItem = (RandomUnitAny)mapUnits.Units[0].RandomData!;
            Assert.AreEqual(5, randomItem.Level);
            Assert.AreEqual(itemClass, randomItem.Class);
        }

        /// <summary>
        /// The number 641 is from ten units of the melee map (4)Roundabout. World Editor 3.0.1 keeps it, and any other number it does not know.
        /// </summary>
        [DataTestMethod]
        [DataRow(641)]
        [DataRow(3)]
        [DataRow(-1)]
        [DataRow(-7)]
        public void TestAnUnknownRandomDataModeHasNoDataAndIsKept(int randomDataMode)
        {
            var mapUnits = SerializationTestHelper<MapUnits>.AssertRoundTrip(TwoUnits(randomDataMode));

            var unit = mapUnits.Units[0];
            Assert.IsNull(unit.RandomData);
            Assert.AreEqual((RandomUnitDataMode)randomDataMode, unit.RandomDataMode);
            Assert.AreEqual(14, unit.CreationNumber);
            Assert.AreEqual(15, mapUnits.Units[1].CreationNumber);

            unit.RandomData = new RandomUnitAny();
            Assert.AreEqual(RandomUnitDataMode.Any, unit.RandomDataMode);
        }

        /// <summary>
        /// A file with two gold mines, the first of them with the given random data.
        /// </summary>
        private static byte[] TwoUnits(int randomDataMode, params byte[] randomData)
        {
            using var stream = new MemoryStream();
            using var writer = new BinaryWriter(stream);
            writer.Write(MapUnits.FileFormatSignature);
            writer.Write(8); // format version
            writer.Write(11); // sub version
            writer.Write(2); // units
            WriteGoldMine(writer, randomDataMode, randomData, 14);
            WriteGoldMine(writer, 0, new byte[4], 15);
            writer.Flush();

            return stream.ToArray();
        }

        private static void WriteGoldMine(BinaryWriter writer, int randomDataMode, byte[] randomData, int creationNumber)
        {
            writer.Write("ngol".FromRawcode()); // type
            writer.Write(0); // variation
            writer.Write(-4096f); // x
            writer.Write(-6528f); // y
            writer.Write(0f); // z
            writer.Write(4.712389f); // rotation
            writer.Write(1f); // scale x
            writer.Write(1f); // scale y
            writer.Write(1f); // scale z
            writer.Write("ngol".FromRawcode()); // skin
            writer.Write((byte)2); // flags
            writer.Write(27); // owner
            writer.Write((byte)0); // unknown
            writer.Write((byte)0); // unknown
            writer.Write(-1); // hit points
            writer.Write(-1); // mana
            writer.Write(-1); // item table
            writer.Write(0); // sets of dropped items
            writer.Write(15000); // gold
            writer.Write(-1f); // target acquisition
            writer.Write(1); // level
            writer.Write(0); // strength
            writer.Write(0); // agility
            writer.Write(0); // intelligence
            writer.Write(0); // items
            writer.Write(0); // abilities
            writer.Write(randomDataMode);
            writer.Write(randomData);
            writer.Write(-1); // player color
            writer.Write(-1); // waygate destination
            writer.Write(creationNumber);
        }
    }
}