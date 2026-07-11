using ClinicAPI.Domain;
using ClinicAPI.Dtos;

namespace ClinicAPI.Interfaces
{
    public interface ISpecialtyService
    {
        Task<Specialty> AddSpecialty(CreateSpecialtyDto dto);
    }
}
