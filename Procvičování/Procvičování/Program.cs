namespace Procvičování
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var app = new Binary();
            app.Run();

            var app_2 = new Banking();
            app_2.Run();

            var app_3 = new ASCII();
            app_3.Run();
        }
    }
}