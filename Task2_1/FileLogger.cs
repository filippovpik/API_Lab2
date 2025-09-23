namespace Task2_1
{
    internal class FileLogger:ILogger
    {
        private const string FileName = "log.txt";

        public void Log(string message)
        { 
        File.AppendAllText(FileName, message);
        }
    }
}
