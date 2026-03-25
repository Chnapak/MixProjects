using Microsoft.VisualBasic;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FIKS
{
    public class Moving
    {
        public void Rune()
        {
            StreamReader r = new StreamReader("./input.txt");
            using (StreamWriter w = new StreamWriter("./output.txt", false))
            {

                string t = r.ReadLine()!;
                for (int i = 0; i < SafelyConvertToInt(t); i++)
                {
                    string constants = r.ReadLine()!;
                    string[] parts = constants.Split(' ');

                    if (SafelyConvertToInt(parts[2]) <= Math.Max(SafelyConvertToInt(parts[0]), SafelyConvertToInt(parts[1])))
                    {
                        if (SafelyConvertToInt(parts[2]) % GCD(SafelyConvertToInt(parts[0]), SafelyConvertToInt(parts[1])) == 0)
                        {
                            w.WriteLine("pujde to");
                        }
                        else
                        {
                            w.WriteLine("ajajaj");
                        }

                    }
                    else {
                        w.WriteLine("ajajaj");
                    }
                }
            }
        }

        public int SafelyConvertToInt(string s)
        {
            if (int.TryParse(s, out int result))
            {
                return result;
            }
            else
            {
                throw new FormatException($"The string '{s}' is not a valid integer.");
            }
        }
        public int GCD(int a, int b)
        {
            while (a != 0 && b != 0)
            {
                if (a > b)
                    a %= b;
                else
                    b %= a;
            }

            return a | b;
        }
    }
}
