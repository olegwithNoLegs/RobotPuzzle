using System;

public class RobotSimulator
{
    private readonly int[,] grid;
    private readonly int gridWidth;
    private readonly int gridHeight;
    private int currentX;
    private int currentY;
    private int currentDirection; // 1=NORTH, 2=WEST, 3=EAST, 4=SOUTH
    private bool isPlaced;

    public RobotSimulator(int width, int height)
    {
        gridWidth = width;
        gridHeight = height;
        grid = new int[height, width];
        isPlaced = false;
    }

    public void Place(int row, int column, string direction)
    {
        int gridX = row - 1;
        int gridY = gridHeight - column;
        int value = DirectionToValue(direction);
        if (gridX < 0 || gridX >= gridWidth || gridY < 0 || gridY >= gridHeight)
            throw new ArgumentException("Coordinates out of bounds.");
        grid[gridY, gridX] = value;
        currentX = gridX;
        currentY = gridY;
        currentDirection = value;
        isPlaced = true;
    }

    public void Move()
    {
        if (!isPlaced) return;
        int newX = currentX;
        int newY = currentY;
        switch (currentDirection)
        {
            case 1: newY -= 1; break; // NORTH
            case 2: newX -= 1; break; // WEST
            case 3: newX += 1; break; // EAST
            case 4: newY += 1; break; // SOUTH
        }
        if (newX >= 0 && newX < gridWidth && newY >= 0 && newY < gridHeight)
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

    public void Left()
    {
        if (!isPlaced) return;
        currentDirection = currentDirection switch
        {
            1 => 2, // NORTH to WEST
            2 => 4, // WEST to SOUTH
            3 => 1, // EAST to NORTH
            4 => 3, // SOUTH to EAST
            _ => currentDirection
        };
        grid[currentY, currentX] = currentDirection;
    }

    public void Right()
    {
        if (!isPlaced) return;
        currentDirection = currentDirection switch
        {
            1 => 3, // NORTH to EAST
            2 => 1, // WEST to NORTH
            3 => 4, // EAST to SOUTH
            4 => 2, // SOUTH to WEST
            _ => currentDirection
        };
        grid[currentY, currentX] = currentDirection;
    }

    public (int x, int y, string direction) Report()
    {
        if (!isPlaced) throw new InvalidOperationException("Robot not placed.");
        string dirStr = currentDirection == 1 ? "NORTH" :
                        currentDirection == 2 ? "WEST" :
                        currentDirection == 3 ? "EAST" :
                        currentDirection == 4 ? "SOUTH" : "UNKNOWN";
        return (currentX + 1, gridHeight - currentY, dirStr);
    }

    private int DirectionToValue(string direction)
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

    public int[,] GetGrid()
    {
        return grid;
    }
}