using System.Text.Json.Serialization;

namespace ClinicSystem.Entities.Enums
{
    [JsonConverter(typeof(JsonStringEnumConverter))]
    public enum Gender
    {
        Male = 1,
        Female
    }
}
