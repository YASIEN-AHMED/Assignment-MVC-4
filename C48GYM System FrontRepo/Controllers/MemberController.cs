using C48GYM_System_FrontRepo.Models;
using C48GYM_System_FrontRepo.Services;
using Microsoft.AspNetCore.Mvc;

namespace C48GYM_System_FrontRepo.Controllers
{
    public class MemberController : Controller
    {
        private readonly IMemberService _memberService;

        public MemberController(IMemberService memberService)
        {
            _memberService = memberService;
        }

        public IActionResult Index()
        {
            IReadOnlyList<MemberViewModel> members = _memberService.GetAllMembers();

            return View(members);
        }
    }
}
