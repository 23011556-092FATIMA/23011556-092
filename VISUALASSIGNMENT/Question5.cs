using System;

namespace VISUALASSIGNMENT
{
    class Question5
    {
        public void Run()
        {
            Console.Write("Enter a number to print its multiplication table: ");
            int num = Convert.ToInt32(Console.ReadLine());

            Console.WriteLine("Multiplication Table of " + num + ":");
            for (int i = 1; i <= 10; i++)
            {
                Console.WriteLine(num + " x " + i + " = " + (num * i));
            }
        }
    }
}