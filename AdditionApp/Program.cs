using AdditionApp.Commands;
using AdditionApp.Commands.Implementation;
using AdditionApp.Models;

if (args.Length < 1 || !int.TryParse(args[0], out int initialValue))
{
    Console.WriteLine("Please provide a valid integer initial value.");
    return;
}

var calc = new AdditionCalculator(initialValue);
var commandExecutor = new CommandExecutor();

var commandMap = new Dictionary<string, Action<AdditionCalculator>>()
{
    { "increment", (calc) =>  commandExecutor.ExecuteCommand( new IncrementCommand(calc)) },
    { "decrement", (calc) =>  commandExecutor.ExecuteCommand( new DecrementCommand(calc)) },
    { "double", (calc) =>  commandExecutor.ExecuteCommand( new DoubleCommand(calc)) },
    { "randadd", (calc) =>  commandExecutor.ExecuteCommand( new RandAddCommand(calc)) },
    { "undo", (calc) =>  commandExecutor.UndoCommand() }
};

var validCommands = new HashSet<string>(commandMap.Keys);

Console.WriteLine("Enter commands (increment, decrement, double, randadd). Commands are not case sensitive. Keep commands on a single line. If using multiple commands, separate them with commas.\n");

while (true)
{
    Console.Write("Commands: ");

    string? commands = Console.ReadLine();
    var commandList = string.IsNullOrWhiteSpace(commands) ?
        new List<string>() :
        commands.Split(',').Select(cmd => cmd.Trim().ToLower()).Where(cmd => !string.IsNullOrWhiteSpace(cmd)).ToList();

    if (string.IsNullOrWhiteSpace(commands) || !commandList.Any())
    {
        Console.WriteLine("No commands entered. Please enter valid commands.\n");
        continue;
    }

    if (commandList.Any(cmd => !validCommands.Contains(cmd)))
    {
        Console.WriteLine("Invalid command(s) entered. Please enter valid commands.\n");
        continue;
    }
    ;

    foreach (var command in commandList)
    {
        commandMap[command](calc);
        Console.WriteLine($"Command '{command}' executed. Current value: {calc.CalculationValue}");
    }

    Console.WriteLine();
}