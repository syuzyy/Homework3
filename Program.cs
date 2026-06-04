namespace Homework3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int[,] arr1 = {{ 1, 1, 1 },{ 1, 5, 5 },{ 1, 5, 5 }};

            int[,] arr2 = (int[,])arr1.Clone();

            void PrintArray(int[,] a)
            {
                for (int i = 0; i < a.GetLength(0); i++)
                {
                    for (int j = 0; j < a.GetLength(1); j++)
                        Console.Write(a[i, j] + " ");
                    Console.WriteLine();
                }
            }

            Console.WriteLine("Recursive");
            FloodFill.FloodFillRecursive(arr1, 1, 1, 9);
            PrintArray(arr1);
            Console.WriteLine("Iterative");
            FloodFill.FloodFillIterative(arr2, 1, 1, 9);
            PrintArray(arr2);
        }
    }
}
