namespace ClinicAPI.Dtos
{
    public class AppointmentResponseDto
    {
        public int Id { get; set; }
        public DateTime DateTime { get; set; }

        public int DoctorId { get; set; }
        public string DoctorName { get; set; }

        public int PatientId { get; set; }

        public string PatientName { get; set; } 
    }
}
