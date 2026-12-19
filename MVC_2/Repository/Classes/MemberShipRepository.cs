using MVC_2.Entities;
using System.Linq.Expressions;
using MVC_2.Repository.Interfaces;
using Microsoft.EntityFrameworkCore;
namespace MVC_2.Repository.Classes
{
    public class MemberShipRepository : IMemberShipRepository
    {
        private readonly GymDBContext _dbContext;
        public MemberShipRepository(GymDBContext dbContext)
        {
            _dbContext = dbContext;
        }
        public async Task<bool> AnyAsync(Expression<Func<MemberShip, bool>> predicate, CancellationToken cancellationToken = default)
        {
            return await _dbContext.MemberShips.AnyAsync(predicate, cancellationToken);
        }
    }
}
