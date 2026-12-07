using G_ASP_NET_83_MVC05.ViewModels.Memberships;

namespace G_ASP_NET_83_MVC05.Services.Interfaces
{
    public interface IMembershipService
    {
        Task<IEnumerable<MembershipViewModel>> GetAllMembershipsAsync(CancellationToken ct = default);
    }
}
