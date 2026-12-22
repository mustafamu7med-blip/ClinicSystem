using System.Text.Json.Serialization;

namespace ClinicSystem.Entities.Enums
{
    [JsonConverter(typeof(JsonStringEnumConverter))]
    public enum DoctorTitle
    {
        Consultant = 1,
        Specialist,
        Resident
    }
}
