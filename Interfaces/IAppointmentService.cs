using ClinicAPI.Domain;
using ClinicAPI.Dtos;

namespace ClinicAPI.Interfaces
{
    public interface IAppointmentService
    {
        Task<Appointment> CreateAppointment(CreateAppointmentDto dto);

        Task<List<AppointmentResponseDto>> GetPatientAppointments(int patientId);
    }
}
