using ConsoleProject.Actions;

namespace ConsoleProject;

public class ActionCaller
{
    public static string CallAction(string action)
    {
        switch (action)
        {
            case "1" :
                History.ShowHistory();
                return "History shown";
                break;
            case "2" :
                Project.CreateNewProject();
                return "Project created";
                break;
            case "3" :
                Project.DeleteProject();
                return "Project deleted";
                break;
            default:
                return action;
        }
    }
}