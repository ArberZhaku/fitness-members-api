
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace FitnessMembersAPI.Models
{
    public class FitnessClass
    {
        public int Id { get; set; }

        [Required]
        [MaxLength(100)]
        public string Name { get; set; } = string.Empty;

        [Required]
        [MaxLength(100)]
        public string Instructor { get; set; } = string.Empty;

        public DateTime Schedule { get; set; }

        public ICollection<Member> Members { get; set; } = new List<Member>();
    }
}
