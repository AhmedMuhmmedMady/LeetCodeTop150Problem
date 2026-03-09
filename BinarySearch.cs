using System;

namespace ProblemSolvingGeneral150
{
    public class BinarySearch
    {

        public static void RunDemo()
        {
            int[] numbers = { 1, 2, 3, 4, 5, 6, 7, 8, 9 };
            int target = 9;

            int index = Search(numbers, target);
            Console.WriteLine($"Index of {target}: {index}");
        }
        public static int Search(int[] array, int target)
        {
            int left = 0;
            int right = array.Length - 1;

            while (left <= right)
            {
                int mid = left + (right - left) / 2;

                if (array[mid] == target)
                    return mid;
                else if (target > array[mid])
                    left = mid + 1;
                else
                    right = mid - 1;
            }

            return -1;
        }
    }
}