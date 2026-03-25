using System;
using System.Collections.Generic;
using System.Diagnostics.Metrics;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace Kasiopea
{
    internal class Ponozky
    {
        public void Run()
        {
            string source = "";
            using StreamWriter sw = new StreamWriter("vystup.txt", true);
            using StreamReader sr = new StreamReader("C-tezky.txt");
            
            int amount_t = int.Parse(sr.ReadLine()!); 

            for (int i =  0; i < amount_t; i++)
            {
                int amount_n = int.Parse(sr.ReadLine()!);
                string[] colors = sr.ReadLine()!.Split(' ');
                int[] posOfFirstSock = new int[amount_n];
                int[] distantanceOfColors = new int[amount_n];
                int firstSocks = 0;

                for (int j = 0; j < colors.Length; j++) 
                { 
                    int colorOfSock = int.Parse(colors[j]);
                    int indexOfColor = colorOfSock - 1;
                    if (distantanceOfColors[indexOfColor] == 0)
                    {
                        posOfFirstSock[firstSocks++] = j + 1;
                        distantanceOfColors[indexOfColor] = j + 1;
                    }
                    else
                    {
                        distantanceOfColors[indexOfColor] = j + 1 - distantanceOfColors[indexOfColor];
                    }
                }

                long total_distance = 0;

                for (int j = 0; j < posOfFirstSock.Length - 1; j++)
                {
                    int positionObserved = posOfFirstSock[j];
                    int colorObserved = int.Parse(colors[positionObserved - 1]) - 1;
                    int distanceObserved = distantanceOfColors[colorObserved];

                    if (distanceObserved + positionObserved > posOfFirstSock[j + 1])
                    {
                        total_distance += 2 * distanceObserved - (posOfFirstSock[j + 1] - positionObserved);
                    }
                    else
                    {
                        total_distance += posOfFirstSock[j + 1] - positionObserved;
                    }
                }

                total_distance += distantanceOfColors[int.Parse(colors[posOfFirstSock[amount_n - 1]-1])- 1];
                sw.WriteLine(total_distance);
            }
        }
    }
}
