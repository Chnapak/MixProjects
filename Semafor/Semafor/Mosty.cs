using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;

namespace Semafor
{
    internal class Mosty
    {
        public void Run() 
        {
            using StreamWriter sw = new StreamWriter("vystup.txt", true);
            using StreamReader sr = new StreamReader("I-lehky.txt");

            int amount_t = int.Parse(sr.ReadLine()!); // Počet otázek.

            for (int i = 0; i < amount_t; i++)
            {
                string[] nmq = sr.ReadLine()!.Split(' ');                
                int nCities = int.Parse(nmq[0]);
                int mTracks = int.Parse(nmq[1]);
                int qEvents = int.Parse(nmq[2]);

                
            }
        }
    }
}
