using AutoMapper;
using C48GYM_System_FrontRepo.Models;

namespace C48GYM_System_FrontRepo.Mapping
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            CreateMap<Member, MemberViewModel>();
        }
    }
}
