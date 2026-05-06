using System.ComponentModel.DataAnnotations;

namespace AAUPDental.Models.Domain
{
    public class Appointment
    {
        [Required]
        public string Id { get; set; } = Guid.NewGuid().ToString();
        [Required]
        public DateOnly Date { get; set; }
        [Required]
        public TimeOnly Time { get; set; }
        public string? Status { get; set; } = "wait";
        public string? StudentId { get; set; } = Guid.NewGuid().ToString();
        public Student? Student { get; set; }

    }
}
