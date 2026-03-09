using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProblemSolvingGeneral150
{
    internal class RemoveDuplicatesfromSortedArray
    {
        public static void Test()
        {
            int[] arr = { 1, 1, 1, 1, 1, 6, 6, 6, 6, 7, 8 };
            int k = RemoveDuplicatesII(arr);
            for (int i = 0; i < k; i++)
            {
                Console.WriteLine(arr[i] + " ");
            }
        }
        public static int RemoveDuplicates(int[] nums)
        {
            int i = 0, j = 1;
            while (j < nums.Length)
            {
                if (nums[i] == nums[j])
                    j++;
                else
                {
                    i++;
                    nums[i] = nums[j];
                }
            }
            return i + 1;
        }
        public static int RemoveDuplicatesII(int[] nums)
        {
            if (nums.Length <= 2)
                return nums.Length;

            int i = 2;

            for (int j = 2; j < nums.Length; j++)
            {
                if (nums[j] != nums[i - 2])
                {
                    nums[i] = nums[j];
                    i++;
                }
            }
            return i;
        }
    }
}