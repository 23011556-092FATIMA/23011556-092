using System;

namespace VISUALASSIGNMENT
{
    class Program
    {
        static void Main(string[] args)
        {
            while (true)
            {
                Console.WriteLine("\n===== Assignment Menu =====");
                Console.WriteLine("1. Check Even/Odd");
                Console.WriteLine("2. Calculator (Switch Case)");
                Console.WriteLine("3. Grade Evaluation");
                Console.WriteLine("4. Sum of Natural Numbers");
                Console.WriteLine("5. Multiplication Table");
                Console.WriteLine("6. Factorial (While Loop)");
                Console.WriteLine("7. Reverse a Number");
                Console.WriteLine("8. Array - Find Max & Min");
                Console.WriteLine("9. Array - Count Even & Odd");
                Console.WriteLine("10. Array - Search Element");
                Console.WriteLine("0. Exit");
                Console.Write("Enter your choice: ");

                int choice = Convert.ToInt32(Console.ReadLine());
                Console.WriteLine();

                switch (choice)
                {
                    case 1: new Question1().Run(); break;
                    case 2: new Question2().Run(); break;
                    case 3: new Question3().Run(); break;
                    case 4: new Question4().Run(); break;
                    case 5: new Question5().Run(); break;
                    case 6: new Question6().Run(); break;
                    case 7: new Question7().Run(); break;
                    case 8: new Question8().Run(); break;
                    case 9: new Question9().Run(); break;
                    case 10: new Question10().Run(); break;
                    case 0:
                        Console.WriteLine("Exiting program...");
                        return;
                    default:
                        Console.WriteLine("Invalid choice, please try again.");
                        break;
                }

                Console.WriteLine("\nPress any key to return to menu...");
                Console.ReadKey();
                Console.Clear();
            }
        }
    }
}