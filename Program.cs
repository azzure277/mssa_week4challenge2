using System;
using System.Collections.Generic;

namespace mssa_week4challenge2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine(CheckDivisibility(15, 30)); // 450
            Console.WriteLine(CheckDivisibility(2, 90));  // 180
            Console.WriteLine(CheckDivisibility(7, 12));  // 19
        }

        static int CheckDivisibility(int a, int b)
        {
            if ((a % 2 == 0 || a % 3 == 0) && (b % 2 == 0 || b % 3 == 0))
                return a * b;
            else
                return a + b;
        }
    }
}
