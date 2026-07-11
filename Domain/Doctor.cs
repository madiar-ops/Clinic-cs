namespace ClinicAPI.Domain
{
    public class Doctor
    {
        public int Id { get; set; }
        public string Name { get; set; }

        public int SpecialtyId { get; set; }
        public Specialty? Specialty { get; set; } = null;

        public List<Appointment>? Appointments { get; set; } = null;

        
        public List<Patient>? Patients { get; set; } = null;
    }
}
