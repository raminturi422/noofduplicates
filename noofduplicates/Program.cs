using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace noofduplicates
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter the size of the array:");
            int n = int.Parse(Console.ReadLine());
            int[] arr = new int[n];
            Console.WriteLine("Enter the element:");
            for(int i = 0; i < n; i++)
            {
                arr[i] = int.Parse(Console.ReadLine());
            }
            Dictionary<int, int> frequency = new Dictionary<int, int>();
            int count = 0;
            foreach(int num in arr)
            {
                if(frequency.ContainsKey(num))
                {
                    frequency[num]++;
                }
                else
                {
                    frequency[num] = 1;
                }
            }
            foreach(var item in frequency)
            {
                if(item.Value > 1)
                {
                    count++;
                }
            }
            Console.WriteLine("Number of duplicates:" + count);

        }
    }
}
