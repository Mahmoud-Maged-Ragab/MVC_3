using MVC_2.Entities.Enums;
namespace MVC_2.Entities
{
    public abstract class GymUser:BaseEntitiy
    {

        public string Name { get; set; } = default!;
        public string Email { get; set; } = default!;
        public string Phone { get; set; } = default!;

        public DateTime DateOfBirth { get; set; }
        public Address Address { get; set; } = default!;

        public Gender Gender { get; set; }
    }
}
