using System;

namespace ProblemSolvingGeneral150
{
    public class RemoveElement
    {
        public static void Test()
        {
            int[] numbers = { 3, 2, 2, 3, 7, 7, 3, 5, 4 };
            int valueToRemove = 3;

            int newLength = Remove(numbers, valueToRemove);

            Console.WriteLine("Array after removal:");
            for (int i = 0; i < newLength; i++)
            {
                Console.Write(numbers[i] + " ");
            }
            Console.WriteLine();
        }
        public static int Remove(int[] array, int value)
        {
            int i = 0;
            int pointer = array.Length - 1;

            while (i <= pointer)
            {
                if (array[i] == value)
                {
                    array[i] = array[pointer];
                    pointer--;
                }
                else
                    i++;
            }
            return pointer + 1;
        }
    }
}