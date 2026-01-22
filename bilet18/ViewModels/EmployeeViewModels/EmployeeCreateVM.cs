using System.ComponentModel.DataAnnotations;
using bilet18.Models;
using Microsoft.AspNetCore.Antiforgery;

namespace bilet18.ViewModels.EmployeeViewModels
{
    public class EmployeeCreateVM
    {
        [Required, MaxLength(256)]
        public string Name { get; set; } = string.Empty;
        [Required, MaxLength(1024)]
        public string Description { get; set; } = string.Empty;
        [Required]
        public IFormFile Image { get; set; } = null!;
        [Required]

        public int JobId { get; set; }
        
    }
}
