using System;

namespace ProblemSolvingGeneral150
{
    public class PalindromeCheck
    {
        public static void Test()
        {
            int number = 98889;

            if (isPalindrome(number))
                Console.WriteLine($"{number} is a palindrome.");
            else
                Console.WriteLine($"{number} is not a palindrome.");
        }
        public static bool isPalindrome(int number)
        {
            int originalNumber = number;
            int reversedNumber = 0;

            while (number != 0)
            {
                int remainder = number % 10;
                reversedNumber = reversedNumber * 10 + remainder;
                number /= 10;
            }
            return originalNumber == reversedNumber;
        }
    }
}