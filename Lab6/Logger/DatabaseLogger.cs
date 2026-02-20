namespace Lab6.Logger
{
    public class DatabaseLogger : Logger
    {
        public override void Log(string message)
        {
            Console.WriteLine($"[Database] {message}");
        }
    }
}