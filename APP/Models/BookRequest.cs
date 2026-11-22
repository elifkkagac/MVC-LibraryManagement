using CORE.Domain;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace APP.Models
{
    public class BookRequest : Record
    {
        [Required, StringLength(200)]
        public string Title { get; set; }
        [StringLength(20)]
        public string ISBN { get; set; }
        [Range(typeof(decimal), "0", "1000000")]
        public decimal Price { get; set; }
        [DataType(DataType.Date)]
        [DisplayName("Publication Date")]
        public DateTime PublicationDate { get; set; }
        [DisplayName("Available")]
        public bool IsAvailable { get; set; }
        [Range(1, int.MaxValue, ErrorMessage = "Select a category.")]
        [DisplayName("Category")]
        public int CategoryId { get; set; }
        [DisplayName("Authors")]
        public List<int> AuthorIds { get; set; } = new();
    }
}
