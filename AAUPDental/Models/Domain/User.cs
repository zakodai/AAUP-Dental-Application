using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.VisualStudio.Web.CodeGenerators.Mvc.Templates.BlazorIdentity.Pages.Manage;

namespace AAUPDental.Models.Domain
{
    public class User : IdentityUser
    {
        [Required]
        public string Name { get; set; }
        [Required]
        public Email Email { get; set; }
        public string? Address { get; set; }
        [Required]
        public string Gender { get; set; }
        [Required]
        public DateOnly DOB { get; set; }
        public string UserRole { get; set; }
        [NotMapped]
        public IList<IFormFile>? ClientFiles { get; set; }
        public byte[]? UserImg { get; set; }

    }
}
