namespace War3Net.Build.Core.Tests.Environment
{
    [TestClass]
    public class MapEnvironmentRoundTripTests
    {
        /// <summary>
        /// The melee map (10)DustwallowKeys has a cliff type 0, and the campaign map HumanX03Interlude has COdt, which is not in the game's list of cliff types either.
        /// </summary>
        [TestMethod]
        public void TestTypesThatHaveNoNameAreKept()
        {
            var unnamedCliffType = (CliffType)"COdt".FromRawcode();
            var unnamedTerrainType = (TerrainType)"Lxyz".FromRawcode();

            var mapEnvironment = Build.MapFactory.Environment(Build.MapFactory.Info(32, 32));
            mapEnvironment.CliffTypes.Add((CliffType)0);
            mapEnvironment.CliffTypes.Add(unnamedCliffType);
            mapEnvironment.TerrainTypes.Add(unnamedTerrainType);

            var actual = SerializationTestHelper<MapEnvironment>.AssertRoundTrip(SerializationTestHelper<MapEnvironment>.Write(mapEnvironment));

            CollectionAssert.AreEqual(mapEnvironment.CliffTypes, actual.CliffTypes);
            CollectionAssert.AreEqual(mapEnvironment.TerrainTypes, actual.TerrainTypes);
        }
    }
}