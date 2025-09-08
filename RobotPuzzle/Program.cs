/*
 The algorithm I implemented for the simulation of a robot moving on a 5x5 grid based on user commands.
INPUT: 3(y),4(x)
PLACE IF STARTING POINT IS NORTHWEST: 3,2
PLACE IF STARTING POINT IS SOUTHWEST: 1,2

INPUT: 5(y),5(x)
PLACE IF STARTING POINT IS NORTHWEST: 4,4
PLACE IF STARTING POINT IS SOUTHWEST: 0,4

g = y_count
y_count = 5
datagrid for northwest (y-1,x-1)
datagrid for southwest (y-1,g-x)

  y
x 0,0	0,1	0,2	0,3	0,4
  1,0	1,1	1,2	1,3	1,4
  2,0	2,1	2,2	2,3	2,4
  3,0	3,1	3,2	3,3	3,4
  4,0	4,1	4,2	4,3	4,4


If moving north, decrease y by 1
If moving south, increase y by 1
If moving east, increase x by 1
If moving west, decrease x by 1
 */

using System;

class Program
{
    static void Main()
    {
        var robot = new RobotSimulator(5, 5);
        Console.WriteLine("=============Robot Puzzle================");
        Console.WriteLine("Legends For report display:");
        Console.WriteLine("North = 1, West = 2, East = 3, South = 4");
        while (true)
        {
            try
            {
                Console.Write("Command: ");
                string command = Console.ReadLine();

                if (command != null && command.Trim() == "CLOSE")
                    break;

                if (command != null && command == command.ToUpper())
                {
                    string[] parts = command.Split(' ', StringSplitOptions.RemoveEmptyEntries);
                    string mainCommand = parts[0];

                    switch (mainCommand)
                    {
                        case "PLACE":
                            if (command.StartsWith("PLACE") && command[5] == ' ' && parts.Length > 1)
                            {
                                string[] args = parts[1].Split(',');
                                if (args.Length == 3 &&
                                    int.TryParse(args[0], out int row) &&
                                    int.TryParse(args[1], out int column))
                                {
                                    robot.Place(row, column, args[2]);
                                }
                                else
                                {
                                    Console.WriteLine("Invalid PLACE command format.");
                                }
                            }
                            else
                            {
                                Console.WriteLine("PLACE command must have exactly one space after PLACE and no extra spaces.");
                            }
                            break;

                        case "MOVE":
                            robot.Move();
                            break;

                        case "LEFT":
                            robot.Left();
                            break;

                        case "RIGHT":
                            robot.Right();
                            break;

                        case "REPORT":
                            try
                            {
                                var state = robot.Report();
                                Console.WriteLine($"CURRENT POSITION: {state.x},{state.y},{state.direction}");
                                int[,] grid = robot.GetGrid();
                                int gridHeight = grid.GetLength(0);
                                int gridWidth = grid.GetLength(1);
                                for (int y = 0; y < gridHeight; y++)
                                {
                                    for (int x = 0; x < gridWidth; x++)
                                    {
                                        Console.Write(grid[y, x] + " ");
                                    }
                                    Console.WriteLine();
                                }
                            }
                            catch (Exception ex)
                            {
                                Console.WriteLine(ex.Message);
                            }
                            break;

                        default:
                            Console.WriteLine("Invalid command or robot not placed.");
                            break;
                    }
                }
                else
                {
                    Console.WriteLine("Commands must be in uppercase.");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"An error occurred: {ex.Message}");
            }
        }
    }
}