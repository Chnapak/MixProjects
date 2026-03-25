using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;

namespace AlgoOlympiad
{
    internal class Sheep
    {
        public void Run()
        {
            for (int file = 104; file <= 147; file++)
            {
                int overallCapacity = 0;

                using StreamReader srAns = new StreamReader($"{file}.ans");
                string answerLine = srAns.ReadLine()!;
                int answer = Convert.ToInt32(answerLine);

                using (StreamReader sr = new StreamReader($"{file}.in"))
                {
                    string line = sr.ReadLine()!;

                    for (int i = 0; i < Convert.ToInt32(line); i++)
                    {
                        string capacityLine = sr.ReadLine()!;
                        string[] capacities = capacityLine.Split(' ');
                        int[] abcde = new int[capacities.Length];
                        int capacityOfShape;

                        for (int j = 0; j < capacities.Length; j++)
                        {
                            abcde[j] = Convert.ToInt32(capacities[j]);
                        }

                        int upperPath = Math.Min(abcde[0], abcde[1]);
                        int lowerPath = Math.Min(abcde[3], abcde[4]);

                        abcde[0] -= upperPath;
                        abcde[1] -= upperPath;

                        abcde[3] -= lowerPath;
                        abcde[4] -= lowerPath;

                        int altPathUpper = Math.Min(Math.Min(abcde[0], abcde[2]), abcde[4]);
                        int altPathLower = Math.Min(Math.Min(abcde[1], abcde[2]), abcde[3]);

                        capacityOfShape = upperPath + lowerPath + altPathUpper + altPathLower;

                        if (overallCapacity != 0)
                        {
                            overallCapacity = Math.Min(overallCapacity, capacityOfShape);
                        }
                        else
                        {
                            overallCapacity = capacityOfShape;
                        }
                    }

                    if (overallCapacity == answer)
                    {
                        Console.ForegroundColor = ConsoleColor.Green;
                    }
                    else
                    {
                        Console.ForegroundColor= ConsoleColor.Red;
                    }

                    Console.Write($"File {file}:" + "\t");
                    Console.Write(overallCapacity + "      ");
                    Console.WriteLine(answer);

                    Console.ResetColor();
                }
            }
        }
    }
}