using System;

class Program
{
    static void Main()
    {
        Console.WriteLine("input numbers using space");
        string[] input = Console.ReadLine().Split();

        int sumPositive = 0;
        int countPositive = 0;
        
        for (int i = 0; i < input.Length; i++)
        {
            int number = int.Parse(input[i]);

            if (number > 0)
            {
                sumPositive += number;
                countPositive++;
            }
        }

        if (countPositive > 0)
        {
            double average = (double)sumPositive / countPositive;
            Console.WriteLine("average mean of positive numbers: " + average);
        }
        else
        {
            Console.WriteLine("there are no positive numbers in the sequence.");
        }
    }
}
