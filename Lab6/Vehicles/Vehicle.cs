namespace Lab6.Vehicles
{
    public abstract class Vehicle
    {
        protected string brand;
        protected int speed;

        protected Vehicle(string brand, int speed)
        {
            this.brand = brand;
            this.speed = speed;
        }

        public abstract void Move();
    }
}