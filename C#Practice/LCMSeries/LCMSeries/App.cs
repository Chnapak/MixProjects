using System.IO;

namespace LCMSeries
{
    internal class App
    {
        private List<int> primes = new List<int>();
        public void Run(int limit)
        {
            StringWriter sw = new StringWriter();

            PrimeFactorization commonLCM = new PrimeFactorization();
            sw.WriteLine("1.: 1");

            for (int i = 2; i < limit+2; i++)
            {
                commonLCM = LCM(commonLCM, i);
                sw.WriteLine(i + ".: " + commonLCM);
            }
        }

        public PrimeFactorization LCM(PrimeFactorization lastElement, int xth)
        {
            var factors = Factorize(xth);
        }

        public PrimeFactorization Factorize(int x)
        {

        }
    }
}
