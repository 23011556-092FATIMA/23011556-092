using System;

namespace VISUALASSIGNMENT
{
    class Question7
    {
        public void Run()
        {
            Console.Write("Enter a number: ");
            int num = Convert.ToInt32(Console.ReadLine());

            int reversed = 0;

            while (num > 0)
            {
                int digit = num % 10;       // get last digit
                reversed = (reversed * 10) + digit;
                num = num / 10;            // remove last digit
            }

            Console.WriteLine("Reversed number: " + reversed);
        }
    }
}