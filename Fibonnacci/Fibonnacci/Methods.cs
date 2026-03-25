namespace Fibonnacci
{
    internal class Methods
    {
        public int RecursiveFib(int n)
        {
            if (n == 1 || n == 2)
            {
                return 1;
            }
            else
            {
                return RecursiveFib(n - 1) + RecursiveFib(n - 2);
            }
        }

        public int IterativeArrayFib(int n)
        {
            if (n == 1 || n == 2)
            {
                return 1;
            }

            int[] sequence = new int[n];
            sequence[0] = sequence[1] = 1;


            for (int i = 2; i < n; i++)
            {
                sequence[i] = sequence[i - 1] + sequence[i - 2];
            }

            return sequence[n - 1];
        }

        public int IterativeSimpleFib(int n) 
        {
            int a = 1;
            int b = 1;

            for (int i = 2; i < n; i++)
            {
                if (a >= b)
                {
                    b = a + b;
                }
                else
                {
                    a = a + b;
                }
            }

            return a > b ? a : b;
        }
    }
}
