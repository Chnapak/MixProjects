namespace TriangleRepeat
{
    internal class Program
    {
        static void Main(string[] args)
        {
            double a = 10.1;
            double b = 10;
            double c = 10;

            while (true)
            {
                double x = a + b - c;
                double y = a + c - b;
                double z = b + c - a;

                a = x;
                b = y;
                c = z;

                if (x + y > z && x + z > y && y + z > x)
                {
                    Console.WriteLine($"{a}, {b}, {c}");
                }
                else
                {
                    Console.WriteLine($"{a}, {b}, {c}");
                    break;
                }
            }
        }
    }
}
