namespace MVC_Assignment.Entities
{
    public class Plan : BaseEntity<int>
    {
        public string Name { get; set; }
        public string Description { get; set; }
        public int DurationDays { get; set; }
        public Decimal Price { get; set; }
        public bool IsActive { get; set; }

        public ICollection<Membership> Memberships { get; set; }
    }
}
