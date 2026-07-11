using ClinicAPI.Domain;
using ClinicAPI.Dtos;
using ClinicAPI.Infrastructure;
using ClinicAPI.Interfaces;

namespace ClinicAPI.Services
{
    public class SpecialtyService : ISpecialtyService
    {
        private readonly ApplicationDbContext _dataContext;

        public SpecialtyService(ApplicationDbContext dataContext)
        {
            _dataContext = dataContext;
        }

        public async Task<Specialty> AddSpecialty(CreateSpecialtyDto dto)
        {
            var newSpecialty = new Specialty
            {
                Name = dto.Name
            };

            _dataContext.Specialties.Add(newSpecialty);
            await _dataContext.SaveChangesAsync();

            return newSpecialty;
        }
    }
}
