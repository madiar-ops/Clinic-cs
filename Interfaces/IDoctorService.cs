using ClinicAPI.Domain;
using ClinicAPI.Dtos;

namespace ClinicAPI.Interfaces
{
    public interface IDoctorService
    {
        Task<Doctor> AddDoctor(CreateDoctorDto dto);

        Task<List<Doctor>> GetDoctorsBySpecialty(int specialtyId);
    }
}
