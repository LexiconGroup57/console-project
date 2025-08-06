// See https://aka.ms/new-console-template for more information

using ConsoleProject;

string userEntry = CommandLine.GetCommand();
string actionCode = Interpreter.InterpretCommand(userEntry);
string userMessage = ActionCaller.CallAction(actionCode);
CommandLine.PrintCommand(userMessage);


