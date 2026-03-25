namespace Kasiopea2022App
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string Test = "Asfasdfasdgadg";
            Test.TrimStart();
            Console.WriteLine(Test);
            var app = new ForestApp();
            app.Run();
        }
    }
}