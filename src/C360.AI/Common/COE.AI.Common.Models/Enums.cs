namespace COE.AI.Common.Models
{
    public enum LogLevel
    {
        Verbose = 0,
        Information = 1,
        Warning = 2,
        Error = 3,
        Critical = 4
    }

    public enum Role
    {
        User,
        Bot,
        Agent,
    }

    public enum CardEntityType
    {
        Predefined,
        Dynamic,
    }
}
