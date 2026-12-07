using AutoMapper;
using G_ASP_NET_83_MVC05.Repositories.Interfaces;
using G_ASP_NET_83_MVC05.Services.Interfaces;
using G_ASP_NET_83_MVC05.ViewModels.Members;
using GymManagement.ViewModels.Members;
using GymManagementSystemG02.Entities;



namespace G_ASP_NET_83_MVC05.Services.Classes
{
    public class MemberService : IMemberService
    {
        private readonly IMemberRepository _memberRepository;
        private readonly IMembershipRepository _membershipRepository;
        private readonly IMapper _mapper;

        public MemberService(IMemberRepository memberRepository, IMembershipRepository membershipRepository,IMapper mapper)
        {
            _memberRepository = memberRepository;
            _membershipRepository = membershipRepository;
            _mapper = mapper;
        }

        public async Task<bool> CreateMemberAsync(CreateMemberViewModel createMember, CancellationToken ct = default)
        {
            if (await _memberRepository.AnyAsync(M => M.Email == createMember.Email)) return false;
            if (await _memberRepository.AnyAsync(M => M.Phone == createMember.Phone)) return false;

            //var member = new Member()
            //{
            //    Name=createMember.Name,
            //    Email=createMember.Email,
            //    Phone=createMember.Phone,
            //    DateOfBirth=createMember.DateOfBirth,
            //    Gender=createMember.Gender,
            //    Address=new Address() {BuildingNumber=createMember.BuildingNumber,Street=createMember.Street,City=createMember.City }
            //};
            var member = _mapper.Map<Member>(createMember);

            return await _memberRepository.AddAsync(member,ct)>0;

        }

        public async Task<bool> DeleteMemberAsync(int id, CancellationToken ct = default)
        {
            var member = await _memberRepository.FirstOrDefault(M => M.Id == id, true, ct);
            if (member is null) return false;

            var flag = await _membershipRepository.AnyAsync(M => M.MemberId == id && M.EndDate > DateTime.Now, ct);
            if (flag) return false;

            return await _memberRepository.DeleteAsync(member, ct)>0;
        }

        public async Task<IEnumerable<MemberViewModel>> GetAllMembersAsync(CancellationToken ct = default)
        {
            var members =await _memberRepository.GetAllAsync(ct);

            //var membersViewModel = members.Select(M => new MemberViewModel()
            //{
            //    Id = M.Id,
            //    Name = M.Name,
            //    Email = M.Email,
            //    Phone = M.Phone,
            //    Gender = M.Gender.ToString()
            //});

            var membersViewModel = _mapper.Map<IEnumerable<MemberViewModel>>(members);

            return membersViewModel;


        }

        public async Task<MemberDetailsViewModel?> GetMemberDetailsAsync(int id, CancellationToken ct = default)
        {
            var member = await _memberRepository.GetByIdAsync(id, ct);
            
            if (member is null) return null;

            //var memberViewModel = new MemberDetailsViewModel()
            //{
            //    Id = member.Id,
            //    Name = member.Name,
            //    Email = member.Email,
            //    Phone = member.Phone,
            //    Gender = member.Gender.ToString(),
            //    DateOfBirth=member.DateOfBirth.ToString(),
            //    Address=$"{member.Address.BuildingNumber} - {member.Address.Street} - {member.Address.City}"

            //};
            var memberViewModel = _mapper.Map<MemberDetailsViewModel>(member);

            return memberViewModel;
        }

        public async Task<UpdateMemberViewModel> GetMemberToUpdateAsync(int id, CancellationToken ct = default)
        {
            var member =await _memberRepository.FirstOrDefault(M => M.Id == id, ct: ct);
            if (member is null) return null;

            //var memberViewModel = new UpdateMemberViewModel()
            //{
            //    Name = member.Name,
            //    Email = member.Email,
            //    Phone = member.Phone,
            //    BuildingNumber=member.Address.BuildingNumber,
            //    Street=member.Address.Street,
            //    City=member.Address.City


            //};
            var memberViewModel = _mapper.Map<UpdateMemberViewModel>(member);
            return memberViewModel;
        }

        public async Task<bool> UpdateMemberAsync(int id, UpdateMemberViewModel updateMember, CancellationToken ct = default)
        {
            var member = await _memberRepository.FirstOrDefault(M => M.Id == id,true, ct: ct);

            if (member is null) return false;

            if (await _memberRepository.AnyAsync(M => M.Email == updateMember.Email && M.Id != id, ct)) return false;
            if (await _memberRepository.AnyAsync(M => M.Phone == updateMember.Phone && M.Id != id, ct)) return false;

            member.Email = updateMember.Email; 
            member.Phone = updateMember.Phone;
            member.Address.BuildingNumber = updateMember.BuildingNumber;
            member.Address.Street = updateMember.Street;
            member.Address.City = updateMember.City;


            return await _memberRepository.UpdateAsync(ct) > 0;
        }
    }
}
