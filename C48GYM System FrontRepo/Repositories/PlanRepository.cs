using C48GYM_System_FrontRepo.Data;
using C48GYM_System_FrontRepo.Models;
using Microsoft.EntityFrameworkCore;

namespace C48GYM_System_FrontRepo.Repositories
{
    public class PlanRepository : IPlanRepository
    {
        private readonly GymDbContext _context;

        public PlanRepository(GymDbContext context)
        {
            _context = context;
        }

        public IQueryable<Plan> GetAll()
        {
            return _context.Plans.AsNoTracking();
        }

        public Plan? GetById(int id)
        {
            return _context.Plans.FirstOrDefault(plan => plan.Id == id);
        }

        public bool HasActiveMemberships(int planId)
        {
            DateTime now = DateTime.Now;

            return _context.Memberships
                .Any(membership => membership.PlanId == planId && membership.EndDate > now);
        }

        public void Update(Plan plan)
        {
            _context.Plans.Update(plan);
        }

        public void SaveChanges()
        {
            _context.SaveChanges();
        }
    }
}
