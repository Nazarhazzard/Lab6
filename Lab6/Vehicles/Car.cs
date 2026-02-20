using Lab6.Fuel;

namespace Lab6.Vehicles
{
    public class Car : Vehicle, IRefuelable
    {
        public Car(string brand, int speed) : base(brand, speed) { }

        public override void Move()
        {
            Console.WriteLine($"Car {brand} drives at {speed} km/h");
        }

        public void Refill()
        {
            Console.WriteLine($"Car {brand} is refueling gasoline");
        }
    }
}