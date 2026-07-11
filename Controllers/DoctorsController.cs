using ClinicAPI.Dtos;
using ClinicAPI.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace ClinicAPI.Controllers
{
    [ApiController]
    [Route("api/doctors")]
    public class DoctorsController : ControllerBase
    {
        private readonly IDoctorService _doctorService;

        public DoctorsController(IDoctorService doctorService)
        {
            _doctorService = doctorService;
        }

        // /api/doctors 
        [HttpPost]
        public async Task<IActionResult> AddDoctor([FromBody] CreateDoctorDto dto)
        {
            var newDoctor = await _doctorService.AddDoctor(dto);
            return Ok(newDoctor);
        }

        //  /api/doctors?specialtyId=1 
        [HttpGet]
        public async Task<IActionResult> GetDoctors([FromQuery] int specialtyId)
        {
            var doctors = await _doctorService.GetDoctorsBySpecialty(specialtyId);
            return Ok(doctors);
        }
    }
}
