using MVC_Assignment.Entities.Enums;

namespace MVC_Assignment.Entities
{
    public class Trainer : GymUser
    {
        public DateTime HireDate { get; set; }
        public Specialisty Specialisty { get; set; }

        public ICollection<Session> Sessoins { get; set; }
    }
}
