using AutoMapper;
using ClinicSystem.DTOs.Clinic;
using ClinicSystem.Entities;
using ClinicSystem.Exceptions;
using ClinicSystem.Repositories.Interfaces;
using ClinicSystem.Services.Interfaces;

namespace ClinicSystem.Services.Classes
{
    public class ClinicService(IGenericRepository<Clinic, int> clinicRepo, IMapper mapper) : IClinicService
    {
        public async Task<IEnumerable<ClinicDto>> GetAllAsync(CancellationToken ct = default)
        {
            var clinics = await clinicRepo.GetAllAsync(ct);
            return mapper.Map<IEnumerable<ClinicDto>>(clinics);
        }
        public async Task<ClinicDto?> GetByIdAsync(int id, CancellationToken ct = default)
        {
            var clinic = await clinicRepo.GetByIdAsync(id, ct);
            if (clinic is null) throw new NotFoundException($"Not found");
            return mapper.Map<ClinicDto>(clinic);
        }
        public async Task<ClinicDto?> CreateAsync(CreateClinicDto dto, CancellationToken ct = default)
        {
            if (await clinicRepo.AnyAsync(C => C.Name == dto.Name))
                throw new ConflictException($"The clinic {dto.Name} is already exists");
            
            var clinic = mapper.Map<Clinic>(dto);
            await clinicRepo.AddAsync(clinic, ct);
            return mapper.Map<ClinicDto>(clinic);
        }
        public async Task<bool> UpdateAsync(int id, UpdateClinicDto dto, CancellationToken ct = default)
        {
            var clinic = await clinicRepo.GetByIdAsync(id , ct);

            if (clinic is null) throw new NotFoundException($"Not found");

            if (await clinicRepo.AnyAsync(C => C.Name == dto.Name && C.Id != id))
                throw new ConflictException($"The clinic {dto.Name} is already exists");
            
            mapper.Map(dto , clinic);
            return await clinicRepo.UpdateAsync(clinic) > 0;

        }
        public async Task<bool> DeleteAsync(int id, CancellationToken ct = default)
        {
            var clinic = await clinicRepo.GetByIdAsync(id, ct);

            if (clinic is null) throw new NotFoundException($"Not found");
            return await clinicRepo.DeleteAsync(clinic) > 0;
        }
        public async Task<bool> SetStatusAsync(int id, UpdateClinicStatusDto dto, CancellationToken ct = default)
        {
            var clinic = await clinicRepo.GetByIdAsync(id, ct);
            if (clinic is null) throw new NotFoundException($"Not found");
            clinic.IsActive = dto.IsActive;

            return await clinicRepo.UpdateAsync(clinic) > 0;
        }
    }
}
