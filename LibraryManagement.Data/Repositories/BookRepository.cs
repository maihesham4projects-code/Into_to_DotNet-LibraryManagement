using LibraryManagement.Data.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibraryManagement.Data.Repositories
{
    public class BookRepository
    {
        private readonly LibraryDbContext _db;
        public BookRepository()
        {
            _db = new LibraryDbContext();
        }
        public List<Book> GetAll()
        {
            return _db.Books.ToList();
        }

        public Book? GetById(int id)
        {
            return _db.Books.FirstOrDefault(b => b.Id == id);
        }

        public void Add(Book book)
        {
            _db.Books.Add(book);
        }
        public void Update(Book book)
        {
            _db.Books.Update(book);
            _db.SaveChanges();
        }
    }
}
