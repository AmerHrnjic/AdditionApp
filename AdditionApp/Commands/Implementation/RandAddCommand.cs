using AdditionApp.Models;

namespace AdditionApp.Commands.Implementation
{
    internal class RandAddCommand(AdditionCalculator calculator) : ICommand
    {
        public void Execute() => calculator.RandAdd();

        public void Undo() => calculator.UndoRandAdd();
    }
}
