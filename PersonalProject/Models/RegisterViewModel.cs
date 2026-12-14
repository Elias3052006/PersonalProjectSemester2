using System.ComponentModel.DataAnnotations;
using LogicLayer.Request;

namespace ViewLayer.Models
{
    public class RegisterViewModel
    {
        [Required(ErrorMessage = "Name is required")]
        public string Name { get; set; } 

        [Required(ErrorMessage = "Email is required")]
        [EmailAddress(ErrorMessage = "Enter a valid email address")]
        public string Email { get; set; } 

        [Required(ErrorMessage = "Password is required")]
        [MinLength(8, ErrorMessage = "Password must be at least 8 characters")]
        public string Password { get; set; } 

        [Required(ErrorMessage = "Repeat your password")]
        [Compare(nameof(Password), ErrorMessage = "Passwords do not match")]
        public string ConfirmPassword { get; set; } 

        public CreateUserRequest ToRequest()
        {
            return new CreateUserRequest(Name, Password, Email);
        }
    }
}
