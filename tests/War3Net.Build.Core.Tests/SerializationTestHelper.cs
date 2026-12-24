using BinaryReaderExtensions = War3Net.Build.Extensions.BinaryReaderExtensions;
using BinaryWriterExtensions = War3Net.Build.Extensions.BinaryWriterExtensions;

namespace War3Net.Build.Core.Tests
{
    internal static class SerializationTestHelper<TFile>
    {
        private static readonly MethodInfo _binaryReadMethod = typeof(BinaryReaderExtensions).GetMethod($"Read{typeof(TFile).Name}", new[] { typeof(BinaryReader) })!;
        private static readonly MethodInfo _binaryWriteMethod = typeof(BinaryWriterExtensions).GetMethod(nameof(BinaryWriter.Write), new[] { typeof(BinaryWriter), typeof(TFile) })!;

        internal static void RunBinaryRWTest(string filePath)
        {
            using var expectedStream = MpqFile.OpenRead(filePath);
            using var reader = new BinaryReader(expectedStream);
            var parsedFile = _binaryReadMethod.Invoke(null, new object?[] { reader });

            using var actualStream = new MemoryStream();
            using var writer = new BinaryWriter(actualStream);
            _binaryWriteMethod.Invoke(null, new object?[] { writer, parsedFile });
            writer.Flush();

            StreamAssert.AreEqual(expectedStream, actualStream, true);
        }

        internal static void RunJsonRWTest(string filePath, bool useStringEnumConverter)
        {
            using var expectedStream = MpqFile.OpenRead(filePath);
            using var reader = new BinaryReader(expectedStream);
            var parsedFile = _binaryReadMethod.Invoke(null, new object?[] { reader });

            var options = GetJsonSerializerOptions(useStringEnumConverter);
            var json = JsonSerializer.Serialize(parsedFile, options);
            var deserializedFile = JsonSerializer.Deserialize<TFile>(json, options);

            using var actualStream = new MemoryStream();
            using var writer = new BinaryWriter(actualStream);
            _binaryWriteMethod.Invoke(null, new object?[] { writer, deserializedFile });
            writer.Flush();

            StreamAssert.AreEqual(expectedStream, actualStream, true, false);
        }

        /// <summary>
        /// Asserts that the file is written back byte for byte, both as it was read and by way of JSON with enums as numbers and as strings.
        /// </summary>
        /// <returns>The file as it was read.</returns>
        internal static TFile AssertRoundTrip(byte[] input)
        {
            using var reader = new BinaryReader(new MemoryStream(input));
            var file = (TFile)_binaryReadMethod.Invoke(null, new object?[] { reader })!;
            CollectionAssert.AreEqual(input, Write(file));

            foreach (var useStringEnumConverter in new[] { false, true })
            {
                var options = GetJsonSerializerOptions(useStringEnumConverter);
                var json = JsonSerializer.Serialize(file, options);
                CollectionAssert.AreEqual(input, Write(JsonSerializer.Deserialize<TFile>(json, options)!), json);
            }

            return file;
        }

        internal static byte[] Write(TFile file)
        {
            using var stream = new MemoryStream();
            using var writer = new BinaryWriter(stream);
            _binaryWriteMethod.Invoke(null, new object?[] { writer, file });
            writer.Flush();

            return stream.ToArray();
        }

        private static JsonSerializerOptions GetJsonSerializerOptions(bool useStringEnumConverter)
        {
            var options = new JsonSerializerOptions
            {
                WriteIndented = true,
            };

            options.Converters.Add(new JsonStringVersionConverter());
            if (useStringEnumConverter)
            {
                options.Converters.Add(new JsonStringEnumConverter());
            }

            return options;
        }
    }
}