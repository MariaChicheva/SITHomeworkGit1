namespace HomeworkGit
{
    internal class Program
    {
        static void Fib(int n)
        {
            if (n >= 1)
                Console.WriteLine(0);
            if (n >= 2)
                Console.WriteLine(1);

            long prev = 0;
            long current = 1;
            for (int i = 3; i <= n; i++)
            {
                long next = prev + current;
                Console.WriteLine(next);
                prev = current;
                current = next;
            }
        }

        static void Main()
        {
            Console.Write("Введите количество чисел Фибоначчи n: ");
            if (int.TryParse(Console.ReadLine(), out int n) && n > 0)
            {
                Console.WriteLine($"Первые {n} чисел Фибоначчи (начиная с 0, 1):");
                Fib(n);
            }
            else
            {
                Console.WriteLine("Ошибка: введите положительное целое число.");
            }
        }
    }
}
