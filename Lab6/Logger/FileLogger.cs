using System.IO;

namespace Lab6.Logger
{
    public class FileLogger : Logger
    {
        private const string FileName = "log.txt";

        public override void Log(string message)
        {
            File.AppendAllText(FileName, message + Environment.NewLine);
        }
    }
}