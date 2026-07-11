using ClinicAPI.Domain;
using ClinicAPI.Dtos;
using ClinicAPI.Infrastructure;
using ClinicAPI.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace ClinicAPI.Services
{
    public class DoctorService : IDoctorService
    {
        private readonly ApplicationDbContext _dataContext;

        public DoctorService(ApplicationDbContext dataContext)
        {
            _dataContext = dataContext;
        }

        public async Task<Doctor> AddDoctor(CreateDoctorDto dto)
        {
            var specialty = await _dataContext.Specialties
                .FirstOrDefaultAsync(x => x.Id == dto.SpecialtyId);

            if (specialty == null)
                throw new BadHttpRequestException($"Специальность {dto.SpecialtyId} не найдена");

            var newDoctor = new Doctor
            {
                Name = dto.Name,
                SpecialtyId = dto.SpecialtyId
            };

            _dataContext.Doctors.Add(newDoctor);
            await _dataContext.SaveChangesAsync();

            return newDoctor;
        }

        public async Task<List<Doctor>> GetDoctorsBySpecialty(int specialtyId)
        {
            return await _dataContext.Doctors
                .Where(x => x.SpecialtyId == specialtyId)
                .ToListAsync();
        }
    }
}
