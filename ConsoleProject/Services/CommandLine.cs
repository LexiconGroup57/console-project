namespace ConsoleProject;

public class CommandLine
{
    public static string GetCommand()
    {
        string commandEntry = Console.ReadLine();
        return commandEntry;
    }
    
    public static void PrintCommand(string command)
    {
        Console.WriteLine(command);
    }
}