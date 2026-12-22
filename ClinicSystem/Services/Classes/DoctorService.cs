using AutoMapper;
using ClinicSystem.DTOs.Doctor;
using ClinicSystem.Entities;
using ClinicSystem.Exceptions;
using ClinicSystem.Repositories.Interfaces;
using ClinicSystem.Services.Interfaces;

namespace ClinicSystem.Services.Classes
{
    public class DoctorService(IGenericRepository<Doctor, int> doctorRepo, IMapper mapper) : IDoctorService
    {
        public async Task<IEnumerable<DoctorDto>> GetAllAsync(CancellationToken ct = default)
        {
            var doctors = await doctorRepo.GetAllAsync(ct);
            return mapper.Map<IEnumerable<DoctorDto>>(doctors);
        }
        public async Task<DoctorDto?> GetByIdAsync(int id, CancellationToken ct = default)
        {
            var doctor = await doctorRepo.GetByIdAsync(id, ct);
            if (doctor is null) throw new NotFoundException("Not Found");
            return mapper.Map<DoctorDto>(doctor);
        }
        public async Task<DoctorDto?> CreateAsync(CreateDoctorDto dto, CancellationToken ct = default)
        {
            if (await doctorRepo.AnyAsync(D => D.Email == dto.Email)) throw new ConflictException($"This Doctor {dto.FullName} Is Already Exist");
            if (await doctorRepo.AnyAsync(D => D.Phone == dto.Phone)) throw new ConflictException($"This Doctor {dto.FullName} Is Already Exist");

            var doctor = mapper.Map<Doctor>(dto);
            await doctorRepo.AddAsync(doctor , ct);
            return mapper.Map<DoctorDto>(doctor);
        }
        public async Task<bool> UpdateAsync(int id, UpdateDoctorDto dto, CancellationToken ct = default)
        {
            var doctor = await doctorRepo.GetByIdAsync(id , ct);
            if (doctor is null) throw new NotFoundException("Not Found");
            if (await doctorRepo.AnyAsync(D => D.Email == dto.Email && D.Id != id)) throw new ConflictException($"This Doctor {dto.FullName} Is Already Exist");
            if (await doctorRepo.AnyAsync(D => D.Phone == dto.Phone && D.Id != id)) throw new ConflictException($"This Doctor {dto.FullName} Is Already Exist");

            mapper.Map(dto , doctor);
            return await doctorRepo.UpdateAsync(doctor, ct) > 0;
        }
        public async Task<bool> DeleteAsync(int id, CancellationToken ct = default)
        {
            var doctor = await doctorRepo.GetByIdAsync(id, ct);
            if (doctor is null) throw new NotFoundException("Not Found");

            return await doctorRepo.DeleteAsync(doctor, ct) > 0;
        }
    }
}
