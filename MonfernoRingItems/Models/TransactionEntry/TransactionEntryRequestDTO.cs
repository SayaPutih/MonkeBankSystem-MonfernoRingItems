using MonfernoRingItems.Entities;

namespace MonfernoRingItems.Models.TransactionEntry
{
    public class TransactionEntryRequestDTO
    {
        public long Ammount { get; set; }
        public EntryType Type { get; set; }
        public Guid TransactionId { get; set; }
        public Guid BalanceId { get; set; }
    }
}
