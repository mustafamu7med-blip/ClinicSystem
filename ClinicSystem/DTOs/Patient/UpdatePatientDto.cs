using ClinicSystem.Entities.Enums;

namespace ClinicSystem.DTOs.Patient
{
    public class UpdatePatientDto
    {
        public string FullName { get; set; }
        public string Phone { get; set; }
        public string? Email { get; set; }
        public string? DateOfBirth { get; set; }
        public Gender Gender { get; set; }
    }
}
