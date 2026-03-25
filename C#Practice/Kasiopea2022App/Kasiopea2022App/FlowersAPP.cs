using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;
using System.Runtime.InteropServices;

namespace Kasiopea2022App
{
    public class FlowersAPP
    {
        public void Run()
        {
            using (StreamReader vstup = new StreamReader("C-tezky.txt"))
            {
                using (StreamWriter vystup = new StreamWriter("C-Vystup.txt"))
                {
                    int T = SafelyConvertToInt(vstup.ReadLine());

                    for (int i = 0; i < T; i++)
                    {
                        int N = SafelyConvertToInt(vstup.ReadLine());
                        List<string> Flowers = new List<string>();
                        List<long> Nums = new List<long>();

                        for (int j = 0; j < N; j++)
                        {
                            string ArrayLine = vstup.ReadLine();
                            string[] FlowersandNums = ArrayLine.Split(" ");

                            bool isinFlowers = Flowers.Contains(FlowersandNums[0]);
                            
                            if (isinFlowers == true)
                            {
                                int indexFlowers = Flowers.IndexOf(FlowersandNums[0]);
                                Nums[indexFlowers] = Nums[indexFlowers] + SafelyConvertToInt(FlowersandNums[1]);
                            }
                            else 
                            {
                                Flowers.Add(FlowersandNums[0]);
                                Nums.Add(SafelyConvertToInt(FlowersandNums[1]));
                            }
                        }

                        Console.WriteLine((i+1) + "list created");

                        vystup.WriteLine(Flowers.Count);
                        
                        for (int j = 0; j < Flowers.Count; j++)
                        {
                            vystup.WriteLine(Flowers[j] + " " + Nums[j]);
                        }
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
