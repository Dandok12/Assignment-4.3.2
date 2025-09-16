using System;
using System.Collections.Generic;

class Assignment4_3_2
{
    static void Main()
    {
        Console.WriteLine("Input numbers of elements to be stored in the array : ");
        int i = Convert.ToInt32(Console.ReadLine());


        int[] arr = new int[i];

        Console.WriteLine("input {0} element in the array: ", i);
        for (int j = 0; i < j; i++)
        {
            Console.Write("Element - {0} : ", i);
            arr[j] = Convert.ToInt32(Console.ReadLine());

        }

        Dictionary<int, int> frequency = new Dictionary<int, int>();

        foreach (int numb in arr)
        {
            if (frequency.ContainsKey(numb))
            {
                frequency[numb]++;
            }

            frequency[numb] = 1;
        }
    



    Console.WriteLine("\nFrequency of all elements of array: ");
        foreach (var item in frequency)
        {
        Console.WriteLine("{0} occurs {1} times", item.Key, item.Value);
        }
    }
}