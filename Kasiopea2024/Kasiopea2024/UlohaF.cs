using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;
using System.Security.Cryptography;

namespace Kasiopea2024
{
    public class UlohaF
    {
        public void Run()
        {
            StreamReader r = new StreamReader("./F-lehky.txt");
            using (StreamWriter w = new StreamWriter("./outputF.txt", false))
            {

                string t = r.ReadLine()!;
                for (int i = 0; i < SafelyConvertToInt(t); i++)
                {
                    string parameters = r.ReadLine()!;
                    string[] parametersSplit = parameters.Split(' ');

                    double d = (double)SafelyConvertToInt(parametersSplit[0]);
                    double k = (double)SafelyConvertToInt(parametersSplit[1]);
                    double c = (double)SafelyConvertToInt(parametersSplit[2]);
                    double l = (double)SafelyConvertToInt(parametersSplit[3]);

                    double withoutLimit = Math.Floor((0.5 - d) / (-1));

                    double A = -(k / 2.0);
                    double B = (double)k * d - k / 2.0 + (double)l * c;
                    double C = (double)l * c - (double)l * c * d;

                    double withLimit = (-B + Math.Sqrt(Math.Pow(B, 2) - 4.0 * C * A)) / (2.0 * A);

                    double withF = Math.Floor(withLimit);
                    double withC = Math.Ceiling(withLimit);
                    double with = 0;

                    double withoutRes = ((withoutLimit + 1) * withoutLimit * k / 2 + k * withoutLimit * (d - withoutLimit - 1)) / c;
                    double withFRes = ((k / 2.0) * withF * (withF + 1) + k * withF * (d - withF - 1)) / (l * c * (d - withF));
                    double withCRes = ((k / 2.0) * withC * (withC + 1) + k * withC * (d - withC - 1)) / (l * c * (d - withC));

                    if (withF < 1 && withC >= 1)
                    {
                        w.WriteLine(Math.Floor(((withC + 1) * withC * k / 2 + k * withC * (d - withC - 1)) / c));
                        Console.WriteLine(Math.Floor(((withC + 1) * withC * k / 2 + k * withC * (d - withC - 1)) / c));
                    }
                    else if (withF > 1)
                    {
                        w.WriteLine(Math.Floor(((withF + 1) * withF * k / 2 + k * withF * (d - withF - 1)) / c));
                        Console.WriteLine(Math.Floor(((withF + 1) * withF * k / 2 + k * withF * (d - withF - 1)) / c));
                    }
                    else
                    {
                        w.WriteLine(0);
                        Console.WriteLine(0);
                    }
                }
            }
        }
        public int SafelyConvertToInt(string s)
        {
            if (int.TryParse(s, out int i))
            {
                return i;
            }
            else
            {
                return -1;
            }
        }
    }
}

