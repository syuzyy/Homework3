using System;

namespace Homework3;
public class FloodFill
{
    public static void FloodFillRecursive(int[,] array, int x, int y, int v)
    {
        int n = array.GetLength(0);
        int m = array.GetLength(1);

        int originalValue = array[x, y];
        if (originalValue == v) return;

        Fill(array, x, y, originalValue, v, n, m);
    }

    private static void Fill(int[,] array, int x, int y, int original, int v, int n, int m)
    {
        if (x < 0 || x >= n || y < 0 || y >= m) return;
        if (array[x, y] != original) return;

        array[x, y] = v;

        Fill(array, x - 1, y, original, v, n, m);
        Fill(array, x + 1, y, original, v, n, m);
        Fill(array, x, y - 1, original, v, n, m);
        Fill(array, x, y + 1, original, v, n, m);
    }

    public static void FloodFillIterative(int[,] array, int x, int y, int v)
    {
        int n = array.GetLength(0);
        int m = array.GetLength(1);

        int originalValue = array[x, y];
        if (originalValue == v) return;

        int maxSize = n * m;
        int[] queueX = new int[maxSize];
        int[] queueY = new int[maxSize];
        int head = 0, tail = 0;

        queueX[tail] = x;
        queueY[tail] = y;
        tail++;
        array[x, y] = v;

        int[] dx = { -1, 1, 0, 0 };
        int[] dy = { 0, 0, -1, 1 };

        while (head < tail)
        {
            int cx = queueX[head];
            int cy = queueY[head];
            head++;

            for (int d = 0; d < 4; d++)
            {
                int nx = cx + dx[d];
                int ny = cy + dy[d];

                if (nx < 0 || nx >= n || ny < 0 || ny >= m) continue;
                if (array[nx, ny] != originalValue) continue;

                array[nx, ny] = v;
                queueX[tail] = nx;
                queueY[tail] = ny;
                tail++;
            }
        }
    }
}
