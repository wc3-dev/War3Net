namespace War3Net.Build.Core.Tests.Script
{
    /// <summary>
    /// A trigger strings file that is read and written back unchanged comes back byte for byte: its byte order mark, its line
    /// endings and whether its last line ends with one are kept.
    /// </summary>
    [TestClass]
    public class TriggerStringsRoundTripTests
    {
        [TestMethod]
        public void TestWorldEditorFileIsWrittenBackAsItWasRead()
        {
            // Saved by World Editor 3.00: a UTF-8 byte order mark and CRLF line endings.
            var input = File.ReadAllBytes(TestDataProvider.GetPath("RoundTrip/WorldEditorObjects/war3map.wts"));

            CollectionAssert.AreEqual(input, RoundTrip(input));
        }

        [DataTestMethod]
        [DataRow("STRING 1\r\n{\r\nA\r\n}\r\n\r\nSTRING 2\r\n{\r\nB\r\nC\r\n}\r\n", DisplayName = "CRLF")]
        [DataRow("STRING 1\n{\nA\n}\n\nSTRING 2\n{\nB\nC\n}\n", DisplayName = "LF")]
        [DataRow("STRING 1\r\n// A comment\r\n{\r\nA\r\n}\r\n", DisplayName = "CRLF with a comment")]
        [DataRow("STRING 1\n// A comment\n// on two lines\n{\nA\n}\n", DisplayName = "LF with a comment on two lines")]
        [DataRow("STRING 1\r\n{\r\nA\r\n}", DisplayName = "CRLF, no line break at the end")]
        [DataRow("STRING 1\n{\nA\n}", DisplayName = "LF, no line break at the end")]
        [DataRow("STRING 1\n{\nA\n}\n\n\n", DisplayName = "LF, empty lines at the end")]
        [DataRow("STRING 1\r\n{\r\nA\nB\r\n}\r\n", DisplayName = "CRLF, LF in a value")]
        [DataRow("STRING 1\r\n{\r\nA\rB\r\n}\r\n", DisplayName = "CRLF, CR in a value")]
        [DataRow("STRING 1\n{\nA\r\nB\n}\n", DisplayName = "LF, CRLF in a value")]
        [DataRow("STRING 1\r\n// A comment\n// on two lines\r\n{\r\nA\r\n}\r\n", DisplayName = "CRLF, LF in a comment")]
        [DataRow("STRING 1\r\n{\r\nA\r\n}\r\n\nSTRING 2\r\n{\r\nB\r\n}\n", DisplayName = "CRLF, LF after a string")]
        [DataRow("STRING 1\r\n{\r\nA\nB\r\n}", DisplayName = "CRLF, LF in a value, no line break at the end")]
        [DataRow("STRING 1\r\n{\r\n}\r\n", DisplayName = "A value without a line")]
        [DataRow("STRING  1 \r\n{\r\nA\r\n}\r\n", DisplayName = "More spaces around the number")]
        [DataRow("STRING A\r\n{\r\nA\r\n}\r\n", DisplayName = "Another text for the number")]
        [DataRow("// Text\r\nSTRING 1\r\n{\r\nA\r\n}\r\n \r\nText\r\n", DisplayName = "Text around a string")]
        [DataRow("STRING 1\r\n{\r\nA\r\n}\r\n\r\nText", DisplayName = "Text at the end, no line break")]
        [DataRow("Text", DisplayName = "Text alone")]
        [DataRow("", DisplayName = "Nothing")]
        public void TestFileIsWrittenBackAsItWasRead(string text)
        {
            var withoutByteOrderMark = Encoding.UTF8.GetBytes(text);
            var withByteOrderMark = Encoding.UTF8.GetPreamble().Concat(withoutByteOrderMark).ToArray();

            CollectionAssert.AreEqual(withoutByteOrderMark, RoundTrip(withoutByteOrderMark));
            CollectionAssert.AreEqual(withByteOrderMark, RoundTrip(withByteOrderMark));
        }

        [TestMethod]
        public void TestBytesThatAreNotValidUtf8AreWrittenBack()
        {
            // In a value, as in the campaign map BonusCredits, and after the last string.
            var input = Encoding.Latin1.GetBytes("STRING 1\r\n{\r\nA\u00EE\u00EE\u00B1\r\n}\r\n\r\nSTRING 2\r\n{\r\nB\r\n}\r\n\r\n\u00A8\u0001\n");

            CollectionAssert.AreEqual(input, RoundTrip(input));

            using var reader = new StreamReader(new MemoryStream(input));
            var triggerStrings = reader.ReadTriggerStrings();
            Assert.AreEqual("A\uFFFD\uFFFD", triggerStrings.Strings[0].Value);
            CollectionAssert.AreEqual(input, Write(triggerStrings));
        }

        [TestMethod]
        public void TestOnlyAChangedStringIsWrittenAnew()
        {
            var input = Encoding.Latin1.GetBytes("STRING 1\r\n{\r\nA\nB\u00EE\r\n}\r\n\nSTRING 2\r\n// A\n// B\r\n{\r\nA\nB\r\n}\r\n");
            using var reader = new StreamReader(new MemoryStream(input), UTF8EncodingProvider.StrictUTF8);
            var triggerStrings = reader.ReadTriggerStrings();
            triggerStrings.Strings[1].Value = "C\r\nD";
            triggerStrings.Strings.Add(new TriggerString { EmptyLineCount = 1, Key = 3, KeyPrecision = 1, Value = "E" });

            CollectionAssert.AreEqual(
                Encoding.Latin1.GetBytes("STRING 1\r\n{\r\nA\nB\u00EE\r\n}\r\n\r\nSTRING 2\r\n// A\r\n// B\r\n{\r\nC\r\nD\r\n}\r\n\r\nSTRING 3\r\n{\r\nE\r\n}\r\n"),
                Write(triggerStrings));
        }

        [TestMethod]
        public void TestAStringThatWasTheLastIsFollowedByALineBreak()
        {
            var input = Encoding.UTF8.GetBytes("STRING 1\r\n{\r\nA\nB\r\n}");
            using var reader = new StreamReader(new MemoryStream(input), UTF8EncodingProvider.StrictUTF8);
            var triggerStrings = reader.ReadTriggerStrings();
            triggerStrings.Strings.Add(new TriggerString { Key = 2, KeyPrecision = 1, Value = "C" });

            CollectionAssert.AreEqual(Encoding.UTF8.GetBytes("STRING 1\r\n{\r\nA\nB\r\n}\r\nSTRING 2\r\n{\r\nC\r\n}"), Write(triggerStrings));
        }

        [TestMethod]
        public void TestAFileInUtf16IsStillReadAndWritten()
        {
            var input = Encoding.Unicode.GetPreamble().Concat(Encoding.Unicode.GetBytes("STRING 1\r\n{\r\n\u00C5\n\u00C4\r\n}\r\n")).ToArray();
            foreach (var encoding in new[] { Encoding.UTF8, Encoding.Unicode })
            {
                using var reader = new StreamReader(new MemoryStream(input), encoding);
                var triggerStrings = reader.ReadTriggerStrings();
                Assert.AreEqual("\u00C5\r\n\u00C4", triggerStrings.Strings.Single().Value);

                using var output = new MemoryStream();
                using var writer = new StreamWriter(output, Encoding.Unicode);
                writer.WriteTriggerStrings(triggerStrings);
                writer.Flush();
                CollectionAssert.AreEqual(input, output.ToArray());
            }
        }

        [TestMethod]
        public void TestAReaderWhoseEncodingHasAByteOrderMarkDoesNotAddOne()
        {
            var input = Encoding.UTF8.GetBytes("STRING 1\r\n{\r\nA\r\n}\r\n");

            using var reader = new StreamReader(new MemoryStream(input), Encoding.UTF8);
            var triggerStrings = reader.ReadTriggerStrings();

            CollectionAssert.AreEqual(input, Write(triggerStrings));
        }

        [TestMethod]
        public void TestAValueOnSeveralLinesIsStillJoinedWithCrlf()
        {
            using var reader = new StreamReader(new MemoryStream(Encoding.UTF8.GetBytes("STRING 1\n{\nB\nC\n}\n")), UTF8EncodingProvider.StrictUTF8);

            Assert.AreEqual("B\r\nC", reader.ReadTriggerStrings().Strings.Single().Value);
        }

        [TestMethod]
        public void TestAChangedValueIsWrittenWithTheFileLineEndings()
        {
            var input = Encoding.UTF8.GetBytes("STRING 1\n{\nA\n}\n");
            using var reader = new StreamReader(new MemoryStream(input), UTF8EncodingProvider.StrictUTF8);
            var triggerStrings = reader.ReadTriggerStrings();
            triggerStrings.Strings.Single().Value = "B\r\nC";

            CollectionAssert.AreEqual(Encoding.UTF8.GetBytes("STRING 1\n{\nB\nC\n}\n"), Write(triggerStrings));
        }

        [TestMethod]
        public void TestANewFileIsWrittenAsBefore()
        {
            var triggerStrings = new TriggerStrings();
            triggerStrings.Strings.Add(new TriggerString { Key = 1, KeyPrecision = 1, Value = "A" });

            var newLine = System.Environment.NewLine;
            CollectionAssert.AreEqual(Encoding.UTF8.GetBytes($"STRING 1{newLine}{{{newLine}A{newLine}}}{newLine}"), Write(triggerStrings));
        }

        /// <summary>
        /// Reads and writes the file as Map does, with a strict UTF-8 encoding that has no byte order mark.
        /// </summary>
        private static byte[] RoundTrip(byte[] input)
        {
            using var reader = new StreamReader(new MemoryStream(input), UTF8EncodingProvider.StrictUTF8);
            return Write(reader.ReadTriggerStrings());
        }

        private static byte[] Write(TriggerStrings triggerStrings)
        {
            using var output = new MemoryStream();
            using var writer = new StreamWriter(output, UTF8EncodingProvider.StrictUTF8);
            writer.WriteTriggerStrings(triggerStrings);
            writer.Flush();
            return output.ToArray();
        }
    }
}