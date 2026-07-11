namespace ClinicAPI.Domain
{
    public class Patient
    {
        public int Id { get; set; }
        public string Name { get; set; }

        public List<Appointment>? Appointments { get; set; } = null;

        public List<Doctor>? Doctors { get; set; } = null;
    }
}
