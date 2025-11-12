using System;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;

class Program
{
    static void Main()
    {
        int size = 50000000;
        int[] array = new int[size];
        var rand = new Random(123);
        for (int i = 0; i < size; i++)
            array[i] = rand.Next(100);

        var watch = Stopwatch.StartNew();
        long single = SingleThreadSum(array);
        watch.Stop();
        Console.WriteLine($"Single-thread sum: {single}, time: {watch.ElapsedMilliseconds} ms");

        watch.Restart();
        long parallel = ParallelSum(array);
        watch.Stop();
        Console.WriteLine($"Parallel sum: {parallel}, time: {watch.ElapsedMilliseconds} ms");

        
    }

    static long SingleThreadSum(int[] arr)
    {
        int[] a = arr.ToArray();
        while (a.Length > 1)
        {
            int n = a.Length;
            int half = n / 2;
            int[] next = new int[(n + 1) / 2];
            for (int i = 0; i < half; i++)
                next[i] = a[i] + a[n - 1 - i];
            if (n % 2 == 1)
                next[next.Length - 1] = a[half];
            a = next;
        }
        return a[0];
    }

    static long ParallelSum(int[] arr)
    {
        int[] a = arr.ToArray();
        while (a.Length > 1)
        {
            int n = a.Length;
            int half = n / 2;
            int[] next = new int[(n + 1) / 2];

            Parallel.For(0, half, i =>
            {
                next[i] = a[i] + a[n - 1 - i];
            });

            if (n % 2 == 1)
                next[next.Length - 1] = a[half];

            a = next;
        }
        return a[0];
    }
}
