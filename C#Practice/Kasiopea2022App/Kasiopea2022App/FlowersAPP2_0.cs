using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;
using System.Globalization;
using System.ComponentModel.DataAnnotations;

namespace Kasiopea2022App
{
    internal class FlowersAPP2_0
    {
        public void Run()
        {
            using (StreamReader vstup = new StreamReader("C-tezky.txt"))
            {
                int T = SafelyConvertToInt(vstup.ReadLine());

                using (StreamWriter vystup = new StreamWriter("C-Vystup.txt"))
                {
                    for (int i = 0; i < T; i++)
                    {
                        long Memorize = 0;
                        int N = SafelyConvertToInt(vstup.ReadLine());
                        List<string> FinalItems = new List<string>();
                        string[] Items = new string[N];

                        for (int j = 0; j < N; j++)
                        {
                            Items[j] = vstup.ReadLine();
                        }

                        Array.Sort(Items);

                        for (int j = 0; j < N; j++)
                        {
                            string[] BreedOfFlowers = Items[j].Split(" ");
                            Memorize = SafelyConvertToInt(BreedOfFlowers[1]);

                            int OnlyTo = 0;

                            for (int k = j; k+1 < N; k++)
                            {
                                string[] Check = Items[k+1].Split(" ");

                                if (Check[0] == BreedOfFlowers[0])
                                {
                                    OnlyTo++;
                                }
                                else
                                {
                                    break;
                                }
                            }

                            if (OnlyTo < 1)
                            {
                                FinalItems.Add(BreedOfFlowers[0] + " " + BreedOfFlowers[1]);
                                continue;
                            }

                            for (int k = 0; k < OnlyTo; k++)
                            {
                                string[] Crunch = Items[j+k+1].Split(" ");
                                Memorize += SafelyConvertToInt(Crunch[1]);
                            }
                            FinalItems.Add(BreedOfFlowers[0] + " " + Memorize);

                            Memorize = 0;
                            j += OnlyTo;
                        }

                        vystup.WriteLine(FinalItems.Count());

                        foreach (string Item in FinalItems)
                        {
                            vystup.WriteLine(Item);
                        }
                        Console.WriteLine("Complete");
                    }
                }
            }
        }
        public int SafelyConvertToInt (string s)
        {
            if(int.TryParse(s, out int result))
            {
                return result;
            }
            return 0;
        }
    }
}
