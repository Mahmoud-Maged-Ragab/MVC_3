using MVC_2.Entities;
using MVC_2.Repository.Interfaces;
using Microsoft.EntityFrameworkCore;
using MVC_2.Repository;
using System.Reflection.Metadata.Ecma335;

namespace MVC_2.Repository.Classes
{
    public class PlanRepository : IPlanRepository
    {
        private readonly GymDBContext _dbContext;
        public PlanRepository(GymDBContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<IEnumerable<Plan>> GetAllAsync(CancellationToken ct = default)
        {
            return await _dbContext.Plans.ToListAsync(ct);
        }

        public async Task<Plan?> GetPlanbyIdAsync(int id, CancellationToken ct = default)
        {
            return await _dbContext.Plans.FindAsync([id], ct);
            //_dbContext.Plans.Any();
        }
    }
}
