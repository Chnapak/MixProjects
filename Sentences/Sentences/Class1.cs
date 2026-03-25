using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sentences
{
    public class Class1
    {
        public void Run()
        {
            double a = 2;
            double b = 2;
            while (true)
            {
                Console.WriteLine(a);
                a = Math.Pow(a, b);
            }
        }
    }
}
