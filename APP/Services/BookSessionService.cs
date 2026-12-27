using APP.Models;
using CORE.Services;
using CORE.Session.Services;
namespace APP.Services
{
    public class BookSessionService
    {
        const string KEY = "BookSession";
        private readonly SessionService _sessionService;
        private readonly IService<BookRequest, BookResponse> _bookService;
        public BookSessionService(SessionService sessionService,
            IService<BookRequest, BookResponse> bookService)
        {
            _sessionService = sessionService;
            _bookService = bookService;
        }
        public List<BookSessionResponse> Get()
        {
            var sessionBooks = _sessionService.Get<List<BookSessionResponse>>(KEY);
            if (sessionBooks is not null)
            {
                sessionBooks = sessionBooks.Where(sb => sb.AuthenticatedUserId ==
                    _sessionService.AuthenticatedUserId).ToList();
                if (sessionBooks.Count > 0)
                {
                    var minimum = sessionBooks.Min(sb => sb.Price).ToString("N2");
                    var maximum = sessionBooks.Max(sb => sb.Price).ToString("N2");
                    var average = sessionBooks.Average(sb => sb.Price).ToString("N2");
                    sessionBooks.Add(new BookSessionResponse
                    {
                        PriceText = $"Minimum: {minimum}, Maximum: {maximum}, Average: {average}"
                    });
                }
                return sessionBooks;
            }
            return new List<BookSessionResponse>();
        }
        public void Add(int bookId)
        {
            var book = _bookService.Single(bookId);
            if (book is not null)
            {
                var sessionBooks = _sessionService.Get<List<BookSessionResponse>>(KEY)
                    ?? new List<BookSessionResponse>();
                if (!sessionBooks.Any(sb => sb.BookId == book.Id &&
                    sb.AuthenticatedUserId == _sessionService.AuthenticatedUserId))
                {
                    sessionBooks.Add(new BookSessionResponse
                    {
                        AuthenticatedUserId = _sessionService.AuthenticatedUserId,
                        BookId = book.Id,
                        Title = book.Title,
                        Price = book.Price,
                        PriceText = book.Price.ToString("N2")
                    });
                    _sessionService.Set(KEY, sessionBooks);
                }
            }
        }
        public void Remove(int bookId)
        {
            var sessionBooks = _sessionService.Get<List<BookSessionResponse>>(KEY)
                ?? new List<BookSessionResponse>();
            sessionBooks.RemoveAll(sb => sb.BookId == bookId &&
                sb.AuthenticatedUserId == _sessionService.AuthenticatedUserId);
            _sessionService.Set(KEY, sessionBooks);
        }
        public void Clear()
        {
            var sessionBooks = _sessionService.Get<List<BookSessionResponse>>(KEY)
                ?? new List<BookSessionResponse>();
            sessionBooks.RemoveAll(sb => sb.AuthenticatedUserId ==
                _sessionService.AuthenticatedUserId);
            _sessionService.Set(KEY, sessionBooks);
        }
    }
}
