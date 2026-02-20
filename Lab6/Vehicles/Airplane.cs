using Lab6.Fuel;

namespace Lab6.Vehicles
{
    public class Airplane : Vehicle, IRefuelable
    {
        public Airplane(string brand, int speed) : base(brand, speed) { }

        public override void Move()
        {
            Console.WriteLine($"Airplane {brand} flies at {speed} km/h");
        }

        public void Refill()
        {
            Console.WriteLine($"Airplane {brand} refuels jet fuel");
        }
    }
}