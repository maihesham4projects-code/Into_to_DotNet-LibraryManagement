using LibraryManagement.API.DTOs;
using LibraryManagement.API.Factoies;
using LibraryManagement.API.Helper;
using LibraryManagement.Data.Entities;
using LibraryManagement.Data.Repositories;

namespace LibraryManagement.API.Services
{

    public class BookService
    {
        private readonly BookRepository _bookRepository;
        private readonly BorrowingRepository _borrowingRepository;
        private readonly MemberRepository _memberRepository;

        private readonly NotificationFactory _notificationFactory;
        private readonly LibrarySettings _settings;

        public BookService()
        {
           

            _bookRepository = new BookRepository();
            _borrowingRepository = new BorrowingRepository();
            _memberRepository = new MemberRepository();

            _notificationFactory = new NotificationFactory();
            _settings = new LibrarySettings();
        }

        public List<BookDTO> GetAllBooks()
        {
            return _bookRepository.GetAll()
                .Select(book => new BookDTO
                {
                    Id = book.Id,
                    Title = book.Title,
                    Author = book.Author,
                    IsBorrowed = book.IsBorrowed
                }).ToList();
        }

        public BookDTO? GetBook(int id)
        {
            var book = _bookRepository.GetById(id);

            if (book == null)
                return null;

            return new BookDTO
            {
                Id = book.Id,
                Title = book.Title,
                Author = book.Author,
                IsBorrowed = book.IsBorrowed
            };
        }

        public void AddBook(CreateBookDTO dto)
        {
            BookValidationHelper.IsValid(dto);

            var book = new Book
            {
                Title = dto.Title,
                Author = dto.Author,
                IsBorrowed = false
            };

            _bookRepository.Add(book);
        }

        public void BorrowBook(int bookId, int memberId)
        {
            var book = _bookRepository.GetById(bookId);
            var member = _memberRepository.GetById(memberId);

            if (book == null)
                throw new KeyNotFoundException("Book not found.");

            if (member == null)
                throw new KeyNotFoundException("Member not found.");

            if (book.IsBorrowed)
                throw new InvalidOperationException("Book is already borrowed.");

            book.IsBorrowed = true;

            _bookRepository.Update(book);

            var record = new BorrowingRecord
            {
                BookId = bookId,
                MemberId = memberId,
                BorrowedAt = DateTime.UtcNow,
                DueDate = DateTime.UtcNow.AddDays(14)
            };

            _borrowingRepository.Add(record);

            var notification = _notificationFactory.Create(
                _settings.NotificationProvider);

            notification.Send(
                $"Hello {member.Name}, you borrowed {book.Title}.");
        }

        public void ReturnBook(int bookId, int memberId)
        {
            var book = _bookRepository.GetById(bookId);

            if (book == null)
                throw new KeyNotFoundException("Book not found.");

            if (!book.IsBorrowed)
                throw new InvalidOperationException("Book is not borrowed.");

            var records = _borrowingRepository.GetByMemberId(memberId);

            var record = records.FirstOrDefault(x =>
                x.BookId == bookId && x.ReturnedAt == null);

            if (record == null)
                throw new InvalidOperationException(
                    "No active borrowing record was found.");

            record.ReturnedAt = DateTime.UtcNow;
            book.IsBorrowed = false;

            _bookRepository.Update(book);

            var feeCalculator = new LateFeeCalculator();

            decimal fee = feeCalculator.Calculate(
                record.DueDate,
                record.ReturnedAt.Value,
                "Standard");

            Console.WriteLine($"Late fee: {fee}");

            var member = _memberRepository.GetById(memberId);

            var notification = _notificationFactory.Create(
                _settings.NotificationProvider);

            notification.Send(
                $"Hello {member?.Name}, your book has been returned.");
        }
    }
}
