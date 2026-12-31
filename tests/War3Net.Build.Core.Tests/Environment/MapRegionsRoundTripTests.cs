namespace War3Net.Build.Core.Tests.Environment
{
    [TestClass]
    public class MapRegionsRoundTripTests
    {
        /// <summary>
        /// The four rains with a splash that World Editor 3.0.1 has in its list, for a region and for the whole map.
        /// </summary>
        [DataTestMethod]
        [DataRow("RAhs", WeatherType.AshenvaleHeavyRainSplash)]
        [DataRow("RAls", WeatherType.AshenvaleLightRainSplash)]
        [DataRow("RLhs", WeatherType.LordaeronHeavyRainSplash)]
        [DataRow("RLls", WeatherType.LordaeronLightRainSplash)]
        public void TestRainWithASplashIsRead(string code, WeatherType weatherType)
        {
            Assert.AreEqual(code.FromRawcode(), (int)weatherType);

            var mapRegions = new MapRegions(MapRegionsFormatVersion.v5);
            mapRegions.Regions.Add(new Build.Environment.Region
            {
                Name = "Rain",
                WeatherType = weatherType,
                AmbientSound = string.Empty,
            });

            var region = SerializationTestHelper<MapRegions>.AssertRoundTrip(SerializationTestHelper<MapRegions>.Write(mapRegions)).Regions.Single();
            Assert.AreEqual(weatherType, region.WeatherType);

            var mapInfo = Build.MapFactory.Info();
            mapInfo.GlobalWeather = weatherType;

            var actual = SerializationTestHelper<MapInfo>.AssertRoundTrip(SerializationTestHelper<MapInfo>.Write(mapInfo));
            Assert.AreEqual(weatherType, actual.GlobalWeather);
        }
    }
}