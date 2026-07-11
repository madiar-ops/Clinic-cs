using ClinicAPI.Dtos;
using ClinicAPI.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace ClinicAPI.Controllers
{
    [ApiController]
    [Route("api/patients")]
    public class PatientsController : ControllerBase
    {
        private readonly IPatientService _patientService;

        public PatientsController(IPatientService patientService)
        {
            _patientService = patientService;
        }

        // /api/patients
        [HttpPost]
        public async Task<IActionResult> AddPatient([FromBody] CreatePatientDto dto)
        {
            var newPatient = await _patientService.AddPatient(dto);
            return Ok(newPatient);
        }

        ///api/patients 
        [HttpGet]
        public async Task<IActionResult> GetPatients()
        {
            var patients = await _patientService.GetPatients();
            return Ok(patients);
        }
    }
}
