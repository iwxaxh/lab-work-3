using System;
using System.Diagnostics;

namespace LabWork3
{
    class Program
    {
        static void Main()
        {
            bool exit = false;
            while (!exit)
            {
                Console.Clear();
                Console.WriteLine("1. Отгадай ответ\n2. Об авторе\n3. Сортировка массива\n4. Выход");
                Console.Write("Выберите пункт:");
                switch (ReadInt("Ошибка. Введите число 1-4: ", 1, 4))
                {
                    case 1: Game(); break;
                    case 2: AboutAuthor(); break;
                    case 3: SortArrays(); break;
                    case 4: exit = ExitProgram(); break;
                }
            }
        }


        static int ReadInt(string err, int min = int.MinValue, int max = int.MaxValue)
        {
            int v;
            while (!int.TryParse(Console.ReadLine(), out v) || v < min || v > max)
                Console.Write(err);
            return v;
        }

        static double ReadDouble(string err, Func<double, bool> cond = null)
        {
            double v;
            while (!double.TryParse(Console.ReadLine(), out v) || (cond != null && !cond(v)))
                Console.Write(err);
            return v;
        }


        static void AboutAuthor()
        {
            Console.WriteLine("\nФИО: Рахметова Гюнел Расим кызы\nГруппа: 6103-090301D\nНажмите Enter...");
            Console.ReadLine();
        }


        static bool ExitProgram()
        {
            while (true)
            {
                Console.Write("Выйти? (д/н): ");
                string s = Console.ReadLine();
                if (s == "д" || s == "Д") return true;
                if (s == "н" || s == "Н") return false;
                Console.WriteLine("Ошибка! Введите 'д' или 'н'.");
            }
        }


        static double CalculateFunction(double a, double b) =>
            Math.Log(Math.Sqrt(b + Math.Sin(a)) / Math.Pow(Math.Cos(a), 3), b);

        static bool GuessGame(double correct, int tries)
        {
            while (tries > 0)
            {
                Console.Write($"Ваш ответ (попыток: {tries}): ");
                if (Math.Abs(Math.Round(ReadDouble("Ошибка! Повторите: "), 2) - correct) < 1e-9)
                {
                    Console.WriteLine("*** Вы угадали. ***");
                    return true;
                }
                if (--tries > 0) Console.WriteLine($"Неверно. Осталось: {tries}");
            }
            return false;
        }

        static void Game()
        {
            Console.Clear();
            Console.WriteLine("f = log_b( √(b + sin a) / cos^3(a) )\n");

            Console.Write("Введите a: ");
            double a = ReadDouble("Ошибка! Повторите ввод a: ");

            Console.Write("Введите b (b>0, b!=1): ");
            double b = ReadDouble("Ошибка! Повторите ввод b: ", v => v > 0 && Math.Abs(v - 1) > 1e-9);

            if (b + Math.Sin(a) < 0) { Console.WriteLine("b + sin a < 0! Enter..."); Console.ReadLine(); return; }
            if (Math.Abs(Math.Cos(a)) < 1e-9) { Console.WriteLine("cos(a)=0! Enter..."); Console.ReadLine(); return; }

            double arg = Math.Sqrt(b + Math.Sin(a)) / Math.Pow(Math.Cos(a), 3);
            if (arg <= 0) { Console.WriteLine("Аргумент логарифма <= 0! Enter..."); Console.ReadLine(); return; }

            double correct = Math.Round(CalculateFunction(a, b), 2);
            if (!GuessGame(correct, 3))
                Console.WriteLine($"Вы проиграли. Правильный ответ: {correct}");

            Console.WriteLine("Нажмите Enter...");
            Console.ReadLine();
        }


        static int[] CreateRandomArray(int n)
        {
            int[] arr = new int[n];
            Random rnd = new Random();
            for (int i = 0; i < n; i++) arr[i] = rnd.Next(-100, 101);
            return arr;
        }

        static int[] CloneArray(int[] src)
        {
            int[] copy = new int[src.Length];
            Array.Copy(src, copy, src.Length);
            return copy;
        }

        static void PrintArray(int[] arr, string title)
        {
            Console.WriteLine(title);
            if (arr.Length > 10)
                Console.WriteLine("Массивы не могут быть выведены на экран, так как длина массива больше 10");
            else
                Console.WriteLine(string.Join(" ", arr));
        }

        static int[] ShellSort(int[] arr)
        {
            for (int gap = arr.Length / 2; gap > 0; gap /= 2)
                for (int i = gap; i < arr.Length; i++)
                {
                    int temp = arr[i], j;
                    for (j = i; j >= gap && arr[j - gap] > temp; j -= gap)
                        arr[j] = arr[j - gap];
                    arr[j] = temp;
                }
            return arr;
        }

        static int[] SelectionSort(int[] arr)
        {
            for (int i = 0; i < arr.Length - 1; i++)
            {
                int min = i;
                for (int j = i + 1; j < arr.Length; j++)
                    if (arr[j] < arr[min]) min = j;
                (arr[i], arr[min]) = (arr[min], arr[i]);
            }
            return arr;
        }

        static void SortArrays()
        {
            Console.Clear();
            Console.WriteLine("=== Сортировка массива (Шелл / Выбор) ===\n");

            Console.Write("Введите длину массива n (n > 0): ");
            int n = ReadInt("Ошибка! Длина должна быть > 0: ", 1);

            int[] original = CreateRandomArray(n);
            PrintArray(original, "\nИсходный массив:");

            int[] arrShell = CloneArray(original);
            int[] arrSel = CloneArray(original);

            Stopwatch sw = Stopwatch.StartNew();
            ShellSort(arrShell);
            sw.Stop();
            long tShell = sw.ElapsedTicks;

            sw.Restart();
            SelectionSort(arrSel);
            sw.Stop();
            long tSel = sw.ElapsedTicks;

            PrintArray(arrShell, "\nПосле сортировки Шелла: ");
            PrintArray(arrSel, "\nПосле сортировки выбором:");

            Console.WriteLine($"\nШелл:   {tShell} тиков ({tShell / (double)Stopwatch.Frequency * 1000:F4} мс)");
            Console.WriteLine($"Выбор:  {tSel} тиков ({tSel / (double)Stopwatch.Frequency * 1000:F4} мс)");
            Console.WriteLine(tShell < tSel ? "Быстрее: сортировка Шелла" :
                              tSel < tShell ? "Быстрее: сортировка выбором" :
                                              "Одинаковое время");

            Console.WriteLine("\nНажмите Enter...");
            Console.ReadLine();
        }
    }
}