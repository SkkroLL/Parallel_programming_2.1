using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Parallel_programming_2._1
{
    class Program
    {
        static void Main(string[] args)
        {
            // тестовый файл с числами
            CreateTestFile("numbers.txt");

            Console.WriteLine("--- ЗАДАНИЕ 1 ---");
            Task1();

            Console.WriteLine("\n--- ЗАДАНИЕ 2 ---");
            Task2();

            Console.ReadLine();
        }

        static void CreateTestFile(string filename)
        {
            File.WriteAllText(filename, "1\n2\n8\n-1\n4\n2\n7\n9\n15\n5");
        }

        // количество уникальных значений
        static void Task1()
        {
            var numbers = File.ReadAllLines("numbers.txt")
                            .Select(int.Parse)
                            .ToList();

            int uniqueCount = numbers.AsParallel()
                                   .Distinct()
                                   .Count();

            Console.WriteLine($"Все числа: {string.Join(" ", numbers)}");
            Console.WriteLine($"Количество уникальных значений: {uniqueCount}");
        }

        // максимальная длина возрастающей последовательности
        static void Task2()
        {
            var numbers = File.ReadAllLines("numbers.txt")
                            .Select(int.Parse)
                            .ToList();

            Console.WriteLine($"Все числа: {string.Join(" ", numbers)}");

            // максимальная длина возрастающей последовательности
            int maxIncreasingLength = FindMaxIncreasingSequence(numbers);
            Console.WriteLine($"Максимальная длина возрастающей последовательности: {maxIncreasingLength}");

            // максимальная длина последовательности положительных чисел
            int maxPositiveLength = FindMaxPositiveSequence(numbers);
            Console.WriteLine($"Максимальная длина положительной последовательности: {maxPositiveLength}");
        }

        static int FindMaxIncreasingSequence(List<int> numbers)
        {
            if (numbers.Count == 0) return 0;

            int maxLength = 1;
            int currentLength = 1;

            // используем Parallel.For для параллельного поиска
            Parallel.For(1, numbers.Count, i =>
            {
                if (numbers[i] > numbers[i - 1])
                {
                    Interlocked.Increment(ref currentLength);
                }
                else
                {
                    Interlocked.Exchange(ref maxLength, Math.Max(maxLength, currentLength));
                    Interlocked.Exchange(ref currentLength, 1);
                }
            });

            return Math.Max(maxLength, currentLength);
        }

        static int FindMaxPositiveSequence(List<int> numbers)
        {
            return numbers.AsParallel()
                         .Aggregate(
                             (current: 0, max: 0),
                             (acc, num) =>
                             {
                                 var current = num > 0 ? acc.current + 1 : 0;
                                 var max = Math.Max(acc.max, current);
                                 return (current, max);
                             },
                             acc => acc.max
                         );
        }
    }
}
