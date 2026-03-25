using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Procvičování
{
    internal class ASCII
    {
        public void Run()
        {
            string data = File.ReadAllText("./ascii.txt");

            string[] lines = data.Split("<br />");

            foreach (string line in lines)
            {
                string[] values = line.Split(";");

                string ascii_value = values[2].Replace("&nbsp", "");
                int digits = Convert.ToInt32(ascii_value);

                Console.Write((char) digits);
            }
        }
    }
}
