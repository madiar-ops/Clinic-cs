namespace ClinicAPI.Dtos
{

    public class CreateAppointmentDto
    {
        public int DoctorId { get; set; }
        public int PatientId { get; set; }

        public string PatientName { get; set; }
        public DateTime DateTime { get; set; }
    }
}
