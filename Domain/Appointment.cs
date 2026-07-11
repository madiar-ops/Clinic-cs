namespace ClinicAPI.Domain
{
    //M:M
    public class Appointment
    {
        public int Id { get; set; }

        public int DoctorId { get; set; }
        public Doctor? Doctor { get; set; } = null;

        public int PatientId { get; set; }
        public Patient? Patient { get; set; } = null;
        public string PatientName { get; set; }

        public DateTime DateTime { get; set; }
    }
}
