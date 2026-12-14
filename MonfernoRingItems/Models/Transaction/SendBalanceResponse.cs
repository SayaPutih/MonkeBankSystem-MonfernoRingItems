namespace MonfernoRingItems.Models.Transaction
{
    public class SendBalanceResponse
    {
        public Guid TransactionId { get; set; }
        public Guid SenderBalanceId { get; set; }
        public Guid RecieverBalanceId { get; set; }
        public long Ammount { get; set; }
        public string title { get; set; }
        public string description { get; set; }
    }
}
