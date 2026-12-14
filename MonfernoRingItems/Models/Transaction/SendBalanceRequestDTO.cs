using MonfernoRingItems.Entities;

namespace MonfernoRingItems.Models.Transaction
{
    public class SendBalanceRequestDTO
    {
        public string Title { get; set; }
        public string Description { get; set; }
        public long Ammount { get; set; }
        public Guid BalanceId { get; set; }
        public EntryType Type { get; set; }
        public Guid senderId { get; set; }
        public Guid recieverId { get; set; }
        public Guid SenderBalanceId { get; set; }
        public Guid RecieverBalanceId { get; set; }
    }
}


//Jadi kalo gini mending full repo ato bikin repo endpoint baru kusus buat kurangin/nambahin balance?
//Betulin Entry Type
//Kasih / Give (butuh ga nanti Migrate db lagi?)