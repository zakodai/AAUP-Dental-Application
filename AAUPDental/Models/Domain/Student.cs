using System.ComponentModel.DataAnnotations;

namespace AAUPDental.Models.Domain
{
    public class Student : User
    {
        [Required]
        public int AcadamicYear { get; set; }

        public string? InstructorId { get; set; } = Guid.NewGuid().ToString();
        public Instructor? Instructor { get; set; }

        public ICollection<PatientStudent> PatientStudents { get; set; } = new List<PatientStudent>();

        public ICollection<Report> Reports { get; set; } = new List<Report>();

        public ICollection<Appointment> Appointments { get; set; } = new List<Appointment>();
    }
}
