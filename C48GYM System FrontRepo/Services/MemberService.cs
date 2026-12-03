using AutoMapper;
using AutoMapper.QueryableExtensions;
using C48GYM_System_FrontRepo.Models;
using C48GYM_System_FrontRepo.Repositories;

namespace C48GYM_System_FrontRepo.Services
{
    public class MemberService : IMemberService
    {
        private readonly IMemberRepository _memberRepository;
        private readonly IMapper _mapper;

        public MemberService(IMemberRepository memberRepository, IMapper mapper)
        {
            _memberRepository = memberRepository;
            _mapper = mapper;
        }

        public IReadOnlyList<MemberViewModel> GetAllMembers()
        {
            return _memberRepository.GetAll()
                .OrderBy(member => member.Name)
                .ProjectTo<MemberViewModel>(_mapper.ConfigurationProvider)
                .ToList();
        }
    }
}
