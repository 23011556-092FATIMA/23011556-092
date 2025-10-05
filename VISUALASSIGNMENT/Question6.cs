using System;

namespace VISUALASSIGNMENT
{
    class Question6
    {
        public void Run()
        {
            Console.Write("Enter a non-negative number: ");
            int n = Convert.ToInt32(Console.ReadLine());

            if (n < 0)
            {
                Console.WriteLine("Factorial is not defined for negative numbers.");
                return;
            }

            long factorial = 1;
            int i = 1;

            while (i <= n)
            {
                factorial *= i;
                i++;
            }

            Console.WriteLine("Factorial of " + n + " is: " + factorial);
        }
    }
}