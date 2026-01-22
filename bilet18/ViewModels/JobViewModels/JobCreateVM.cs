using System.ComponentModel.DataAnnotations;

namespace bilet18.ViewModels.JobViewModels
{
    public class JobCreateVM
        
    {
       
        [Required, MaxLength(256)]
        public string Name { get; set; } = string.Empty;

    }
}
