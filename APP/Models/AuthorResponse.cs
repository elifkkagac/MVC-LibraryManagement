using CORE.Domain;
using System.ComponentModel;

namespace APP.Models
{
    public class AuthorResponse : Record
    {
        public string Name { get; set; }
        [DisplayName("Birth Date")]
        public DateTime? BirthDate { get; set; }
        [DisplayName("Book Count")]
        public int BookCountR { get; set; }
    }
}
