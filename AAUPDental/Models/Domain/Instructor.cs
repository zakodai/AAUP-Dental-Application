namespace AAUPDental.Models.Domain
{
    public class Instructor : User
    {
        public ICollection<Student> Students { get; set; } = new List<Student>();
    }
}
