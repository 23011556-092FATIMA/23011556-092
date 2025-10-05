using System;

namespace VISUALASSIGNMENT
{
    class Question10
    {
        public void Run()
        {
            Console.Write("Enter size of array: ");
            int size = Convert.ToInt32(Console.ReadLine());

            int[] numbers = new int[size];

            Console.WriteLine("Enter " + size + " integers:");

            for (int i = 0; i < numbers.Length; i++)
            {
                Console.Write("Element " + (i + 1) + ": ");
                numbers[i] = Convert.ToInt32(Console.ReadLine());
            }

            Console.Write("Enter the number to search: ");
            int search = Convert.ToInt32(Console.ReadLine());

            bool found = false;

            for (int i = 0; i < numbers.Length; i++)
            {
                if (numbers[i] == search)
                {
                    Console.WriteLine("Number found at position " + (i + 1));
                    found = true;
                    break;   // stop after first match
                }
            }

            if (!found)
                Console.WriteLine("Number not found in the array.");
        }
    }
}