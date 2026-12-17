using System.ComponentModel.DataAnnotations.Schema;

namespace MVC_Assignment.Entities
{
    public class Membership : BaseEntity<int>
    {
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        [NotMapped]
        public string Status => StartDate > DateTime.Now ? "Upcoming" 
                                : EndDate > DateTime.Now ? "Active" 
                                : "Expired";

        public int MemberId { get; set; }
        public Member Member { get; set; }
        public int PlanId { get; set; }
        public Plan Plan { get; set; }
    }
}
