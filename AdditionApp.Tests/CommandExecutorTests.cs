using AdditionApp.Commands;
using AdditionApp.Commands.Implementation;
using AdditionApp.Models;

namespace AdditionApp.Tests
{
    public class CommandExecutorTests
    {
        [Fact]
        public void CommandExecutorTests_WhenExecutingIncrementCommand_ShouldIncrementValue()
        {
            //Arrange
            var initialValue = 1;
            var calc = new AdditionCalculator(initialValue);
            var commandExecutor = new CommandExecutor();

            //Act
            commandExecutor.ExecuteCommand(new IncrementCommand(calc));

            //Assert
            Assert.Equal(initialValue + 1, calc.CalculationValue);
        }

        [Fact]
        public void CommandExecutorTests_WhenExecutingDecrementCommand_ShouldDecrementValue()
        {
            //Arrange
            var initialValue = 1;
            var calc = new AdditionCalculator(initialValue);
            var commandExecutor = new CommandExecutor();

            //Act
            commandExecutor.ExecuteCommand(new DecrementCommand(calc));

            //Assert
            Assert.Equal(initialValue - 1, calc.CalculationValue);
        }

        [Fact]
        public void CommandExecutorTests_WhenExecutingDoubleCommand_ShouldDoubleValue()
        {
            //Arrange
            var initialValue = 1;
            var calc = new AdditionCalculator(initialValue);
            var commandExecutor = new CommandExecutor();

            //Act
            commandExecutor.ExecuteCommand(new DoubleCommand(calc));

            //Assert
            Assert.Equal(initialValue * 2, calc.CalculationValue);
        }

        [Fact]
        public void CommandExecutorTests_WhenExecutingRandAddCommand_ShouldAddNumberFrom1To100ToValue()
        {
            //Arrange
            var initialValue = 1;
            var calc = new AdditionCalculator(initialValue);
            var commandExecutor = new CommandExecutor();

            //Act
            commandExecutor.ExecuteCommand(new RandAddCommand(calc));

            //Assert
            Assert.InRange(calc.CalculationValue, 2, 101);
        }

        [Fact]
        public void CommandExecutorTests_WhenExecutingUndo_ShouldUndoLastCommand()
        {
            //Arrange
            var initialValue = 1;
            var calc = new AdditionCalculator(initialValue);
            var commandExecutor = new CommandExecutor();

            //Act
            commandExecutor.ExecuteCommand(new IncrementCommand(calc));
            commandExecutor.UndoCommand();

            //Assert
            Assert.Equal(initialValue, calc.CalculationValue);
        }

        [Fact]
        public void CommandExecutorTests_WhenExecutingMultiplesUndo_ShouldCheckUndoStackAndLogIfEmpty()
        {
            //Arrange
            var initialValue = 1;
            var calc = new AdditionCalculator(initialValue);
            var commandExecutor = new CommandExecutor();

            var originalConsoleOut = Console.Out;
            using var writer = new StringWriter();
            Console.SetOut(writer);

            //Act
            commandExecutor.ExecuteCommand(new IncrementCommand(calc));
            commandExecutor.UndoCommand();
            commandExecutor.UndoCommand();

            //Assert
            Assert.Equal(initialValue, calc.CalculationValue);
            Assert.Contains("No commands to undo.", writer.ToString());

            Console.SetOut(originalConsoleOut);
        }
    }
}
