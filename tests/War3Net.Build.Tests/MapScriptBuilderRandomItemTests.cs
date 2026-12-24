namespace War3Net.Build.Tests
{
    [TestClass]
    public class MapScriptBuilderRandomItemTests
    {
        private const string MapFolder = "MapFiles/TestGenerateUnitData";

        [TestMethod]
        public void TestRandomItemsAreCreatedAsWorldEditorDoes()
        {
            var script = File.ReadAllText(TestDataProvider.GetPath($"{MapFolder}/war3map.j"));
            var start = script.IndexOf("function CreateAllItems ", StringComparison.Ordinal);
            var expected = script[start..script.IndexOf("endfunction", start, StringComparison.Ordinal)];

            var actual = GenerateCreateAllItems(OpenMap()).Replace("endfunction", string.Empty, StringComparison.Ordinal);

            CollectionAssert.AreEqual(GetSortedLines(expected), GetSortedLines(actual));
        }

        [TestMethod]
        public void TestEquipmentIsCreatedByName()
        {
            var map = OpenMap();
            var randomItem = map.Units!.Units.Where(unit => unit.IsRandomItem()).Select(unit => unit.RandomData).OfType<RandomUnitAny>().First();
            randomItem.Level = 8;
            randomItem.Class = ItemClass.Equipment;

            StringAssert.Contains(GenerateCreateAllItems(map), "ChooseRandomItemEx( ITEM_TYPE_EQUIPMENT, 8 )");
        }

        private static Map OpenMap()
        {
            return Map.Open(TestDataProvider.GetPath(MapFolder), MapFiles.Info | MapFiles.Units);
        }

        private static string GenerateCreateAllItems(Map map)
        {
            using var stringWriter = new StringWriter();
            stringWriter.NewLine = JassSymbol.CarriageReturnLineFeed;
            using var writer = new IndentedTextWriter(stringWriter);
            new MapScriptBuilder().GenerateCreateAllItems(map, writer);

            return stringWriter.ToString();
        }

        /// <summary>
        /// World Editor saved the script with the items in another order than in the units file, and with more parentheses and spaces.
        /// </summary>
        private static string[] GetSortedLines(string script)
        {
            return script
                .Split('\n')
                .Select(line => new string(line.Where(c => !char.IsWhiteSpace(c) && c != '(' && c != ')').ToArray()))
                .Where(line => line.Length > 0)
                .OrderBy(line => line, StringComparer.Ordinal)
                .ToArray();
        }
    }
}