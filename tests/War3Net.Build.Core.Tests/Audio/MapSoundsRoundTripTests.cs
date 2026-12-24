namespace War3Net.Build.Core.Tests.Audio
{
    [TestClass]
    public class MapSoundsRoundTripTests
    {
        /// <summary>
        /// The text and the number after the speaker's name do not depend on each other. The campaign map Human09 has sounds with an empty text and the number 1.
        /// </summary>
        [DataTestMethod]
        [DataRow("", 0)]
        [DataRow("", 1)]
        [DataRow("d", 0)]
        [DataRow("d", 1)]
        public void TestTheTextAndNumberAfterTheSpeakerAreRead(string text, int number)
        {
            using var stream = new MemoryStream();
            using var writer = new BinaryWriter(stream);
            writer.Write(3); // format version
            writer.Write(2); // sounds
            WriteSound(writer, "gg_snd_First", text, number);
            WriteSound(writer, "gg_snd_Second", string.Empty, 0);
            writer.Flush();

            var mapSounds = SerializationTestHelper<MapSounds>.AssertRoundTrip(stream.ToArray());

            Assert.AreEqual(2, mapSounds.Sounds.Count);
            Assert.AreEqual("gg_snd_Second", mapSounds.Sounds[1].Name);

            var sound = mapSounds.Sounds[0];
            Assert.AreEqual(12, sound.DialogueSpeakerNameKey);
            Assert.AreEqual(text, sound.Unk5);
            Assert.AreEqual(number, sound.Unk4);
            Assert.AreEqual("Hart", sound.Unk7);
            Assert.AreEqual("talk", sound.FacialAnimationLabel);
            Assert.AreEqual("group", sound.FacialAnimationGroupLabel);
            Assert.AreEqual("face.animset", sound.FacialAnimationSetFilepath);
            Assert.AreEqual(1, sound.Unk11);
        }

        private static void WriteSound(BinaryWriter writer, string name, string text, int number)
        {
            writer.WriteString(name);
            writer.WriteString("Sound\\Speech.flac");
            writer.WriteString("DefaultEAXON");
            writer.Write(0); // flags
            writer.Write(10); // fade in rate
            writer.Write(10); // fade out rate
            writer.Write(127); // volume
            writer.Write(1f); // pitch
            writer.Write(0f); // pitch variance
            writer.Write(0); // priority
            writer.Write(0); // channel
            writer.Write(0f); // minimum distance
            writer.Write(10000f); // maximum distance
            writer.Write(3000f); // distance cutoff
            writer.Write(0f); // cone angle inside
            writer.Write(0f); // cone angle outside
            writer.Write(0); // cone outside volume
            writer.Write(0f); // cone orientation x
            writer.Write(0f); // cone orientation y
            writer.Write(0f); // cone orientation z
            writer.WriteString(name);
            writer.WriteString("Speech"); // sound name
            writer.WriteString("Sound\\Speech.flac");
            writer.Write(11); // dialogue text key
            writer.WriteString(string.Empty); // unknown
            writer.Write(12); // dialogue speaker name key
            writer.WriteString(text);
            writer.Write(number);
            writer.WriteString("Hart"); // unit
            writer.WriteString("talk"); // facial animation label
            writer.WriteString("group"); // facial animation group label
            writer.WriteString("face.animset"); // facial animation set file path
            writer.Write(1); // unknown
        }
    }
}