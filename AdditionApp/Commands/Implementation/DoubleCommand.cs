using AdditionApp.Models;

namespace AdditionApp.Commands.Implementation
{
    internal class DoubleCommand(AdditionCalculator calculator) : ICommand
    {
        public void Execute() => calculator.DoubleValue();

        public void Undo() => calculator.HalveValue();
    }
}
