using System.ComponentModel.DataAnnotations;
namespace APP.Authentication.Models
{
    public class LoginRequest
    {
        [Required, StringLength(30, MinimumLength = 3)] public string UserName { get; set; }
        [Required] public string Password { get; set; }
    }
}
