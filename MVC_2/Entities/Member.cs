namespace MVC_2.Entities
{
    public class Member: GymUser
    {

        public ICollection<MemberShip> MemberShipSubscriptions { get; set; } = default!;


    }
}
