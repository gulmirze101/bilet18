using System.ComponentModel.DataAnnotations;

namespace bilet18.ViewModels.JobViewModels
{
    public class JobUpdateVM
    {
        [Required]
        public int Id { get; set; }
        [Required, MaxLength(256)]
        public string Name { get; set; } = string.Empty;
    }
}
