using C48GYM_System_FrontRepo.Models;

namespace C48GYM_System_FrontRepo.Repositories
{
    public interface IPlanRepository
    {
        IQueryable<Plan> GetAll();
        Plan? GetById(int id);
        bool HasActiveMemberships(int planId);
        void Update(Plan plan);
        void SaveChanges();
    }
}
