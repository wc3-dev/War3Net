namespace War3Net.Build.Widget
{
    /// <summary>
    /// The class of a random item. The numbers are those a placed random item has in <c>war3mapUnits.doo</c>.
    /// They are not the ones that <c>ConvertItemType</c> takes in a map script, where <c>ITEM_TYPE_ANY</c> also has another number since patch 3.0.0.
    /// </summary>
    public enum ItemClass : byte
    {
        Any = 0,

        Permanent = 1,
        Charged = 2,
        PowerUp = 3,
        Artifact = 4,
        Purchasable = 5,
        Campaign = 6,
        Miscellaneous = 7,

        /// <summary>Introduced in patch 3.0.0.</summary>
        Equipment = 8,
    }
}