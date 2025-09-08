/*
 The algorithm I implemented for the simulation of a robot moving on a 5x5 grid based on user commands.
INPUT: 3(y),4(x)
PLACE IF NORTHWEST: 3,2
PLACE IF SOUTHWEST: 1,2

INPUT: 5(y),5(x)
PLACE IF NORTHWEST: 4,4
PLACE IF SOUTHWEST: 0,4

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
    static int[,] grid = new int[5, 5];
    static bool isPlaced = false;
    static int currentX = 0;
    static int currentY = 0;

    static void Main()
    {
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
                    HandleCommand(command);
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

    static void HandleCommand(string command)
    {
        string[] parts = command.Split(' ', StringSplitOptions.RemoveEmptyEntries);
        string mainCommand = parts[0];
        int gridHeight = grid.GetLength(0);

        switch (mainCommand)
        {
            case "PLACE":
                HandlePlaceRobot(parts, command, gridHeight);
                break;
            case "MOVE":
                HandleMove(gridHeight);
                break;
            case "LEFT":
                HandleLeft();
                break;
            case "RIGHT":
                HandleRight();
                break;
            case "REPORT":
                HandleReport(gridHeight);
                break;
            default:
                Console.WriteLine("Invalid command or robot not placed.");
                break;
        }
    }

    static void HandlePlaceRobot(string[] parts, string command, int gridHeight)
    {
        if (command.StartsWith("PLACE") && command[5] == ' ' && parts.Length > 1)
        {
            string[] args = parts[1].Split(',');
            if (args.Length == 3)
            {
                if (int.TryParse(args[0], out int row) && int.TryParse(args[1], out int column))
                {
                    int gridX = row - 1;
                    int gridY = gridHeight - column;
                    string direction = args[2];
                    int value = DirectionToValue(direction);
                    grid[gridY, gridX] = value;
                    currentX = gridX;
                    currentY = gridY;
                    isPlaced = true;
                }
                else
                {
                    Console.WriteLine("Invalid coordinates in PLACE command.");
                }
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
    }

    static int DirectionToValue(string direction)
    {
        return direction switch
        {
            "NORTH" => 1,
            "WEST" => 2,
            "EAST" => 3,
            "SOUTH" => 4,
            _ => throw new ArgumentException("Invalid direction. Must be NORTH, WEST, EAST, or SOUTH.")
        };
    }

    static void HandleMove(int gridHeight)
    {
        if (isPlaced)
        {
            var currentDirection = grid[currentY, currentX];
            if (currentDirection != 0)
            {
                int newX = currentX;
                int newY = currentY;
                switch (currentDirection)
                {
                    case 1: newY -= 1; break;
                    case 2: newX -= 1; break;
                    case 3: newX += 1; break;
                    case 4: newY += 1; break;
                }
                if (newX >= 0 && newX < 5 && newY >= 0 && newY < 5)
                {
                    grid[newY, newX] = currentDirection;
                    grid[currentY, currentX] = 0;
                    currentX = newX;
                    currentY = newY;
                }
                else
                {
                    Console.WriteLine("Robot cannot move out of bounds.");
                }
            }
        }
        else
        {
            Console.WriteLine("Invalid command or robot not placed.");
        }
    }

    static void HandleLeft()
    {
        if (isPlaced)
        {
            var currentDirection = grid[currentY, currentX];
            if (currentDirection != 0)
            {
                int newDirection = currentDirection switch
                {
                    1 => 2, // NORTH to WEST
                    2 => 4, // WEST to SOUTH
                    3 => 1, // EAST to NORTH
                    4 => 3, // SOUTH to EAST
                    _ => currentDirection
                };
                grid[currentY, currentX] = newDirection;
            }
        }
        else
        {
            Console.WriteLine("Invalid command or robot not placed.");
        }
    }

    static void HandleRight()
    {
        if (isPlaced)
        {
            var currentDirection = grid[currentY, currentX];
            if (currentDirection != 0)
            {
                int newDirection = currentDirection switch
                {
                    1 => 3, // NORTH to EAST
                    2 => 1, // WEST to NORTH
                    3 => 4, // EAST to SOUTH
                    4 => 2, // SOUTH to WEST
                    _ => currentDirection
                };
                grid[currentY, currentX] = newDirection;
            }
        }
        else
        {
            Console.WriteLine("Invalid command or robot not placed.");
        }
    }

    static void HandleReport(int gridHeight)
    {
        if (isPlaced)
        {
            var currentDirection = grid[currentY, currentX];
            string directionStr = currentDirection == 1 ? "NORTH" :
                                  currentDirection == 2 ? "WEST" :
                                  currentDirection == 3 ? "EAST" :
                                  currentDirection == 4 ? "SOUTH" : "UNKNOWN";
            for (int x = 0; x < 5; x++)
            {
                for (int y = 0; y < 5; y++)
                {
                    Console.Write(grid[x, y] + " ");
                }
                Console.WriteLine();
            }
            Console.WriteLine($"CURRENT POSITION: {currentX + 1},{gridHeight - currentY},{directionStr}");
        }
        else
        {
            Console.WriteLine("Invalid command or robot not placed.");
        }
    }
}