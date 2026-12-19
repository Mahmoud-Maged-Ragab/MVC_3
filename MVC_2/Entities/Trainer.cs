using MVC_2.Entities.Enums;

namespace MVC_2.Entities
{
    public class Trainer:GymUser
    {

        public DateTime HireDate { get; set; }

        public Specilaties Specilaties { get; set; }

        public ICollection<Session> Sessions { get; set; } = default!;
    }
}
