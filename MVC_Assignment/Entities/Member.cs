using MVC_Assignment.Entities.Enums;

namespace MVC_Assignment.Entities
{
    public class Member : GymUser
    {
        // Created_At in the database ------> wtih name JoinDate
        public string? Photo { get; set; }

        public ICollection<Membership> Memberships { get; set; }
    }
}