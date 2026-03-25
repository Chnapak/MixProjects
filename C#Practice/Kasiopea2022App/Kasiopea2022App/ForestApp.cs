using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;
using System.Security.Cryptography.X509Certificates;
using System.Text.RegularExpressions;

namespace Kasiopea2022App
{
    internal class ForestApp
    {

        //Vstup (COMPLETE?)
        public void Run()
        {
            StreamReader vstup = new StreamReader("D-lehky.txt");
            StreamWriter vystup = new StreamWriter("D-Vystup.txt");

            int T = SafelyConvertToInt(vstup.ReadLine());

            for (int i = 0; i < T; i++)
            {
                string line = vstup.ReadLine();
                string[] ArrayLine = line.Split(" ");

                int MaxM = SafelyConvertToInt(ArrayLine[0]);
                int MaxN = SafelyConvertToInt(ArrayLine[1]);
                int NumF = SafelyConvertToInt(ArrayLine[2]);

                int[] MArray = new int[NumF];
                int[] NArray = new int[NumF];

                for (int j = 0; j < NumF; j++)
                {
                    string input = vstup.ReadLine();
                    string[] inputArray = input.Split(" ");

                    MArray[j] = SafelyConvertToInt(inputArray[0]);
                    NArray[j] = SafelyConvertToInt(inputArray[1]);
                }

                Array.Sort(MArray, NArray);
                string[] Coordinates = new string[NumF];

                for (int j = 0; j < NumF; j++)
                {
                    Coordinates[j] = MArray[j].ToString() + " " + NArray[j].ToString();
                }

                int result = Search(Coordinates);
            }
        }
        //Výstup
        //SafelyConvert (COMPLETE)
        public int SafelyConvertToInt(string s)
        {
            if(int.TryParse(s, out int result))
            {
                return result;
            }
            return 0;
        }

        public int Search(string[] s)
        {
            int ReplacedGroup = 0;
            int Counter = 0;
            List<string> Grouped = new List<string>();

            for (int i = 0; i < s.Length; i++)
            {
                int Group1 = 0;
                bool Found = false;
                string[] arr = s[i].Split(" ");
                int M = SafelyConvertToInt(arr[0]);
                int N = SafelyConvertToInt(arr[1]);

                int LesserM = M - 1;
                int LesserN = N - 1;
                if (s.Contains(LesserM + " " + N) || s.Contains(M + " " + LesserN))
                {
                    if (s.Contains(LesserM + " " + N) && s.Contains(M + " " + LesserN))
                    {
                        Grouped.Sort();

                        for (int j = 0; j < Counter; j++)
                        {
                            if (Grouped.Contains(j + " " + M + " " + LesserN) || Grouped.Contains(j + " " + LesserM + " " + N))
                            {
                                Grouped.Add(j + " " + M + " " + N);
                                Group1 = j;
                            }
                        }
                        for (int j = Group1+1 ; j < Counter; j++)
                        {
                            if (Grouped.Contains(j + " " + M + " " + LesserN) || Grouped.Contains(j + " " + LesserM + " " + N))
                            {
                                ReplacedGroup = Counter;
                                j = Counter;
                            }
                        }
                    }
                    for (int j = 0; j <= Counter; j++)
                    {
                        if (Grouped.Contains(j + " " + M + " " + LesserN) || Grouped.Contains(j + " " + LesserM + " " + N))
                        {
                            Grouped.Add(j + " " + M + " " + N);
                            Console.WriteLine("True");
                            Found = true;
                            j = Counter;
                        }
                    }
                }
                else
                {
                    if (ReplacedGroup > 0)
                    {
                        Grouped.Add(ReplacedGroup + " " + M + " " + N);
                        Counter += ReplacedGroup;
                        Counter++;
                        ReplacedGroup = 0;
                    }
                    else
                    {
                        Grouped.Add(Counter + " " + M + " " + N);
                        Counter++;
                    }
                    
                    Console.WriteLine("False");
                }

            }
            return 0;
        }

        public int Extremes(string[] s)
        {
            int Area = 0;
            int Counter = 0;
            string[] Remember = new string[s.Length];

            for (int i = 0; i < s.Length; i++) 
            {
                string[] line = s[i].Split(" ");

                if (SafelyConvertToInt(line[i]) == Counter) 
                {
                    Remember[Counter] = line[1] + " " + line[2];
                }
                else
                {

                }
            }
            return Area;
        }
        //Sezaření listiny podle prvního typu (COMPLETE?)
        //Zkontrolování koordinací (M-1,N) & (M,N-1)
        //Pokud je strom samostatný, vytvoř novou skupinu
        //Rozzaření bodů podle sousedicích lesů
        //Nalezení extremních bodů každé skupiny
        // (MaxM - MinM) * (MaxN - MinN)
    }
}
