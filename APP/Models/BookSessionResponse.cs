using System.ComponentModel;
namespace APP.Models
{
    public class BookSessionResponse
    {
        public int AuthenticatedUserId { get; set; }
        public int BookId { get; set; }
        public string Title { get; set; }
        public decimal Price { get; set; }
        [DisplayName("Price")]
        public string PriceText { get; set; }
    }
}
