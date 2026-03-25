using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;

namespace Kasiopea2022App
{
    internal class UlohaAApp
    {
        public void Run()
        {
            using (StreamReader vstup = new StreamReader("A-tezky.txt"))
            {
                using (StreamWriter vystup = new StreamWriter("A-Vystup.txt"))
                {
                    int T = SafelyConvertToInt(vstup.ReadLine());

                    for (int i = 0; i < T; i++)
                    {
                        int C1 = SafelyConvertToInt(vstup.ReadLine());
                        int V1 = SafelyConvertToInt(vstup.ReadLine());
                        int C2 = SafelyConvertToInt(vstup.ReadLine());
                        int V2 = SafelyConvertToInt(vstup.ReadLine());

                        int output = Compare(C1, V1, C2, V2);

                        if (output == 0)
                        {
                            vystup.WriteLine("VETSI");
                        }
                        else if (output == 1)
                        {
                            vystup.WriteLine("MENSI");
                        }
                    }
                }
            }
        }
        public int Compare(int C1, int V1, int C2, int V2)
        {
                if (C1 / V1 <= C2 / V2)
                {
                    return 0;
                }
                else
                {
                    return 1;
                }
        }
        public int SafelyConvertToInt(string s)
        {
            if(int.TryParse(s, out int result))
            {
                return result;
            }

            return 0;
        }
    }
}
