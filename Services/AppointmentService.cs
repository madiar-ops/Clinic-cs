using ClinicAPI.Domain;
using ClinicAPI.Dtos;
using ClinicAPI.Interfaces;

namespace ClinicAPI.Services
{
    public class AppointmentService : IAppointmentService
    {
        private readonly IAppointmentRepository _appointmentRepository;

        public AppointmentService(IAppointmentRepository appointmentRepository)
        {
            _appointmentRepository = appointmentRepository;
        }

        public async Task<Appointment> CreateAppointment(CreateAppointmentDto dto)
        {
            
            bool doctorBusy = await _appointmentRepository
                .IsDoctorBusy(dto.DoctorId, dto.DateTime);

            if (doctorBusy)
                throw new BadHttpRequestException("Это время у врача уже занято");

            
            bool patientBusy = await _appointmentRepository
                .IsPatientBusy(dto.PatientId, dto.DateTime);

            if (patientBusy)
                throw new BadHttpRequestException("Вы уже записаны к другому специалисту на это время");

            var appointment = new Appointment
            {
                DoctorId = dto.DoctorId,
                PatientId = dto.PatientId,
                PatientName = dto.PatientName,
                DateTime = dto.DateTime
            };

            return await _appointmentRepository.AddAppointment(appointment);
        }

        public async Task<List<AppointmentResponseDto>> GetPatientAppointments(int patientId)
        {
            var appointments = await _appointmentRepository.GetByPatientId(patientId);

            return appointments.Select(a => new AppointmentResponseDto
            {
                Id = a.Id,
                DateTime = a.DateTime,
                DoctorId = a.DoctorId,
                DoctorName = a.Doctor?.Name,
                PatientId = a.PatientId
            }).ToList();
        }
    }
}
