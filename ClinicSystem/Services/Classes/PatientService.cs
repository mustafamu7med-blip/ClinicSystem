using AutoMapper;
using ClinicSystem.DTOs.Patient;
using ClinicSystem.Entities;
using ClinicSystem.Exceptions;
using ClinicSystem.Repositories.Interfaces;
using ClinicSystem.Services.Interfaces;
using Microsoft.AspNetCore.Http.HttpResults;

namespace ClinicSystem.Services.Classes
{
    public class PatientService(IGenericRepository<Patient, int> patientRepo, IMapper mapper) : IPatientService
    {
        public async Task<IEnumerable<PatientDto>> GetAllAsync(CancellationToken ct = default)
        {
            var patients = await patientRepo.GetAllAsync(ct);
            return mapper.Map<IEnumerable<PatientDto>>(patients);        
        }
        public async Task<PatientDto?> GetByIdAsync(int id, CancellationToken ct = default)
        {
            var patient = await patientRepo.GetByIdAsync(id, ct);
            if (patient is null)
                throw new NotFoundException("Not Found");
            return mapper.Map<PatientDto>(patient);
        }
        public async Task<PatientDto?> CreateAsync(CreatePatientDto dto, CancellationToken ct = default)
        {
            if (await patientRepo.AnyAsync(P => P.Phone == dto.Phone, ct))
                throw new ConflictException($"The phone number {dto.Phone} is already in use");

            var patient = mapper.Map<Patient>(dto);
            await patientRepo.AddAsync(patient, ct);
            return mapper.Map<PatientDto>(patient);
        }
        public async Task<bool> UpdateAsync(int id, UpdatePatientDto dto, CancellationToken ct = default)
        {
            var patient = await patientRepo.GetByIdAsync(id, ct);
            if (patient is null)
                throw new NotFoundException("Not Found");
            if (await patientRepo.AnyAsync(P => P.Phone == dto.Phone && P.Id != id, ct))
                throw new ConflictException($"The phone number {dto.Phone} is already in use");

            mapper.Map(dto, patient);
            return await patientRepo.UpdateAsync(patient, ct) > 0;
        }
        public async Task<bool> DeleteAsync(int id, CancellationToken ct = default)
        {
            var patient = await patientRepo.GetByIdAsync(id, ct);
            if (patient is null)
                throw new NotFoundException("Not Found");

            return await patientRepo.DeleteAsync(patient) > 0;
        }
    }
}
