namespace Fibonnacci
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var app = new Methods();
          
            int n = 17;
            // Začínám posloupnost s 1,1,2..., nikoliv 0,1,1.

            Console.WriteLine(app.RecursiveFib(n));         //1
            Console.WriteLine(app.IterativeArrayFib(n));    //2
            Console.WriteLine(app.IterativeSimpleFib(n));   //3
        }
    }
}
