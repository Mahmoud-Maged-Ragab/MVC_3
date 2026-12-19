using MVC_2.Entities;
namespace MVC_2.Repository.Interfaces
{
    public interface IPlanRepository
    {
        Task<IEnumerable<Plan>> GetAllAsync(CancellationToken ct=default);
        Task<Plan?>GetPlanbyIdAsync(int id, CancellationToken ct = default);
    }
}
