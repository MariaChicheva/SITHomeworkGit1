namespace HomeworkGit
{
    internal class Program
    {
        static long Fib(int n)
        {
            if (n <= 0)
                throw new ArgumentException("n должно быть положительным целым числом");
            if (n == 1)
                return 0;
            if (n == 2)
                return 1;
            return Fib(n - 1) + Fib(n - 2);
        }

        static void Main()
        {
            Console.Write("Введите номер числа Фибоначчи n: ");
            if (int.TryParse(Console.ReadLine(), out int n) && n > 0)
            {
                long result = Fib(n);
                Console.WriteLine($"fib({n}) = {result}");
            }
            else
            {
                Console.WriteLine("Ошибка: введите положительное целое число.");
            }
        }
    }
}
