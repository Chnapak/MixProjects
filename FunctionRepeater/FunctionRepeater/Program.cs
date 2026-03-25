namespace FunctionRepeater
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var app = new Funkce();
            double x = 2024;
            int n = 2025;
            for (int i = 0; i < n; i++)
            {
                x = app.Uloha2(x);
            }

            Console.WriteLine(x); 
        }
    }
}
