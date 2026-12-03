using C48GYM_System_FrontRepo.Models;

namespace C48GYM_System_FrontRepo.Repositories
{
    public interface IMemberRepository
    {
        IQueryable<Member> GetAll();
    }
}
