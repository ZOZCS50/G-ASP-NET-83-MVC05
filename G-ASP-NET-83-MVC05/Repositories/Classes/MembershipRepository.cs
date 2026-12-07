using G_ASP_NET_83_MVC05.Repositories.Interfaces;
using GymManagementSystemG02.Contexts;
using GymManagementSystemG02.Entities;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace G_ASP_NET_83_MVC05.Repositories.Classes
{
    public class MembershipRepository : GenericRepository<Membership>, IMembershipRepository
    {
        private readonly GymDbContext _gymDbContext;
        public MembershipRepository(GymDbContext gymDbContext) : base(gymDbContext)
        {
            _gymDbContext = gymDbContext;
        }

        public async Task<IEnumerable<Membership>> GetAllMembershipsWithMemberAndPlanAsync(Expression<Func<Membership, bool>>? predicate = null, CancellationToken ct = default)
        {
            return predicate is null?
            await _gymDbContext.Memberships.AsNoTracking().Include(M => M.Member).Include(M => M.Plan).ToListAsync(ct):
            await _gymDbContext.Memberships.AsNoTracking().Include(M => M.Member).Include(M => M.Plan).Where(predicate).ToListAsync(ct);
        }
    }
}
