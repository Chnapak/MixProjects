using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;
using System.ComponentModel.DataAnnotations;

namespace Kasiopea
{
    internal class Rekordy
    {
        public void Run()
        {
            using StreamWriter sw = new StreamWriter("vystup.txt", true);
            using (StreamReader sr = new StreamReader("B-tezky.txt"))
            {
                int problems = int.Parse(sr.ReadLine()!);
                for (int i = 0; i < problems; i++)
                {
                    int pokusy = int.Parse(sr.ReadLine()!);
                    string kilometry = sr.ReadLine()!;
                    string[] kms = kilometry.Split(' ');
                    int max = 0;
                    int count = 0;

                    for (int j = 0; j < kms.Length; j++)
                    {
                        if (int.Parse(kms[j]) > max)
                        {
                            max = int.Parse(kms[j]);
                            count++;
                        }
                    }
                    sw.WriteLine(count);
                }
            };
        }
    }
}
