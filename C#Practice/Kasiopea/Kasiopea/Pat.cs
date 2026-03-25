using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;

namespace Kasiopea;

internal class Pat
{
    public void Run()
    {
        using StreamWriter sw = new StreamWriter("vystup.txt", true);
        using StreamReader sr = new StreamReader("D-lehky.txt");

        int amount_t = int.Parse(sr.ReadLine()!);


    }
}
