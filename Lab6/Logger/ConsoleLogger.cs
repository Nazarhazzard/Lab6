namespace Lab6.Logger
{
    public class ConsoleLogger : Logger
    {
        public override void Log(string message)
        {
            Console.WriteLine($"[Console] {message}");
        }
    }
}