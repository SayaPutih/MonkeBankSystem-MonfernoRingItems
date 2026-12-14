namespace MonfernoRingItems.Entities
{
    public enum TransactionStatus
    {
        Success,
        Pending,
        Failed
    }
    public class Transaction
    {
        public Guid Id { get; set; }
        public int ReferenceNumber { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }

        public long Ammount { get; set; }
        public TransactionStatus Status { get; set; }

        public Guid RecieverId { get; set; }
        public User RecieverAccount { get; set; }


        public Guid SenderId { get; set; }
        public User SenderAccount { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }
}
