using CORE.Domain;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel;

namespace APP.Models
{
    public class AuthorRequest : Record
    {
        [Required, StringLength(100)]
        public string Name { get; set; }
        [DataType(DataType.Date)]
        [DisplayName("Birth Date")]
        public DateTime? BirthDate { get; set; }
    }
}
