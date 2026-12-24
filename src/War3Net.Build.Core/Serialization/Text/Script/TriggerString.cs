namespace War3Net.Build.Script
{
    public sealed partial class TriggerString
    {
        // The bytes of a string that would not be written as it was read: one with other line breaks than the file's, text that is
        // not in a property, or bytes that are not valid UTF-8. They are written back as long as the properties are not changed.
        private byte[]? _source;
        private (uint EmptyLineCount, uint Key, uint KeyPrecision, string? Comment, string? Value) _sourceProperties;

        internal TriggerString(TextReader reader)
        {
            ReadFrom(reader);
        }

        private (uint EmptyLineCount, uint Key, uint KeyPrecision, string? Comment, string? Value) Properties => (EmptyLineCount, Key, KeyPrecision, Comment, Value);

        internal void ReadFrom(TextReader reader)
        {
            while (true)
            {
                var line = reader.ReadLine();
                if (line is null)
                {
                    break;
                }

                if (line.StartsWith("STRING ", StringComparison.Ordinal))
                {
                    // Read key
                    var keyString = line[7..].Trim();
                    Key = uint.TryParse(keyString, out var result) ? result : 0;
                    KeyPrecision = (uint)keyString.Length;

                    // Read comment
                    var isFirstLine = true;
                    while (true)
                    {
                        line = reader.ReadLine();
                        if (line is null)
                        {
                            throw new InvalidDataException("Expected opening brace or comment.");
                        }
                        else if (string.Equals(line, "{", StringComparison.Ordinal))
                        {
                            break;
                        }
                        else if (line.StartsWith("//", StringComparison.Ordinal) || Comment is not null)
                        {
                            if (isFirstLine)
                            {
                                Comment = line[2..];
                                isFirstLine = false;
                            }
                            else
                            {
                                Comment += $"\r\n{line}";
                            }
                        }
                        else
                        {
                            throw new InvalidDataException("Expected opening brace or comment.");
                        }
                    }

                    // Read value
                    isFirstLine = true;
                    while (true)
                    {
                        line = reader.ReadLine();
                        if (string.Equals(line, "}", StringComparison.Ordinal))
                        {
                            break;
                        }

                        if (isFirstLine)
                        {
                            Value = line;
                            isFirstLine = false;
                        }
                        else
                        {
                            Value += $"\r\n{line}";
                        }
                    }

                    break;
                }
                else
                {
                    EmptyLineCount++;
                }
            }
        }

        /// <summary>
        /// Keeps the bytes that the string was read from, if it would not be written the same.
        /// </summary>
        /// <param name="source">The bytes, with the line break at their end.</param>
        /// <param name="newLine">The line break of the file.</param>
        internal void SetSource(ReadOnlySpan<byte> source, string newLine)
        {
            if (!source.SequenceEqual(Encoding.UTF8.GetBytes(GetText(newLine))))
            {
                _source = source.ToArray();
                _sourceProperties = Properties;
            }
        }

        internal void WriteTo(StreamWriter writer, string newLine, bool endsWithNewLine)
        {
            if (_source is null || _sourceProperties != Properties)
            {
                var text = GetText(newLine);
                writer.Write(endsWithNewLine || text.Length == 0 ? text : text[..^newLine.Length]);
                return;
            }

            var length = _source.Length;
            if (!endsWithNewLine)
            {
                length -= length > 1 && _source[^2] == '\r' && _source[^1] == '\n' ? 2 : 1;
            }

            if (writer.Encoding.CodePage == Encoding.UTF8.CodePage)
            {
                // A writer has no way to write bytes that are not valid text.
                writer.Flush();
                writer.BaseStream.Write(_source, 0, length);
            }
            else
            {
                writer.Write(Encoding.UTF8.GetString(_source, 0, length));
            }
        }

        internal void WriteTo(TextWriter writer)
        {
            for (nuint i = 0; i < EmptyLineCount; i++)
            {
                writer.WriteLine();
            }

            if (Value is not null)
            {
                writer.WriteLine($"STRING {Key.ToString($"D{KeyPrecision}")}");
                if (Comment is not null)
                {
                    writer.WriteLine($"//{Comment.Replace("\r\n", writer.NewLine, StringComparison.Ordinal)}");
                }

                // The reader joins the lines of a comment or a value with \r\n; they are written with the writer's line break.
                writer.WriteLine("{");
                writer.WriteLine(Value.Replace("\r\n", writer.NewLine, StringComparison.Ordinal));
                writer.WriteLine("}");
            }
        }

        private string GetText(string newLine)
        {
            using var writer = new StringWriter(CultureInfo.InvariantCulture)
            {
                NewLine = newLine,
            };

            WriteTo(writer);
            return writer.ToString();
        }
    }
}