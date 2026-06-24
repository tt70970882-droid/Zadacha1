using System;

class Program
{

    static bool IsPerfect(int n)
    {
        int sum = 0;


        for (int i = 1; i < n; i++)
        {
            if (n % i == 0)
            {
                sum += i;
            }
        }

        return sum == n;
    }

    static void Main()
    {
        Console.Write("Въведете число: ");
        int number = int.Parse(Console.ReadLine());

        if (IsPerfect(number))
        {
            Console.WriteLine("PERFECT number!");
        }
        else
        {
            Console.WriteLine("Not a perfect number!");
        }
    } 
} 
    