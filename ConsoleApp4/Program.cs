using System;


namespace ConsoleApp4
{
    class Program
    {
        static void Main(string[] args)
        {
            int[] array = { 10, 7, 8, 9, 1, 5 };

            Console.WriteLine("Original array: ");
            PrintArray(array);

            QuickSort(array, 0, array.Length - 1);

            Console.WriteLine("Sorted array: ");
            PrintArray(array);

            Console.ReadKey();
        }
        static void QuickSort(int[] array, int low, int high)
        {
            if (low < high)
            {
                int index = Partition(array, low, high);
                QuickSort(array, low, index - 1);
                QuickSort(array, index + 1, high);
            }
        }
        static int Partition(int[] array, int low, int high)
        {
            int chosenNumber = array[high]; 
            int i = low - 1;

            for (int j = low; j <= high - 1; j++)
            {
                if (array[j] < chosenNumber)
                {
                    i++;
                    Swap(array, i, j);
                }
            }

            Swap(array, i + 1, high);
            return i + 1;
        }

        static void Swap(int[] array, int i, int j)
        {
            int temp = array[i];
            array[i] = array[j];
            array[j] = temp;
        }

        static void PrintArray(int[] array)
        {
            foreach (var value in array)
            {
                Console.Write(value + " ");
            }
            Console.WriteLine();
        }
    }
}
