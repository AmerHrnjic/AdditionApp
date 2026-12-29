using AdditionApp.Models;

namespace AdditionApp.Commands.Implementation
{
    internal class IncrementCommand(AdditionCalculator calculator) : ICommand
    {
        public void Execute() => calculator.Increment();

        public void Undo() => calculator.Decrement();
    }
}
