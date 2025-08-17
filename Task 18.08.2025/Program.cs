using System;
using System.Linq.Expressions;

namespace Task_18._08._2025
{
    internal class Program
    {
        static void Main(string[] args)
        {
            ListInt numbers = new ListInt(1, 2, 3, 4);
            //numbers.Add(6);
            //numbers.AddRange(6,7,8);
            numbers.RemoveRange(2, 3);
            for (int i = 0; i < numbers.Length; i++)
            {
                Console.WriteLine(numbers[i]);
            }
            //Console.WriteLine(numbers.ToString());
            //Console.WriteLine(numbers.Contains(5));
            //numbers.Sum();
        }
    }
}
