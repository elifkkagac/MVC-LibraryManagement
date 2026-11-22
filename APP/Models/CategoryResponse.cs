using CORE.Domain;
using System.ComponentModel;

namespace APP.Models
{
    public class CategoryResponse : Record
    {
        public string Name { get; set; }
        [DisplayName("Book Count")]
        public int BookCountR { get; set; }
    }
}
