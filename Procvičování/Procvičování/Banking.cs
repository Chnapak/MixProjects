using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Procvičování
{
    internal class Banking
    {
        public void Run()
        {
            string[] lines = File.ReadAllLines("./bank_users.txt");

            for (int i = 0; i < lines.Length; i++)
            {
                string[] line = lines[i].Split(';');

                Console.WriteLine(line[line.Length - 3] + "(" + line[line.Length - 2].Trim() + ")\nCastka: " + line[line.Length - 1]);
            }
        }
    }
}
