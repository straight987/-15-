namespace Завдання_3
{
    internal class Program
    {
        static void FindInRange<T>(T[] array, T min, T max) where T : IComparable<T>
        {
            foreach (T number in array)
            {
                if (number.CompareTo(min) >= 0 && number.CompareTo(max) <= 0)
                {
                    Console.Write(number + " ");
                }
            }

            Console.WriteLine();
        }
        static void Main(string[] args)
        {
            int[] intNumbers = { 1, 5, 10, 15, 20, 25 };
            double[] doubleNumbers = { 1.5, 3.2, 5.7, 8.1, 10.5 };
            decimal[] decimalNumbers = { 2.5m, 4.8m, 7.3m, 9.6m, 12.1m };

            Console.WriteLine("Integer numbers from 5 to 20:");
            FindInRange(intNumbers, 5, 20);

            Console.WriteLine("Double numbers from 3.0 to 9.0:");
            FindInRange(doubleNumbers, 3.0, 9.0);

            Console.WriteLine("Decimal numbers from 4.0 to 10.0:");
            FindInRange(decimalNumbers, 4.0m, 10.0m);
        }
    }
}
