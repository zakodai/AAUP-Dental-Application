namespace AAUPDental.Models.Domain
{
    public class Patient : User
    {
        public byte[]? TeethImage { get; set; }
        public ICollection<PatientStudent> PatientStudents { get; set; } = new List<PatientStudent>();
    }
}
