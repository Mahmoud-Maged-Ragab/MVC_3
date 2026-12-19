namespace MVC_2.Entities
{
    public class Session: BaseEntitiy
    {

        public string Description { get; set; } = default!;

        public int Capacity { get; set; }

        public DateTime StartDate { get; set; }

        public DateTime EndDate { get; set; }

        public Trainer Trainer { get; set; } = default!;

        public int trainerId { get; set; }
    }
}
