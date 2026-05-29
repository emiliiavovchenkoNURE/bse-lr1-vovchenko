using System;

class Program
{
    static void Main()
    {
        Console.WriteLine("Лабораторна робота 1");
        
        int[] numbers = { 1, 2, 3, 4, 5 };
        int sum = 0; 
        for (int i = 0; i < numbers.Length; i++)
        {
            sum += numbers[i];
        }
        Console.WriteLine("Сума елементів масиву: " + sum);
    }
}