using System.ComponentModel.DataAnnotations;

namespace bilet18.ViewModels.UserViewModels
{
    public class LoginVM
    {
        [Required, MaxLength(256), EmailAddress]
        public string Email { get; set; } = string.Empty;
        [Required, MaxLength(32), MinLength(8), DataType(DataType.Password)]
        public string Password { get; set; } = string.Empty;
    }
}
