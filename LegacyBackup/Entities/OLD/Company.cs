using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace MonfernoRingItems.Entities.OLD
{
    public class Company
    {
        public Company()
        {
            Id = Guid.NewGuid().ToString();
        }

        [Key]
        [StringLength(36)]
        public string Id { get; set; }

        [StringLength(64)]
        public string CompanyName { get; set; } = string.Empty;

        [StringLength(64)]
        public string CompanyEmail { get; set; } = string.Empty;

        public string CompanyAddress { get; set; } = string.Empty;

        [StringLength(20)]
        public string CompanyPhone { get; set; } = string.Empty;

        [StringLength(64)]
        public string PicName { get; set; } = string.Empty;

        [StringLength(64)]
        public string PicEmail { get; set; } = string.Empty;

        [StringLength(20)]
        public string PicPhone { get; set; } = string.Empty;

        public bool IsActive { get; set; } = true;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        [StringLength(36)]
        public string? CreatedBy { get; set; }

        public DateTime? UpdatedAt { get; set; }

        [StringLength(36)]
        public string? UpdatedBy { get; set; }

        public ICollection<CompanyEmployee> CompanyEmployees { get; set; } = new List<CompanyEmployee>();
    }
}
