using C48GYM_System_FrontRepo.Models;

namespace C48GYM_System_FrontRepo.Services
{
    public interface IMemberService
    {
        IReadOnlyList<MemberViewModel> GetAllMembers();
    }
}
