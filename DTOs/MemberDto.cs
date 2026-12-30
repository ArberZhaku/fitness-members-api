namespace FitnessMembersAPI.DTOs
{
    public class MemberDto
    {
        public int Id { get; set; }
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public DateOnly DateOfBirth { get; set; }
        public DateTime MembershipStartDate { get; set; }
        public int? FitnessClassId { get; set; }
        public FitnessClassDto? FitnessClass { get; set; }
    }

    public class FitnessClassDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Instructor { get; set; } = string.Empty;
        public DateTime Schedule { get; set; }
    }
}