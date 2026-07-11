using ClinicAPI.Domain;
using ClinicAPI.Dtos;

namespace ClinicAPI.Interfaces
{
    public interface IPatientService
    {
        Task<Patient> AddPatient(CreatePatientDto dto);

        Task<List<Patient>> GetPatients();
    }
}
