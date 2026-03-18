namespace C__Homework9_1
{
    internal class Program
    {
        static T Max<T>(T a, T b, T c) where T : IComparable<T>
        {
            T max = a;

            if (b.CompareTo(max) > 0)
                max = b;

            if (c.CompareTo(max) > 0)
                max = c;

            return max;
        }
        static void Main(string[] args)
        {
            Console.WriteLine("Max int: " + Max(3, 7, 5));
            Console.WriteLine("Max double: " + Max(2.5, 9.1, 4.2));
        }
    }
}
