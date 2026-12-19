namespace MVC_2.Entities
{
    public abstract class BaseEntitiy
    {
        public int Id { get; set; }

        public DateTime CreatedAt { get; set; }

        public DateTime UpdatedAt { get; set; }
    }
}