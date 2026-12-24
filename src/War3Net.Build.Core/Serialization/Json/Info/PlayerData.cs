namespace War3Net.Build.Info
{
    public sealed partial class PlayerData
    {
        internal PlayerData(JsonElement jsonElement, MapInfoFormatVersion formatVersion, EditorVersion editorVersion)
        {
            GetFrom(jsonElement, formatVersion, editorVersion);
        }

        internal PlayerData(ref Utf8JsonReader reader, MapInfoFormatVersion formatVersion, EditorVersion editorVersion)
        {
            ReadFrom(ref reader, formatVersion, editorVersion);
        }

        internal void GetFrom(JsonElement jsonElement, MapInfoFormatVersion formatVersion, EditorVersion editorVersion)
        {
            Id = jsonElement.GetInt32(nameof(Id));
            Controller = jsonElement.GetInt32<PlayerController>(nameof(Controller));
            Race = jsonElement.GetInt32<PlayerRace>(nameof(Race));
            if (formatVersion >= MapInfoFormatVersion.v39)
            {
                RaceHud = editorVersion >= EditorVersion.v6140 ? jsonElement.GetInt32Raw<PlayerRaceHud>(nameof(RaceHud)) : PlayerRaceHud.Selectable;
            }

            Flags = jsonElement.GetInt32<PlayerFlags>(nameof(Flags));
            Name = jsonElement.GetString(nameof(Name));
            StartPosition = jsonElement.GetVector2(nameof(StartPosition));
            AllyLowPriorityFlags = jsonElement.GetBitmask32(nameof(AllyLowPriorityFlags));
            AllyHighPriorityFlags = jsonElement.GetBitmask32(nameof(AllyHighPriorityFlags));

            if (formatVersion >= MapInfoFormatVersion.v31)
            {
                EnemyLowPriorityFlags = jsonElement.GetBitmask32(nameof(EnemyLowPriorityFlags));
                EnemyHighPriorityFlags = jsonElement.GetBitmask32(nameof(EnemyHighPriorityFlags));
            }
            else
            {
                EnemyLowPriorityFlags = new Bitmask32(0);
                EnemyHighPriorityFlags = new Bitmask32(0);
            }
        }

        internal void ReadFrom(ref Utf8JsonReader reader, MapInfoFormatVersion formatVersion, EditorVersion editorVersion)
        {
            GetFrom(JsonDocument.ParseValue(ref reader).RootElement, formatVersion, editorVersion);
        }

        internal void WriteTo(Utf8JsonWriter writer, JsonSerializerOptions options, MapInfoFormatVersion formatVersion, EditorVersion editorVersion)
        {
            writer.WriteStartObject();

            writer.WriteNumber(nameof(Id), Id);
            writer.WriteObject(nameof(Controller), Controller, options);
            writer.WriteObject(nameof(Race), Race, options);
            if (formatVersion >= MapInfoFormatVersion.v39 && editorVersion >= EditorVersion.v6140)
            {
                writer.WriteObject(nameof(RaceHud), RaceHud, options);
            }

            writer.WriteObject(nameof(Flags), Flags, options);
            writer.WriteString(nameof(Name), Name);
            writer.Write(nameof(StartPosition), StartPosition);
            writer.Write(nameof(AllyLowPriorityFlags), AllyLowPriorityFlags, options);
            writer.Write(nameof(AllyHighPriorityFlags), AllyHighPriorityFlags, options);

            if (formatVersion >= MapInfoFormatVersion.v31)
            {
                writer.Write(nameof(EnemyLowPriorityFlags), EnemyLowPriorityFlags, options);
                writer.Write(nameof(EnemyHighPriorityFlags), EnemyHighPriorityFlags, options);
            }

            writer.WriteEndObject();
        }
    }
}