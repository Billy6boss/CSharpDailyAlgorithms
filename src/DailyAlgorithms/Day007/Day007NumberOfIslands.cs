namespace DailyAlgorithms;

public static class Day007NumberOfIslands
{
    public static int CountIslands(char[][] grid)
    {
        ArgumentNullException.ThrowIfNull(grid);
        if (grid.Length == 0)
        {
            return 0;
        }
        
        if (grid.Any(x => x == null || x.Any(item => (item != '0' && item != '1')))) 
        {
            throw new ArgumentException();
        }

        var lengthOfX = grid[0].Length;
        var lengthOfY = grid.Length;
        if (grid.Any(x => x.Length != lengthOfX))
        {
            throw new ArgumentException();
        }

        var islandsNumber = 0;
        var visited = new bool[lengthOfY, lengthOfX];
        var walkingQueue = new Queue<(int, int)>();

        for (var y = 0; y < lengthOfY; y++)
        {
            for (var x = 0; x < lengthOfX; x++)
            {
                if (grid[y][x] == '0') continue;
                if (visited[y, x] == false)
                {
                    islandsNumber++;
                    visited[y, x] = true;

                    TryMoveFrom(y, x, grid, visited, walkingQueue);
                    while (walkingQueue.Count > 0)
                    {
                        var (walkY, walkX) = walkingQueue.Dequeue();
                        TryMoveFrom(walkY, walkX, grid, visited, walkingQueue);
                    }
                }
            }
        }

        return islandsNumber;
    }

    private static void TryMoveFrom(int y, int x, char[][] grid, bool[,] visited, Queue<(int, int)> walkingQueue)
    {
        var lengthOfX = grid[0].Length;
        var lengthOfY = grid.Length;

        // go right
        if (x + 1 < lengthOfX && grid[y][x + 1] == '1' && visited[y, x + 1] == false)
        {
            visited[y, x + 1] = true;
            walkingQueue.Enqueue((y, x + 1));
        }

        if (y + 1 < lengthOfY && grid[y + 1][x] == '1' && visited[y + 1, x] == false)
        {
            visited[y + 1, x] = true;
            walkingQueue.Enqueue((y + 1, x));
        }

        if (x > 0 && grid[y][x - 1] == '1' && visited[y, x - 1] == false)
        {
            visited[y, x - 1] = true;
            walkingQueue.Enqueue((y, x - 1));
        }

        if (y > 0 && grid[y - 1][x] == '1' && visited[y - 1, x] == false)
        {
            visited[y - 1, x] = true;
            walkingQueue.Enqueue((y - 1, x));
        }
    }
}
