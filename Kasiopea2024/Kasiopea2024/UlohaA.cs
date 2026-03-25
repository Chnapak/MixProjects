using System.IO;

namespace Kasiopea2024
{
    public class UlohaA
    {
        public void Run()
        {
            StreamReader r = new StreamReader("./A-tezky.txt");
            using (StreamWriter w = new StreamWriter("./outputA.txt", false))
            {

                string t = r.ReadLine();
                for (int i = 0; i < SafelyConvertToInt(t); i++)
                {
                    string line = r.ReadLine();
                    string[] numbers = line.Split(" ");
                    int n = SafelyConvertToInt(numbers[0]);
                    int y = SafelyConvertToInt(numbers[1]);
                    int x = SafelyConvertToInt(numbers[2]);
                    int k = SafelyConvertToInt(numbers[3]);

                    int output = Recursion(k, x, y, n);
                    Console.WriteLine(Recursion(k,x,y,n));
                    w.WriteLine(Recursion(k, x, y, n));
                }
            }
        }
        public int SafelyConvertToInt(string s) 
        { 
            if(int.TryParse(s, out int n))
            {
                return n;
            }
            else return 0;
        }

        public int Recursion(int k, int x, int y, int n)
        {
            if (k*y >= x && n*y>=x)
            {
                return x * (n - n % k) / k + Recursion(k - 1, x, y, n % k);
            }
            else
            {
                return n * y;
            }
        }
    }
}
