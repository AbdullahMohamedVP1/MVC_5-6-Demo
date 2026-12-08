using AutoMapper;
using MVC_Demo_S04.Entites;
using MVC_Demo_S04.Repositories.Interfaces;
using MVC_Demo_S04.Services.Interfaces;
using MVC_Demo_S04.ViewModels.Members;


namespace MVC_Demo_S04.Services.Classes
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

        public async Task<bool> CreateMemberAsync(CreateMemberViewModel model, CancellationToken ct = default)
        {
            var isOldEnough = model.DateOfBirth <= DateOnly.FromDateTime(DateTime.UtcNow.AddYears(-18));
            if (!isOldEnough)
                return false;

            if (await _memberRepository.AnyAsync(m => m.Email == model.Email, ct))
                return false;

            if (await _memberRepository.AnyAsync(m => m.Phone == model.Phone, ct))
                return false;

            var member = _mapper.Map<Member>(model);

            var result = await _memberRepository.AddAsync(member, ct);
            return result > 0;
        }

        public async Task<IEnumerable<MemberViewModel>> GetAllMembersAsync(CancellationToken ct = default)
        {
            var members = await _memberRepository.GetAllAsync(ct);

            var membersViewModels = members.Select(m => new MemberViewModel
            {
                Id = m.Id,
                Name = m.Name,
                Email = m.Email,
                Phone = m.Phone,
                Gender = m.Gender.ToString()
            });

            return membersViewModels;
        }

        public async Task<MemberDetailsViewModel?> GetMemberDetailsAsync(int memberId, CancellationToken ct = default)
        {
            var now = DateTime.Now;

            var member = await _memberRepository.GetMemberWithCurrentOrUpcomingMembershipAsync(memberId, now, ct);
            if (member is null)
                return null;

            var membership = member.MemberSubscriptions.FirstOrDefault();
            var viewModel = new MemberDetailsViewModel
            {
                Id = member.Id,
                Name = member.Name,
                Email = member.Email,
                Phone = member.Phone,
                Gender = member.Gender.ToString(),
                DateOfBirth = member.DateOfBirth.ToString(),
                Address = $"{member.Address.BuildingNumber} - {member.Address.Street} - {member.Address.City}",
                PlanName = membership?.Plan.Name,
                MembershipStartDate = membership?.StartDate.ToShortDateString(),
                MembershipEndDate = membership?.EndDate.ToShortDateString(),
                MembershipStatus = membership is null ? null :
                    membership.StartDate <= now ? "Active" : "Upcoming"
            };

            return viewModel;
        }

        #region Edit
        public async Task<UpdateMemberViewModel?> GetMemberToUpdateAsync(int memberId, CancellationToken ct = default)
        {
            var member = await _memberRepository.GetByIdAsync(memberId, ct);
            if (member is null)
                return null;

            return _mapper.Map<UpdateMemberViewModel>(member);
        }

        public async Task<bool> UpdateMemberAsync(int memberId, UpdateMemberViewModel model, CancellationToken ct = default)
        {
            var isOldEnough = model.DateOfBirth <= DateOnly.FromDateTime(DateTime.UtcNow.AddYears(-18));
            if (!isOldEnough)
                return false;

            var member = await _memberRepository.GetByIdAsync(memberId, ct);
            if (member is null)
                return false;

            // Email and phone must stay unique, ignoring this member's own row
            if (await _memberRepository.AnyAsync(m => m.Email == model.Email && m.Id != memberId, ct))
                return false;

            if (await _memberRepository.AnyAsync(m => m.Phone == model.Phone && m.Id != memberId, ct))
                return false;

            _mapper.Map(model, member);
            member.UpdatedAt = DateTime.Now;

            return await _memberRepository.UpdateAsync(ct) > 0;
        }
        #endregion

        #region Delete
        public async Task<MemberViewModel?> GetMemberToDeleteAsync(int memberId, CancellationToken ct = default)
        {
            var member = await _memberRepository.GetByIdAsync(memberId, ct);
            if (member is null)
                return null;

            return new MemberViewModel
            {
                Id = member.Id,
                Name = member.Name,
                Email = member.Email,
                Phone = member.Phone,
                Gender = member.Gender.ToString()
            };
        }

        public async Task<bool> DeleteMemberAsync(int memberId, CancellationToken ct = default)
        {
            var now = DateTime.Now;

            // Loads only the current/upcoming membership (if any)
            var member = await _memberRepository.GetMemberWithCurrentOrUpcomingMembershipAsync(memberId, now, ct);
            if (member is null)
                return false;

            // A member with a current or upcoming membership can not be deleted
            if (member.MemberSubscriptions.Any())
                return false;

            // The query above was AsNoTracking, so load a tracked entity to delete
            var memberToDelete = await _memberRepository.GetByIdAsync(memberId, ct);
            if (memberToDelete is null)
                return false;

            return await _memberRepository.DeleteAsync(memberToDelete, ct) > 0;
        }
        #endregion
    }
}