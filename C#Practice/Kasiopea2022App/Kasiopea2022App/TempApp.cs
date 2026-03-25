using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;

namespace Kasiopea2022App
{
    internal class TempApp
    {
        public void Run()
        {
            using (StreamReader vstup = new StreamReader("B-tezky.txt"))
            {
                using (StreamWriter vystup = new StreamWriter("B-Vystup.txt"))
                {
                    int T = SafelyConvertToInt(vstup.ReadLine());

                    for (int i = 0; i < T; i++)
                    {
                        int max = 0;

                        int N = SafelyConvertToInt(vstup.ReadLine());
                        string Array = vstup.ReadLine();
                        string[] Temp = Array.Split(" ");

                        for (int j = 0; j < N-1; j++)
                        {
                            if (Math.Abs(SafelyConvertToInt(Temp[j]) - SafelyConvertToInt(Temp[j + 1])) > max)
                            {
                                max = Math.Abs(SafelyConvertToInt(Temp[j]) - SafelyConvertToInt(Temp[j + 1]));
                            }
                        }
                        vystup.WriteLine(max);
                    }
                }
            }
        }
        public int SafelyConvertToInt(string s)
        {
            if (int.TryParse(s, out int result))
            {
                return result;
            }
            return 0;
        }
    }
}
