using MonfernoRingItems.Entities;

namespace MonfernoRingItems.Models.Transaction
{
    public class TransactionRequestDTO
    {
        //Reference Number
        public string Title { get; set; }
        public string Description { get; set; }
        public long Ammount { get; set; }
        public TransactionStatus Status { get; set; }
        public Guid SenderId { get; set; }
        public Guid RecieverId { get; set; }
    }
}
