using System;
using System.ComponentModel.DataAnnotations;

namespace MonfernoRingItems.Entities.OLD
{
    public class CompanyEmployee
    {
        [StringLength(36)] // sama dengan PK Company.Id
        public string CompanyId { get; set; } = null!;

        [StringLength(36)]
        public string EmployeeId { get; set; } = null!;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        [StringLength(36)]
        public string? CreatedBy { get; set; }

        public Company Company { get; set; } = null!;
    }
}
