namespace War3Net.Build.Core.Tests.Widget
{
    [TestClass]
    public class MapDoodadsRoundTripTests
    {
        /// <summary>
        /// The bit 8, which has no name, is set in the states 10 and 14 of doodads in the scenario (1)SilverpineSprint.
        /// </summary>
        [DataTestMethod]
        [DataRow((byte)10, DoodadState.Normal)]
        [DataRow((byte)14, DoodadState.Normal | DoodadState.WithZ)]
        [DataRow((byte)255, DoodadState.NonSolidVisible | DoodadState.Normal | DoodadState.WithZ | DoodadState.Flag7)]
        public void TestAStateWithBitsThatHaveNoNameIsKept(byte state, DoodadState namedBits)
        {
            var mapDoodads = new MapDoodads(MapWidgetsFormatVersion.v8, MapWidgetsSubVersion.v11, true);
            mapDoodads.Doodads.Add(new DoodadData
            {
                TypeId = "LTlt".FromRawcode(),
                SkinId = "LTlt".FromRawcode(),
                State = (DoodadState)state,
                Life = 100,
            });

            var actual = SerializationTestHelper<MapDoodads>.AssertRoundTrip(SerializationTestHelper<MapDoodads>.Write(mapDoodads)).Doodads.Single().State;

            Assert.AreEqual(state, (byte)actual);
            Assert.IsTrue(actual.HasFlag(namedBits));
        }
    }
}