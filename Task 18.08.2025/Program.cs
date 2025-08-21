using System;
using System.Globalization;
using System.Linq.Expressions;

namespace Task_18._08._2025
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //CustomList numbers = new CustomList(1, 2, 3, 4);
            ////numbers.Add(6);
            ////numbers.AddRange(6,7,8);
            //numbers.RemoveRange(2, 3);
            //for (int i = 0; i < numbers.Length; i++)
            //{
            //    Console.WriteLine(numbers[i]);
            //}
            ////Console.WriteLine(numbers.ToString());
            ////Console.WriteLine(numbers.Contains(5));
            ////numbers.Sum();
           CustomList<int> customList = new CustomList<int>();
            Console.WriteLine(customList.Capacity);
            customList.Add(1);
            customList.Add(2);
            Console.WriteLine(customList.Capacity);
            List<int> nums=new List<int> { 4,5,6,7};
            nums.Add(3);
            Console.WriteLine(nums.Capacity);
            Console.WriteLine(nums.Count);
            Console.WriteLine(nums.Contains(1));
            nums.AddRange(new int[] { 8, 9 });
            for (int i = 0; i < nums.Count; i++)
            {
                Console.WriteLine(nums[i]);
            }
            //nums.RemoveRange(3, 4, 5);
        }
    }
}
