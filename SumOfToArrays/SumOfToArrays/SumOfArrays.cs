using System.Runtime.InteropServices;

namespace SumOfToArrays
{
    internal class SumOfArrays
    {
        public void Run()
        {
            var a = new int[] { 5, 7, 9, 11, 13 };
            var b = new int[] { 14, 11, 9, 7, 5, 3, 1 };

            
            // Velikost nejvetsiho arreye

            int lengthOfArray;

            if (a.Length <= b.Length)
            {
                lengthOfArray = b.Length;
                Array.Resize(ref a, lengthOfArray);
            }
            else
            {
                lengthOfArray = a.Length;
                Array.Resize(ref b, lengthOfArray);
            }

            var c = new int[lengthOfArray];

            for (int i = 0; i < lengthOfArray; i++)
            {
                c[i] = a[i] + b[i];
            }

            for(int i = 0; c.Length> i; i++)
            {
                Console.WriteLine(c[i]);
            }
        }
    }
}
