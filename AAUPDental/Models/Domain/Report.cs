using System.ComponentModel.DataAnnotations;

namespace AAUPDental.Models.Domain
{
    public class Report
    {
        [Required]
        public string Id { get; set; } = Guid.NewGuid().ToString();
        [Required]
        public string Content { get; set; }
        [Required]
        public string Title { get; set; }
        public string? Status { get; set; } = "wait";
        public string? StudentId { get; set; } = Guid.NewGuid().ToString();
        public Student? Student { get; set; }
    }
}
