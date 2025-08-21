using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace Task_18._08._2025
{
    internal class CustomList<T>
    {
        private T[] arr;
        public T this[int index]
        {
            get { if (arr.Length > index) return arr[index]; return arr[arr.Length - 1]; }
            set { arr[index] = value; }
        }
        
        private int Length { get { return arr.Length; } }
        public int Capacity { get; set; } = 0;
        public int Count { get;set; }  = 0;

        public CustomList()
        {
            arr = new T[0];
        }
        public CustomList(int length)
        {
            arr = new T[length];
            Count = length;
        }
        public CustomList(params T[] nums)
        {
            arr = nums;
            Count = nums.Length;
        }
        public void Add(T value)
        {
            if (Capacity == 0)
            {
                Capacity = 4;
                Array.Resize(ref arr, Capacity);
            }
            if (Capacity == Count)
            {
                Array.Resize(ref arr, arr.Length + 1);
                Capacity += 2;
            }
            arr[Count] = value;
            Count++;
        }
        public void AddRange(params T[] nums)
        {
            int newCount = Count + nums.Length;

            if (newCount > Capacity)
            {
                Capacity = newCount;
                Array.Resize(ref arr, Capacity);
            }

            for (int i = 0; i < nums.Length; i++)
            {
                arr[Count++] = nums[i];
            }
        }
        public bool Contains(T num)
        {
            for (int i = 0; i < arr.Length; i++)
            {
                if (arr[i].ToString() == num.ToString()) return true;
            }
            return false;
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
                T[] newArr = new T[arr.Length - 1];
                for (int i = 0, j = 0; i < arr.Length; i++)
                {
                    if (i == index) continue;
                    newArr[j++] = arr[i];
                }
                arr = newArr;
                Count--;
            }
        }
        //public void RemoveRange(params T[] nums)
        //{
        //    T a = 0;
        //    for (int i = 0; i < nums.Length; i++)
        //    {
        //        a = nums[i];
        //        int index = Array.IndexOf(arr, a);
        //        if (index == -1) { Console.WriteLine("Nums not founded"); }
        //        else
        //        {
        //           T[] newArr = new T[arr.Length - 1];
        //            int j = 0;
        //            for (int c = 0; c < arr.Length; c++)
        //            {
        //                if (c == index) continue;
        //                newArr[j++] = arr[c];

        //            }
        //            arr = newArr;
        //        }
        //    }
            //    //FOREACH 
            //    //foreach (var n in nums)
            //    //{
            //    //    int index = Array.IndexOf(arr, n);
            //    //    if (index == -1)
            //    //    {
            //    //        Console.WriteLine($"{n} not found");
            //    //        continue;
            //    //    }
            //    //    int[] newArr = new int[arr.Length - 1];
            //    //    int j = 0;
            //    //    for (int i = 0; i < arr.Length; i++)
            //    //    {
            //    //        if (i == index) continue; 
            //    //        newArr[j++] = arr[i];
            //    //    }
            //    //    arr = newArr;
            //    //}
            //}
            //public override string ToString()
            //{
            //    return string.Join(", ", arr);

            //}

        }
}
