using AutoMapper;
using ClinicSystem.DTOs.Clinic;
using ClinicSystem.DTOs.Doctor;
using ClinicSystem.DTOs.Patient;
using ClinicSystem.Entities;

namespace ClinicSystem.Profiles
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            MapClinic();
            MapPatient();
            MapDoctor();

        }


        private void MapClinic()
        {
            CreateMap<Clinic, ClinicDto>();
            CreateMap<CreateClinicDto , Clinic>().ReverseMap();
            CreateMap<UpdateClinicDto, Clinic>();
        }
        private void MapPatient()
        {
            CreateMap<Patient, PatientDto>();
            CreateMap<CreatePatientDto, Patient>().ReverseMap();
            CreateMap<UpdatePatientDto, Patient>();
        }
        private void MapDoctor()
        {
            CreateMap<Doctor, DoctorDto>();
            CreateMap<CreateDoctorDto, Doctor>().ReverseMap();
            CreateMap<UpdateDoctorDto, Doctor>();
        }
    }
}
