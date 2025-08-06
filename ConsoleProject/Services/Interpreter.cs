namespace ConsoleProject;

public class Interpreter
{
    public static string InterpretCommand(string command)
    {
        if (command == "History ShowAll") return "1";
        else if (command == "Project New") return "2";
        else if (command == "Project Delete") return "3";
        else return "Invalid command";
    }
    
    private static string InterpreterHelper(string command)
    {
        return "Interpret";
    }
}