namespace MonfernoRingItems.Entities
{
    public class Balance
    {
        public Guid Id { get; set; }
        public string BalanceName { get; set; }
        
        public long BalanceAmount { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public DateTime UpdatedAt { get; set; } = DateTime.Now;

        public Guid UserId { get; set; }
        public User User { get; set; }

        //SQL Server optimistic Concur ??
        //public byte[] RowVersion { get; set; } = null;
        public long Version { get; set; }
    }
}
