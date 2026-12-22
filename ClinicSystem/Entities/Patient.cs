using ClinicSystem.Entities.Enums;

namespace ClinicSystem.Entities
{
    public class Patient : BaseEntity<int>
    {
        public string FullName { get; set; }
        public string Phone { get; set; }
        public string? Email { get; set; }
        public DateOnly DateOfBirth { get; set; }
        public Gender Gender { get; set; }
    }
}
