using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;

namespace Kasiopea
{
    internal class Rozcvicka
    {
        public void Run()
        {
            using StreamWriter sw = new StreamWriter("vystup.txt", true);
            using (StreamReader sr = new StreamReader("A-tezky.txt"))
            {
                int problems = int.Parse(sr.ReadLine()!);
                for (int i = 0; i < problems; i++)
                {
                    int sirka = int.Parse(sr.ReadLine()!);
                    int delka = int.Parse(sr.ReadLine()!);
                    int predni = int.Parse(sr.ReadLine()!);
                    int zadni = int.Parse(sr.ReadLine()!);

                    sw.WriteLine(delka + Math.Min(predni + zadni, 2*sirka-predni-zadni));
                }
            };
        }
    }
}
