namespace War3Net.Build.Widget
{
    public sealed partial class UnitData : WidgetData
    {
        private RandomUnitDataMode _randomDataModeWithoutData = RandomUnitDataMode.None;

        /// <summary>
        /// Initializes a new instance of the <see cref="UnitData"/> class.
        /// </summary>
        public UnitData()
        {
        }

        public byte Flags { get; set; }

        public int OwnerId { get; set; }

        public byte Unk1 { get; set; }

        public byte Unk2 { get; set; }

        /// <summary>Introduced in patch 3.0.0.</summary>
        public uint GroupId { get; set; }

        /// <summary>Introduced in patch 3.0.0.</summary>
        public int Unk4 { get; set; }

        /// <summary>Introduced in patch 3.0.0.</summary>
        public int Unk5 { get; set; }

        /// <summary>Introduced in patch 3.0.0.</summary>
        public int Unk6 { get; set; }

        /// <summary>
        /// Set to -1 to use the default value.
        /// </summary>
        public int HP { get; set; } = -1;

        /// <summary>
        /// Set to -1 to use the default value.
        /// </summary>
        public int MP { get; set; } = -1;

        public int GoldAmount { get; set; }

        /// <summary>
        /// Set to -1 for default, and -2 for camp.
        /// </summary>
        public float TargetAcquisition { get; set; } = -1f;

        /// <summary>
        /// Non-hero units are level 1, items are level 0.
        /// </summary>
        public int HeroLevel { get; set; }

        /// <summary>
        /// Set to 0 to use the default value.
        /// </summary>
        public int HeroStrength { get; set; }

        /// <summary>
        /// Set to 0 to use the default value.
        /// </summary>
        public int HeroAgility { get; set; }

        /// <summary>
        /// Set to 0 to use the default value.
        /// </summary>
        public int HeroIntelligence { get; set; }

        public List<InventoryItemData> InventoryData { get; init; } = new();

        public List<ModifiedAbilityData> AbilityData { get; init; } = new();

        /// <summary>
        /// The type of <see cref="RandomData"/>. Without data it is <see cref="RandomUnitDataMode.None"/>, or the number that was read when that has no name:
        /// World Editor takes such a unit to have no random data too, and keeps the number.
        /// </summary>
        public RandomUnitDataMode RandomDataMode => RandomData switch
        {
            RandomUnitAny => RandomUnitDataMode.Any,
            RandomUnitGlobalTable => RandomUnitDataMode.GlobalTable,
            RandomUnitCustomTable => RandomUnitDataMode.CustomTable,
            _ => _randomDataModeWithoutData,
        };

        public RandomUnitData? RandomData { get; set; }

        public int CustomPlayerColorId { get; set; } = -1;

        /// <summary>
        /// The <see cref="Environment.Region.CreationNumber"/> of the waygate's target region.
        /// </summary>
        public int WaygateDestinationRegionId { get; set; } = -1;
    }
}