using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace Task_18._08._2025
{
    internal class ListInt
    {
        private int[] arr;
        public int this[int index]
        {
            get { if (arr.Length > index) return arr[index]; return arr[arr.Length - 1]; }
            set { arr[index] = value; }
        }
        
        public int Length { get { return arr.Length; } }

        public ListInt()
        {
            arr = new int[0];
        }
        public ListInt(int length)
        {
            arr = new int[length];
        }
        public ListInt(params int[] nums)
        {
            arr = nums;
        }
        public void Add(int value)
        {
            Array.Resize(ref arr, arr.Length + 1);
            arr[arr.Length - 1] = value;
        }
        public void AddRange(params int[] nums)
        {
            int exlength = arr.Length;
            Array.Resize(ref arr, arr.Length + nums.Length);
            for (int i = 0; i < nums.Length; i++)
            {
                arr[exlength + i] = nums[i];
            }
        }
        public bool Contains(int num)
        {
            for (int i = 0; i < arr.Length; i++)
            {
                if (arr[i] == num) return true;
            }
            return false;
        }
        public void Sum()
        {
            int sum = 0;
            for (int i = 0; i < arr.Length; i++) { sum += arr[i]; }
            Console.WriteLine(sum);
        }
        public void Remove(int num)
        {
            int index = Array.IndexOf(arr, num);
            if (index == -1)
            {
                Console.WriteLine("Num not founded"); return;
            }  
            else
            {
                int[] newArr = new int[arr.Length - 1];
                for (int i = 0, j = 0; i < arr.Length; i++)
                {
                    if (i == index) continue;
                    newArr[j++] = arr[i];
                }
                arr = newArr;
            }
        }
        public void RemoveRange(params int[] nums)
        {
            int a = 0;
            for (int i = 0; i < nums.Length; i++)
            {
                a=nums[i];
                int index = Array.IndexOf(arr, a);
                if (index == -1) { Console.WriteLine("Nums not founded"); }
                else
                {
                    int[] newArr = new int[arr.Length - 1];
                    int j = 0;
                    for (int c = 0; c < arr.Length; c++)
                    {
                        if (c == index) continue;
                        newArr[j++] = arr[c];

                    }
                    arr = newArr;
                }
            }
            //FOREACH 
            //foreach (var n in nums)
            //{
            //    int index = Array.IndexOf(arr, n);
            //    if (index == -1)
            //    {
            //        Console.WriteLine($"{n} not found");
            //        continue;
            //    }
            //    int[] newArr = new int[arr.Length - 1];
            //    int j = 0;
            //    for (int i = 0; i < arr.Length; i++)
            //    {
            //        if (i == index) continue; 
            //        newArr[j++] = arr[i];
            //    }
            //    arr = newArr;
            //}
        }
        public override string ToString()
        {
            return string.Join(", ", arr);
            
        }

    }
}
