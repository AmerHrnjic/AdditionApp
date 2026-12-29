namespace AdditionApp.Commands
{
    internal class CommandExecutor()
    {
        private Stack<ICommand> commandHist = new Stack<ICommand>();

        public void ExecuteCommand(ICommand command)
        {
            command.Execute();
            commandHist.Push(command);
        }

        public void UndoCommand()
        {
            if (commandHist.TryPop(out ICommand? command))
            {
                command!.Undo();
            }
            else
            {
                Console.WriteLine("No commands to undo.");
            }
        }
    }
}
