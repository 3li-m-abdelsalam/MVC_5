using MVC_Assignment.Entities.Enums;

namespace MVC_Assignment.Entities
{
    public class GymUser : BaseEntity<int>
    {
        public string Name { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        public DateTime DateOfBirth { get; set; }
        public Gender Gender { get; set; }
        public Address Address { get; set; }
        public string Photo { get; internal set; }
    }
}
