namespace War3Net.Build.Core.Tests.Info
{
    [TestClass]
    public class MapInfoRoundTripTests
    {
        /// <summary>
        /// The campaign maps of patch 2.0.4 were saved by the builds 6117 and 6127, with format 39 but no HUD race for each player.
        /// World Editor 3.0.1 reads the players' HUD race from build 6140 on, whichever game version the file has.
        /// </summary>
        [DataTestMethod]
        [DataRow(6117, false)]
        [DataRow(6127, false)]
        [DataRow(6139, false)]
        [DataRow(6140, true)]
        [DataRow(7000, true)]
        [DataRow(7003, true)]
        public void TestPlayersHaveAHudRaceFromBuild6140On(int editorVersion, bool hasRaceHud)
        {
            var mapInfo = Build.MapFactory.Info();
            mapInfo.FormatVersion = MapInfoFormatVersion.v39;
            mapInfo.EditorVersion = (EditorVersion)editorVersion;
            mapInfo.Players.Clear();
            mapInfo.Players.Add(CreatePlayer(3, "Thrall"));
            mapInfo.Players.Add(CreatePlayer(4, "Cairne"));

            var input = SerializationTestHelper<MapInfo>.Write(mapInfo);

            // Number, controller, race, HUD race and flags are right before the name.
            var expectedNumbers = hasRaceHud ? new[] { 4, 1, 2, 128, 1 } : new[] { 4, 1, 2, 1 };
            var name = input.AsSpan().IndexOf(Encoding.UTF8.GetBytes("Cairne"));
            var actualNumbers = expectedNumbers.Select((_, i) => BitConverter.ToInt32(input, name + (4 * (i - expectedNumbers.Length)))).ToArray();
            CollectionAssert.AreEqual(expectedNumbers, actualNumbers);

            var players = SerializationTestHelper<MapInfo>.AssertRoundTrip(input).Players;

            CollectionAssert.AreEqual(new[] { "Thrall", "Cairne" }, players.Select(player => player.Name).ToArray());
            Assert.IsTrue(players.All(player => player.RaceHud == (hasRaceHud ? PlayerRaceHud.Forsaken : PlayerRaceHud.Selectable)));
        }

        private static PlayerData CreatePlayer(int id, string name)
        {
            return new PlayerData(id)
            {
                Controller = PlayerController.User,
                Race = PlayerRace.Orc,
                RaceHud = PlayerRaceHud.Forsaken,
                Flags = PlayerFlags.FixedStartPosition,
                Name = name,
                EnemyLowPriorityFlags = new Bitmask32(0),
                EnemyHighPriorityFlags = new Bitmask32(0),
            };
        }
    }
}