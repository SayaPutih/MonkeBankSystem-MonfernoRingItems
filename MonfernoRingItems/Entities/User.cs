using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace MonfernoRingItems.Entities
{
    //[Index(nameof(email), IsUnique = true)]
    [Index(nameof(UserName), IsUnique = true)]
    public class User : IdentityUser<Guid>
    {
        //[Key]
        //public Guid Id { get; set; }

        [Required(ErrorMessage = "FirstName Is Required")]
        [MaxLength(50, ErrorMessage = "FirstName is only 50 Characters")]
        public string firstName { get; set; }

        public string lastName { get; set; }

        //[Required(ErrorMessage = "Email Is Required")]
        //public string email { get; set; }

        //public string UserName { get; set; }

        //[Required(ErrorMessage = "Password Is Required")]
        //[MaxLength(20, ErrorMessage = "Password Max is 20 Characters")]
        //public string password { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public ICollection<Balance> Balances { get; set; } = new List<Balance>();

    }
}

//using System.ComponentModel.DataAnnotations;
//using System.Reflection.Metadata;

//namespace MonfernoRingItems.Entities
//{
//    public class User
//    {
//        [StringLength(100)]
//        public string FullName { set; get; } = "";

//        [StringLength(26)]
//        public string? PictureBlobId { set; get; }

//        public bool IsMale { set; get; } = true;

//        /// <summary>
//        /// "YYYY-MM-DD" [ISO8601‑2004] The year MAY be 0000, indicating that it is omitted.
//        /// </summary>
//        [StringLength(10)]
//        public string Birthdate { set; get; } = "";

//        [StringLength(255)]
//        public string StreetAddress { set; get; } = "";

//        [StringLength(64)]
//        public string City { set; get; } = "";

//        [StringLength(64)]
//        public string Province { set; get; } = "";

//        [StringLength(16)]
//        public string PostalCode { set; get; } = "";

//        [StringLength(64)]
//        public string Country { set; get; } = "";

//        [StringLength(20)]
//        public string KtpNumber { set; get; } = "";

//        [StringLength(255)]
//        public string JobPosition { set; get; } = "";

//        public bool IsEnabled { set; get; }

//        //public Blob? PictureBlob { set; get; }

//        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

//        [StringLength(36)]
//        public string? CreatedBy { get; set; }

//        public DateTime? UpdatedAt { get; set; }

//        [StringLength(36)]
//        public string? UpdatedBy { get; set; }

//        public ICollection<CompanyEmployee> CompanyEmployees { get; set; } = new List<CompanyEmployee>();
//    }
//}
