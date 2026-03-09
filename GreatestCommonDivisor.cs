using System;

namespace ProblemSolvingGeneral150
{
    public class GreatestCommonDivisor
    {
        public static void Test()
        {
            int result = gcd(30, 15);
            Console.WriteLine(result);
        }
        public static int gcd(int firstNumber, int secondNumber)
        {
            while (secondNumber != 0)
            {
                int remainder = firstNumber % secondNumber;
                firstNumber = secondNumber;
                secondNumber = remainder;
            }

            return firstNumber;
        }
    }
}