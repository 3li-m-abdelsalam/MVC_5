namespace MVC_Assignment.Entities
{
    public class Address
    {
        public int BuildingNumber { get; set; }
        public string Street { get; set; }
        public string City { get; set; }
        public override string ToString()
        {
            return $"{BuildingNumber} - {Street} - {City}";
        }
    }
}
