using System.ComponentModel.DataAnnotations;
namespace APP.Authentication.Models
{
    public class RegisterRequest
    {
        [Required, StringLength(30, MinimumLength = 3)] public string UserName { get; set; }
        [Required, MinLength(6)] public string Password { get; set; }
        [Required, Compare(nameof(Password))] public string ConfirmPassword { get; set; }
    }
}
