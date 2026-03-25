namespace Neuroscience
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var app = new MathOperation();

            var rand = new Random();
            int[,] matrix = new int[3, 4];
            int[] vector = new int[matrix.GetLength(0)];
            int[] vectorFinal = new int[matrix.GetLength(1)];

            Console.WriteLine("Generating matrix...");

            for (int i = 0; i < matrix.GetLength(0); i++)
            {
                for (int j = 0; j < matrix.GetLength(1); j++)
                {
                    matrix[i,j]=rand.Next(1,10000);
                }
            }

            Console.WriteLine("Matrix generated");
            Console.WriteLine("Generating vector...");

            for (int i = 0; i < vector.Length; i++)
            {
                vector[i] = rand.Next(1, 10000);
            }
            Console.WriteLine("Vector generated");
            Console.WriteLine("Calculating...");
            for (int i = 0; i< vectorFinal.Length; i++)
            {   
                vectorFinal[i] = app.ScalarProduct(vector, app.MatrixRow(matrix,i));
            }
            Console.WriteLine("Finished");

        }
    }
}