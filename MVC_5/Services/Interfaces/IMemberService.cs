using MVC_Demo_S04.Services.Classes;
using MVC_Demo_S04.ViewModels.Members;

namespace MVC_Demo_S04.Services.Interfaces
{
    public interface IMemberService
    {
        Task<IEnumerable<MemberViewModel>> GetAllMembersAsync(CancellationToken ct = default);
        Task<MemberDetailsViewModel?> GetMemberDetailsAsync(int memberId, CancellationToken ct = default);
        Task<bool> CreateMemberAsync(CreateMemberViewModel model, CancellationToken ct = default);

        Task<UpdateMemberViewModel?> GetMemberToUpdateAsync(int memberId, CancellationToken ct = default);
        Task<bool> UpdateMemberAsync(int memberId, UpdateMemberViewModel model, CancellationToken ct = default);

        Task<MemberViewModel?> GetMemberToDeleteAsync(int memberId, CancellationToken ct = default);
        Task<bool> DeleteMemberAsync(int memberId, CancellationToken ct = default);
    }
}