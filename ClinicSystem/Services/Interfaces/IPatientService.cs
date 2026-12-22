using ClinicSystem.DTOs.Patient;
using ClinicSystem.Entities;
using ClinicSystem.Repositories.Interfaces;

namespace ClinicSystem.Services.Interfaces
{
    public interface IPatientService
    {
        Task<IEnumerable<PatientDto>> GetAllAsync(CancellationToken ct = default);
        Task<PatientDto?> GetByIdAsync(int id, CancellationToken ct = default);
        Task<PatientDto?> CreateAsync(CreatePatientDto dto, CancellationToken ct = default);
        Task<bool> UpdateAsync(int id, UpdatePatientDto dto, CancellationToken ct = default);
        Task<bool> DeleteAsync(int id, CancellationToken ct = default);
    }
}
