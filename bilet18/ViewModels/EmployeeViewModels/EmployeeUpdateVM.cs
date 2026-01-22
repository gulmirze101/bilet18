using System.ComponentModel.DataAnnotations;

namespace bilet18.ViewModels.EmployeeViewModels
{
    public class EmployeeUpdateVM
    {
        [Required]
        public int Id { get; set; }
        [Required, MaxLength(256)]
        public string Name { get; set; } = string.Empty;
        [Required, MaxLength(1024)]
        public string Description { get; set; } = string.Empty;
        [Required]
        public IFormFile ?Image { get; set; } = null!;
        [Required]

        public int JobId { get; set; }

    }
}
