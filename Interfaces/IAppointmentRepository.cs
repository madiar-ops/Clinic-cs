using ClinicAPI.Domain;

namespace ClinicAPI.Interfaces
{
    public interface IAppointmentRepository
    {
        Task<bool> IsDoctorBusy(int doctorId, DateTime dateTime);

        Task<bool> IsPatientBusy(int patientId, DateTime dateTime);

        Task<Appointment> AddAppointment(Appointment appointment);

        Task<List<Appointment>> GetByPatientId(int patientId);
    }
}
