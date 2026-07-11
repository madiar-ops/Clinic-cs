using ClinicAPI.Domain;
using ClinicAPI.Dtos;
using ClinicAPI.Infrastructure;
using ClinicAPI.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace ClinicAPI.Services
{
    public class PatientService : IPatientService
    {
        private readonly ApplicationDbContext _dataContext;

        public PatientService(ApplicationDbContext dataContext)
        {
            _dataContext = dataContext;
        }

        public async Task<Patient> AddPatient(CreatePatientDto dto)
        {
            var newPatient = new Patient
            {
                Name = dto.Name
            };

            _dataContext.Patients.Add(newPatient);
            await _dataContext.SaveChangesAsync();

            return newPatient;
        }

        public async Task<List<Patient>> GetPatients()
        {
            return await _dataContext.Patients
                .ToListAsync();
        }
    }
}
