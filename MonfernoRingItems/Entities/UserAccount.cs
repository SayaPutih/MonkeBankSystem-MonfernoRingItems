using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace MonfernoRingItems.Entities
{
    [Index(nameof(email),IsUnique=true)]
    [Index(nameof(UserName),IsUnique=true)]
    public class UserAccount
    {
        [Key]
        public int Id { get; set; }
        [Required(ErrorMessage = "FirstName Is Required")]
        [MaxLength(50,ErrorMessage ="FirstName is only 50 Characters")]
        public string firstName { get; set; }
        public string lastName { get; set; }
        [Required(ErrorMessage = "Email Is Required")]
        //[DataType(DataType.EmailAddress)]
        public string email { get; set; }
        public string UserName { get; set; }
        [Required(ErrorMessage = "Password Is Required")]
        //[DataType(DataType.Password)]
        [MaxLength(20,ErrorMessage = "Password Max is 20 Characters")]
        public string password { get; set; }

    }
}
