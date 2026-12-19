namespace MVC_2.Entities
{
    public class MemberShip:BaseEntitiy
    {

        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public Member Member { get; set; } = default!;
        public int MemberId { get; set; }

        public Plan Plan { get; set; } = default!;
        public int PlanId { get; set; }


        public string Status => StartDate > DateTime.Now ? "Upcoming" : EndDate < DateTime.Now ? "Expired" : "Active";
    }
}
