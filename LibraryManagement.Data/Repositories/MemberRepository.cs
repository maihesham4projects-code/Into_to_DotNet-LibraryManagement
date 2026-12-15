using LibraryManagement.Data.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibraryManagement.Data.Repositories
{
    public class MemberRepository
    {
        private readonly LibraryDbContext _context;

        public MemberRepository()
        {
            _context = new LibraryDbContext();
        }

        public Member? GetById(int id)
        {
            return _context.Members.Find(id);
        }

        public void Add(Member member)
        {
            _context.Members.Add(member);
            _context.SaveChanges();
        }
    }
}
