using Lab6.Vehicles;
using Lab6.Fuel;
using Lab6.Logger;

Vehicle[] vehicles =
{
    new Car("Toyota", 120),
    new Bicycle("Giant", 25),
    new Airplane("Boeing", 900)
};

Logger consoleLogger = new ConsoleLogger();
Logger fileLogger = new FileLogger();
Logger databaseLogger = new DatabaseLogger();

foreach (Vehicle v in vehicles)
{
    v.Move();

    if (v is IRefuelable refuelable)
    {
        refuelable.Refill();
        consoleLogger.Log($"Refueled {v.GetType().Name}");
        fileLogger.Log($"Refueled {v.GetType().Name}");
        databaseLogger.Log($"Refueled {v.GetType().Name}");
    }
}
