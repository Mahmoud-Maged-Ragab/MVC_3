using MVC_2.Entities;
using System.Linq.Expressions;

namespace MVC_2.Repository.Interfaces
{
    public interface IMemberShipRepository
    {
        Task<bool> AnyAsync(Expression<Func<MemberShip, bool>> predicate, CancellationToken cancellationToken = default);
    }
}
