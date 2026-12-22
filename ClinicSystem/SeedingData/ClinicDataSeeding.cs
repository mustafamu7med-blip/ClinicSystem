using ClinicSystem.Context;
using ClinicSystem.Entities;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;

namespace ClinicSystem.SeedingData
{
    public class ClinicDataSeeding
    {
        public static async Task SeedAsync(ClinicDbContext dbContext, string folderPath, CancellationToken ct = default)
        {
            try
            {
                if (!await dbContext.Clinics.AnyAsync())
                {
                    var clinics = LoadFromJson<Clinic>(folderPath, "clinics.json");
                    dbContext.Clinics.AddRange(clinics);

                }
                if (!await dbContext.Patients.AnyAsync())
                {
                    var patients = LoadFromJson<Patient>(folderPath, "patients.json");
                    dbContext.Patients.AddRange(patients);

                }
                if (!await dbContext.Doctors.AnyAsync())
                {
                    var doctors = LoadFromJson<Doctor>(folderPath, "doctors.json");
                    dbContext.Doctors.AddRange(doctors);

                }
                if (dbContext.ChangeTracker.HasChanges())
                {
                    await dbContext.SaveChangesAsync(ct);
                    Console.WriteLine("SeedingSuccessed");
                }
            }
            catch (Exception ex)
            {

                Console.WriteLine(ex.Message); 
            }

        }

        private static List<T> LoadFromJson<T>(string folderPath , string fileName)
        {
            var fullPath = Path.Combine(folderPath, fileName);
            if (!File.Exists(fullPath))
            {
                throw new FileNotFoundException();
            }
                var option = new JsonSerializerOptions() { PropertyNameCaseInsensitive = true };
                return JsonSerializer.Deserialize<List<T>>(File.ReadAllText(fullPath), option) ?? [];
        }
    }
}
