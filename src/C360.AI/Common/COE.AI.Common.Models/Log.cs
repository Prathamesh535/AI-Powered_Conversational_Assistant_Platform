namespace COE.AI.Common.Models
{
    public class Log
    {
        public Log(string name, string message)
        {
            this.Name = name;
            this.Message = message;
        }

        public LogLevel LogLevel { get; set; }

        public string Name { get; set; }

        public string Message { get; set; }
    }
}
