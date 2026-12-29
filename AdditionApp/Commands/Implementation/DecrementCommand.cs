using AdditionApp.Models;

namespace AdditionApp.Commands.Implementation
{
    internal class DecrementCommand(AdditionCalculator calculator) : ICommand
    {
        public void Execute() => calculator.Decrement();

        public void Undo() => calculator.Increment();
    }
}
