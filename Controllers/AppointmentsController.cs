using ClinicAPI.Dtos;
using ClinicAPI.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace ClinicAPI.Controllers
{
    [ApiController]
    [Route("api/appointments")]
    public class AppointmentsController : ControllerBase
    {
        private readonly IAppointmentService _appointmentService;

        public AppointmentsController(IAppointmentService appointmentService)
        {
            _appointmentService = appointmentService;
        }

        // /api/appointments
        
        [HttpPost]
        public async Task<IActionResult> CreateAppointment([FromBody] CreateAppointmentDto dto)
        {
            var appointment = await _appointmentService.CreateAppointment(dto);
            return Ok(appointment);
        }

        //  /api/appointments/patient/{patientId} 
        [HttpGet("patient/{patientId}")]
        public async Task<IActionResult> GetPatientAppointments(int patientId)
        {
            var appointments = await _appointmentService.GetPatientAppointments(patientId);
            return Ok(appointments);
        }
    }
}
