using CORE.Domain;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace APP.Domain
{
    public class User : Record
    {
        [Required, StringLength(30)] public string UserName { get; set; }
        [Required] public string Password { get; set; }
        public DateTime RegistrationDate { get; set; }
        public bool IsOnline { get; set; }
        public int StatusId { get; set; }
        public Status Status { get; set; }
        public List<UserRole> UserRoles { get; set; } = new();
        [NotMapped]
        public List<int> RoleIds
        {
            get => UserRoles.Select(ur => ur.RoleId).ToList();
            set => UserRoles = value.Select(id => new UserRole { RoleId = id }).ToList();
        }
    }
}
