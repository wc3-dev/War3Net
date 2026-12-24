namespace War3Net.Build.Core.Tests.Script
{
    /// <summary>
    /// A triggers file that is read and written back unchanged comes back byte for byte.
    /// </summary>
    [TestClass]
    public class MapTriggersRoundTripTests
    {
        /// <summary>
        /// World Editor counts a category in some files, such as that of the campaign map NightElf06Interlude, that is neither
        /// there nor listed as deleted.
        /// </summary>
        [TestMethod]
        public void TestAnItemThatIsOnlyCountedIsNotListedAsDeleted()
        {
            var triggers = new MapTriggers(MapTriggersFormatVersion.v7, MapTriggersSubVersion.v4) { GameVersion = 2 };
            triggers.TriggerItems.Add(new TriggerCategoryDefinition(TriggerItemType.RootCategory) { Name = string.Empty, IsExpanded = true, ParentId = -1 });
            triggers.TriggerItems.Add(new TriggerCategoryDefinition { Id = 0x02000000, Name = "A" });
            triggers.TriggerItems.Add(new TriggerCategoryDefinition { Id = 0x02000002, Name = "B" });
            foreach (var triggerItemType in Enum.GetValues<TriggerItemType>())
            {
                triggers.TriggerItemCounts.Add(triggerItemType, triggers.TriggerItems.Count(item => item.Type == triggerItemType));
            }

            triggers.TriggerItemCounts[TriggerItemType.Category] = 3;

            var file = SerializationTestHelper<MapTriggers>.AssertRoundTrip(SerializationTestHelper<MapTriggers>.Write(triggers));

            // It is in the list, so that a file whose items are counted anew has the same number.
            Assert.AreEqual(3, file.TriggerItems.Count(item => item.Type == TriggerItemType.Category));
            Assert.AreEqual(-1, file.TriggerItems.OfType<DeletedTriggerItem>().Single().Id);
        }

        [TestMethod]
        public void TestDeletedItemsAreWrittenBack()
        {
            using var stream = new MemoryStream();
            using var writer = new BinaryWriter(stream);
            writer.Write(MapTriggers.FileFormatSignature);
            writer.Write((int)MapTriggersSubVersion.v4);
            writer.Write((int)MapTriggersFormatVersion.v7);
            foreach (var triggerItemType in Enum.GetValues<TriggerItemType>())
            {
                // Two deleted categories, of which one has the number 0.
                var deleted = triggerItemType == TriggerItemType.Category ? new[] { 1, 0 } : Array.Empty<int>();
                writer.Write(deleted.Length);
                writer.Write(deleted.Length);
                foreach (var id in deleted)
                {
                    writer.Write(id);
                }
            }

            writer.Write(2);
            writer.Write(0);
            writer.Write(0);
            writer.Flush();

            var file = SerializationTestHelper<MapTriggers>.AssertRoundTrip(stream.ToArray());
            CollectionAssert.AreEqual(new[] { 1, 0 }, file.TriggerItems.Select(item => item.Id).ToArray());
        }
    }
}