namespace War3Net.Build.Script
{
    public sealed partial class DeletedTriggerItem : TriggerItem
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="DeletedTriggerItem"/> class for an item that a file counts, but does not
        /// list. Its <see cref="TriggerItem.Id"/> is -1, and it is not written.
        /// </summary>
        internal DeletedTriggerItem(TriggerItemType triggerItemType)
            : base(triggerItemType)
        {
            Id = -1;

            Name = "<DELETED>";
            ParentId = -1;
        }
    }
}