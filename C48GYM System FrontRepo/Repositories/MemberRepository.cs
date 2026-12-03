using C48GYM_System_FrontRepo.Data;
using C48GYM_System_FrontRepo.Models;
using Microsoft.EntityFrameworkCore;

namespace C48GYM_System_FrontRepo.Repositories
{
    public class MemberRepository : IMemberRepository
    {
        private readonly GymDbContext _context;

        public MemberRepository(GymDbContext context)
        {
            _context = context;
        }

        public IQueryable<Member> GetAll()
        {
            return _context.Members.AsNoTracking();
        }
    }
}
