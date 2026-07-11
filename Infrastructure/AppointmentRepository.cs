using ClinicAPI.Domain;
using ClinicAPI.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace ClinicAPI.Infrastructure
{
    public class AppointmentRepository : IAppointmentRepository
    {
        private readonly ApplicationDbContext _dataContext;

        public AppointmentRepository(ApplicationDbContext dataContext)
        {
            _dataContext = dataContext;
        }

        public async Task<bool> IsDoctorBusy(int doctorId, DateTime dateTime)
        {
            return await _dataContext.Appointments
                .AnyAsync(x => x.DoctorId == doctorId && x.DateTime == dateTime);
        }

        public async Task<bool> IsPatientBusy(int patientId, DateTime dateTime)
        {
            return await _dataContext.Appointments
                .AnyAsync(x => x.PatientId == patientId && x.DateTime == dateTime);
        }

        public async Task<Appointment> AddAppointment(Appointment appointment)
        {
            await _dataContext.AddAsync(appointment);
            await _dataContext.SaveChangesAsync();

            return appointment;
        }

        public async Task<List<Appointment>> GetByPatientId(int patientId)
        {
           
            return await _dataContext.Appointments
                .Include(a => a.Doctor)
                .Where(x => x.PatientId == patientId)
                .ToListAsync();
        }
    }
}
