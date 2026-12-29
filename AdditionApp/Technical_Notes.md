# Technical notes
This document contains notes for the AdditionApp project.

## Assumptions
- Adding a random number does not define the range of the random number. I will assume that the random number is between 1 and 100.
- The task states that program accepts one command line argument. I will assume that it is passed when calling dotnet run. For example, `dotnet run -- 1` will set initial value to 1.
- The task does not state weather input is a single command or multiple commands. I will assume that it can be either a single command or multiple commands separated by commas. For example, `increment,decrement,double` will execute the three commands in sequence.
- The task does does not require and exit command. I will assume that the program will exit when the user presses Ctrl+C or closes the console window.
- The task does not require any specific output format. I will format the output as I see fit.

## Decisions
- I will use Command behavioral design pattern to encapsulate the commands as objects. This allows for easy addition of new commands in the future and also respects the tehcnical requirement of the ticket where each command has its own class.
- I will use a dictionary to map commands to their corresponding actions. This allows for easy addition of new commands in the future.
- I will use a HashSet to store valid commands for quick lookup.
- I will encapsulate the logic for executing commands in a separate class, CommandExecutor. This has dual purpose of keeping the Program.cs file clean and sepearating handling commands in a seperate class.
- I will create unit tests for the CommandExecutor class to ensure that commands are executed correctly and that the AdditionCalculator is updated as expected. Tests will also test the Undo action and ensure it writes to console when there is no command to undo.