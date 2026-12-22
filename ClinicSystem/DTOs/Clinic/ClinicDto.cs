namespace ClinicSystem.DTOs.Clinic
{
    public class ClinicDto
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Specialty { get; set; }
        public string Location { get; set; }
        public string Phone { get; set; }
        public bool IsActive { get; set; }
    }
}
