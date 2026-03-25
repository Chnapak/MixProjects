using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;

namespace Semafor
{
    internal class Semafor
    {
        public void Run()
        {
            using StreamWriter sw = new StreamWriter("vystup.txt", true);
            using StreamReader sr = new StreamReader("E-lehky.txt");

            int amount_t = int.Parse(sr.ReadLine()!); // Počet otázek.

            for (int i = 0; i < amount_t; i++)
            {
                sr.ReadLine();
                List<char> colors = new List<char>();

                int endsNeeded = 1;
            }

        }
    }
}
