using System;

namespace VISUALASSIGNMENT
{
    class Question4
    {
        public void Run()
        {
            Console.Write("Enter a positive number n: ");
            int n = Convert.ToInt32(Console.ReadLine());

            int sum = 0;

            for (int i = 1; i <= n; i++)
            {
                sum += i;
            }

            Console.WriteLine("The sum of numbers from 1 to " + n + " is: " + sum);
        }
    }
}
