using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Kasiopea2024
{
    public class UlohaD
    {
        public void Run()
        {
            StreamReader r = new StreamReader("./D-tezky.txt");
            using (StreamWriter w = new StreamWriter("./outputD.txt", false))
            {

                int t = SafelyConvertToInt(r.ReadLine());
                for (int i = 0; i < t; i++)
                {
                    int n = SafelyConvertToInt(r.ReadLine());
                    int[] maxs = new int[n+1];
                    maxs[0] = 0;
                    string[] numbers = (r.ReadLine()).Split(" ");
                    int[] data = new int[n];

                    for (int j = 0; j < numbers.Length; j++)
                    {
                        data[j] = SafelyConvertToInt(numbers[j]);
                    }

                    maxs[1] = data[0];

                    for (int j = 2; j <= numbers.Length; j++)
                    {
                        if (maxs[j-1] >= maxs[j-2] + data[j-1])
                        {
                            maxs[j] = maxs[j - 1];
                        }
                        else
                        {
                            maxs[j] = maxs[j - 2] + data[j-1];
                        }
                    }

                    w.WriteLine(maxs[n]);
                }
            }
        }
        public int SafelyConvertToInt(string s)
        {
            if (int.TryParse(s, out int n))
            {
                return n;
            }
            else return 0;
        }
    }
}
