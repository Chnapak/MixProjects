namespace Arclength
{
    internal class Program
    {
        static void Main(string[] args)
        {
            double heightWing = 4.23;
            double wingLength = 7.062;
            double shapeLength = 12;
            double widthWing = 1;
            double radius = 4.5;
            double b = 3;


            for (int n = 1; n <= 10000000; n++)
            {


                double deltaX = wingLength / n;
                double a = (radius * Math.Sqrt(Math.Pow(shapeLength, 2) + Math.Pow(3, 2)) / (shapeLength));

                double sum = 0;

                for (int i = 1; i <= n; i++)
                {
                    double xstar = i * deltaX;
                    sum += Math.Sqrt(1 + Math.Pow(-a*Math.Pow(b,2)/Math.Pow(Math.Pow(xstar,2)-2*shapeLength*xstar+Math.Pow(shapeLength,2)+Math.Pow(b,2),1.5), 2)) * deltaX;
                }

                sum *= widthWing;

                Console.WriteLine(sum);

            }
        }
    }
}
