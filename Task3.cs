using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Week6
{
    internal class NumberProcessor
    {
        public static void ProcessNumbers(int[] numbers, Func<int, bool> condition)
        {
            Console.Write("Matches: ");
            foreach (int num in numbers)
            {
                // Check if the number meets the condition
                if (condition(num) == true)
                {
                    Console.Write(num + " ");
                }
            }
            Console.WriteLine(); // New line
        }
    }
}
