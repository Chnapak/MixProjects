using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Procvičování
{
    internal class Binary
    {
        public void Run()
        {
            sbyte zeroCounter = 0;
            string[] lines = File.ReadAllLines("./binary.txt");

            for (int i = 0; i < lines.Length; i++)
            {
                string[] line = lines[i].Split(' ');

                for (int j = 0; j < line.Length; j++)
                {
                    if (line[j] == "0000")
                    {
                        zeroCounter++;
                    }
                }
            }

            Console.WriteLine(zeroCounter);
        }
    }
}
