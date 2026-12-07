using AutoMapper;
using G_ASP_NET_83_MVC05.Repositories.Interfaces;
using G_ASP_NET_83_MVC05.Services.Interfaces;
using G_ASP_NET_83_MVC05.ViewModels.Memberships;

namespace G_ASP_NET_83_MVC05.Services.Classes
{
    public class MembershipService : IMembershipService
    {
        private readonly IMembershipRepository _membershipRepository;
        private readonly IMapper _mapper;

        public MembershipService(IMembershipRepository membershipRepository,IMapper mapper)
        {
            _membershipRepository = membershipRepository;
            _mapper = mapper;

        }
        public async Task<IEnumerable<MembershipViewModel>> GetAllMembershipsAsync(CancellationToken ct = default)
        {
            var memberships = await _membershipRepository.GetAllMembershipsWithMemberAndPlanAsync(ct:ct);

            var membershipsViewModel=_mapper.Map<IEnumerable<MembershipViewModel>>(memberships);

            return membershipsViewModel;
        }
    }
}
