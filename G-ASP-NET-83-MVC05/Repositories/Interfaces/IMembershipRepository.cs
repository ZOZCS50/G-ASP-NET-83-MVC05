using GymManagementSystemG02.Entities;
using System.Linq.Expressions;

namespace G_ASP_NET_83_MVC05.Repositories.Interfaces
{
    public interface IMembershipRepository:IGenericRepository<Membership>
    {
        Task<IEnumerable<Membership>> GetAllMembershipsWithMemberAndPlanAsync(Expression<Func<Membership,bool>>? predicate=null,CancellationToken ct=default);


    }
}
