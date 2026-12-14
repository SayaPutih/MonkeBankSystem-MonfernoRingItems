namespace MonfernoRingItems.Entities
{
    public enum EntryType
    {
        Debit,
        Credit,
    }
    public class TransactionEntry
    {
        public Guid Id { get; set; }
        public long Ammount { get; set; }
        public EntryType Type { get; set; }

        public Guid TransactionId { get; set; }
        public Transaction Transaction { get; set; }

        public Guid BalanceId { get; set; }
        public Balance Balance { get; set; } = null!;
        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }
}
