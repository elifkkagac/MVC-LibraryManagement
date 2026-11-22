using CORE.Domain;
using System.ComponentModel;

namespace APP.Models
{
    public class BookResponse : Record
    {
        public string Title { get; set; }
        public string ISBN { get; set; }
        public decimal Price { get; set; }
        [DisplayName("Publication Date")]
        public DateTime PublicationDate { get; set; }
        [DisplayName("Available")]
        public bool IsAvailable { get; set; }
        public int CategoryId { get; set; }
        [DisplayName("Category")]
        public string CategoryNameR { get; set; }
        [DisplayName("Authors")]
        public List<AuthorResponse> AuthorsR { get; set; } = new();
    }
}
