namespace Lab6.Vehicles
{
    public class Bicycle : Vehicle
    {
        public Bicycle(string brand, int speed) : base(brand, speed) { }

        public override void Move()
        {
            Console.WriteLine($"Bicycle {brand} pedals at {speed} km/h");
        }
    }
}