namespace War3Net.Build.Script
{
    public sealed partial class TriggerStrings
    {
        private const char ByteOrderMark = '﻿';

        internal TriggerStrings(StreamReader reader)
        {
            ReadFrom(reader);
        }

        // How the file that was read is written, so that it is written back as it was. A new file is written as the writer
        // writes text: with its line break and its encoding's byte order mark, if any.
        internal bool HasByteOrderMark { get; set; }

        internal string? NewLine { get; set; }

        internal bool EndsWithNewLine { get; set; } = true;

        internal void ReadFrom(StreamReader reader)
        {
            var bytes = ReadBytes(reader);
            HasByteOrderMark = StartsWithByteOrderMark(bytes);
            if (HasByteOrderMark)
            {
                bytes = bytes[Encoding.UTF8.GetPreamble().Length..];
            }

            NewLine = GetFirstNewLine(bytes);
            EndsWithNewLine = bytes.Length == 0 || bytes[^1] == '\n' || bytes[^1] == '\r';

            var newLine = NewLine ?? "\r\n";
            if (!EndsWithNewLine)
            {
                // The last string is read like the others, which end with a line break. WriteTo leaves it out.
                bytes = bytes.Concat(Encoding.UTF8.GetBytes(newLine)).ToArray();
            }

            using var lineReader = new LineReader(bytes);
            while (lineReader.Position < bytes.Length)
            {
                var start = lineReader.Position;
                var triggerString = new TriggerString(lineReader);
                triggerString.SetSource(bytes.AsSpan(start..lineReader.Position), newLine);
                Strings.Add(triggerString);
            }
        }

        internal void WriteTo(StreamWriter writer)
        {
            // A writer whose encoding has a byte order mark writes it itself.
            if (HasByteOrderMark && writer.Encoding.GetPreamble().Length == 0)
            {
                writer.Write(ByteOrderMark);
            }

            for (var i = 0; i < Strings.Count; i++)
            {
                Strings[i].WriteTo(writer, NewLine ?? writer.NewLine, EndsWithNewLine || i + 1 < Strings.Count);
            }
        }

        /// <summary>
        /// Reads the file as UTF-8. The bytes come from the reader's stream when possible, as the reader replaces or refuses those
        /// that are not valid.
        /// </summary>
        private static byte[] ReadBytes(StreamReader reader)
        {
            // Nothing has been read from the stream yet if it is still at its start.
            if (reader.BaseStream.CanSeek && reader.BaseStream.Position == 0)
            {
                using var stream = new MemoryStream();
                reader.BaseStream.CopyTo(stream);
                var bytes = stream.ToArray();

                // The reader finds the byte order mark of UTF-16 too, whose first byte no text in UTF-8 has.
                var isUtf8 = reader.CurrentEncoding.CodePage == Encoding.UTF8.CodePage && (bytes.Length == 0 || bytes[0] < 0xFE);
                if (isUtf8 || StartsWithByteOrderMark(bytes))
                {
                    return bytes;
                }

                reader.BaseStream.Position = 0;
            }

            return Encoding.UTF8.GetBytes(reader.ReadToEnd());
        }

        private static bool StartsWithByteOrderMark(ReadOnlySpan<byte> bytes)
        {
            return bytes.StartsWith(Encoding.UTF8.GetPreamble());
        }

        private static string? GetFirstNewLine(ReadOnlySpan<byte> bytes)
        {
            var index = bytes.IndexOfAny((byte)'\r', (byte)'\n');
            if (index == -1)
            {
                return null;
            }

            if (bytes[index] == '\n')
            {
                return "\n";
            }

            return index + 1 < bytes.Length && bytes[index + 1] == '\n' ? "\r\n" : "\r";
        }

        /// <summary>
        /// Reads the lines of text in UTF-8, with replacement characters for bytes that are not valid.
        /// </summary>
        private sealed class LineReader : TextReader
        {
            private readonly byte[] _bytes;

            public LineReader(byte[] bytes)
            {
                _bytes = bytes;
            }

            /// <summary>
            /// Gets the number of bytes that have been read.
            /// </summary>
            public int Position { get; private set; }

            public override string? ReadLine()
            {
                if (Position == _bytes.Length)
                {
                    return null;
                }

                var start = Position;
                while (Position < _bytes.Length && _bytes[Position] != '\r' && _bytes[Position] != '\n')
                {
                    Position++;
                }

                var line = Encoding.UTF8.GetString(_bytes, start, Position - start);
                Skip('\r');
                Skip('\n');
                return line;
            }

            private void Skip(char value)
            {
                if (Position < _bytes.Length && _bytes[Position] == value)
                {
                    Position++;
                }
            }
        }
    }
}