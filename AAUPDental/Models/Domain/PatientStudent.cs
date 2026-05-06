namespace AAUPDental.Models.Domain
{
    public class PatientStudent
    {
        public string PatientId { get; set; }
        public Patient Patient { get; set; }

        public string StudentId { get; set; }
        public Student Student { get; set; }
    }
}
