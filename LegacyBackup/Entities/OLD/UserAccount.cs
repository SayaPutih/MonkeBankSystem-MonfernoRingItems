//using Microsoft.EntityFrameworkCore;
//using System.ComponentModel.DataAnnotations;

//namespace MonfernoRingItems.Entities
//{
//    [Index(nameof(email),IsUnique=true)]
//    [Index(nameof(UserName),IsUnique=true)]
//    public class UserAccount
//    {
//        [Key]
//        public Guid Id { get; set; }

//        [Required(ErrorMessage = "FirstName Is Required")]
//        [MaxLength(50,ErrorMessage ="FirstName is only 50 Characters")]
//        public string firstName { get; set; }

//        public string lastName { get; set; }

//        [Required(ErrorMessage = "Email Is Required")]
//        public string email { get; set; }

//        public string UserName { get; set; }

//        [Required(ErrorMessage = "Password Is Required")]
//        [MaxLength(20,ErrorMessage = "Password Max is 20 Characters")]
//        public string password { get; set; }

//        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

//        public ICollection<Balance> Balances { get; set; } = new List<Balance>();

//    }
//}
