namespace Завдання_4
{
    class NumberPair<T1, T2>
    {
        public T1 FirstNumber;
        public T2 SecondNumber;

        public NumberPair(T1 firstNumber, T2 secondNumber)
        {
            FirstNumber = firstNumber;
            SecondNumber = secondNumber;
        }

        public void ShowInfo()
        {
            Console.WriteLine($"First number: {FirstNumber}");
            Console.WriteLine($"Second number: {SecondNumber}");
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            NumberPair<int, double> pair1 = new NumberPair<int, double>(10, 5.5);
            NumberPair<double, decimal> pair2 = new NumberPair<double, decimal>(3.14, 25.75m);
            NumberPair<int, float> pair3 = new NumberPair<int, float>(100, 7.5f);

            Console.WriteLine("Pair 1:");
            pair1.ShowInfo();

            Console.WriteLine();

            Console.WriteLine("Pair 2:");
            pair2.ShowInfo();

            Console.WriteLine();

            Console.WriteLine("Pair 3:");
            pair3.ShowInfo();
        }
    }
}
