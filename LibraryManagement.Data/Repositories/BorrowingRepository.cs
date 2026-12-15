using LibraryManagement.Data.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibraryManagement.Data.Repositories
{
    public class BorrowingRepository
    {
        private readonly LibraryDbContext _context;

        public BorrowingRepository()
        {
            _context = new LibraryDbContext();
        }

        public void Add(BorrowingRecord record)
        {
            _context.BorrowingRecords.Add(record);
            _context.SaveChanges();
        }

        public List<BorrowingRecord> GetByMemberId(int memberId)
        {
            return _context.BorrowingRecords
                .Where(x => x.MemberId == memberId)
                .ToList();
        }
    }
}
