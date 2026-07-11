using ClinicAPI.Dtos;
using ClinicAPI.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace ClinicAPI.Controllers
{
    [ApiController]
    [Route("api/specialties")]
    public class SpecialtiesController : ControllerBase
    {
        private readonly ISpecialtyService _specialtyService;

        public SpecialtiesController(ISpecialtyService specialtyService)
        {
            _specialtyService = specialtyService;
        }

        //  /api/specialties 
        [HttpPost]
        public async Task<IActionResult> AddSpecialty([FromBody] CreateSpecialtyDto dto)
        {
            var newSpecialty = await _specialtyService.AddSpecialty(dto);
            return Ok(newSpecialty);
        }
    }
}
