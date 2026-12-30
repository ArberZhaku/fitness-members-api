using System;
using System.ComponentModel.DataAnnotations;

namespace FitnessMembersAPI.Models
{
    public class Member
    {
        public int Id { get; set; }

        [Required]
        [MaxLength(50)]
        public string FirstName { get; set; } = string.Empty;

        [Required]
        [MaxLength(50)]
        public string LastName { get; set; } = string.Empty;

        [Required]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;

        public DateOnly DateOfBirth { get; set; }

        public DateTime MembershipStartDate { get; set; } = DateTime.UtcNow;

        public int? FitnessClassId { get; set; }

        public FitnessClass? FitnessClass { get; set; }
    }
}