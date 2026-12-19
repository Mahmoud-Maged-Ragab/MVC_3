using MVC_2.Entities;
using MVC_2.Repository.Interfaces;


namespace MVC_2.Repository.Classes
{
    public class FakeRepos : IPlanRepository
    {
        public Task<IEnumerable<Plan>> GetAllAsync(CancellationToken ct = default)
        {
            throw new NotImplementedException();
        }
    }
}
