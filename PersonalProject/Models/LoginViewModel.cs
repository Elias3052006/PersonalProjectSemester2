using System.ComponentModel.DataAnnotations;

namespace ViewLayer.Models
{
    public class LoginViewModel
    {
        [Required(ErrorMessage = "Enter a valid Email")]
        public string Email { get; set; }
        [Required(ErrorMessage = "Enter a valid password")]
        public string Password { get; set; }
        public string? ErrorMessage { get; set; }

    }
}
