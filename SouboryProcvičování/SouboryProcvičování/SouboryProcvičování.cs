using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;

namespace SouboryProcvičování
{
    internal class SouboryProcvičování
    {
        public void RunNames()
        {
            using var sr = new StreamWriter("./../../../people.txt", false);

            bool proceed = true;
            string input = string.Empty;
            string lineToWrite = string.Empty;

            for (int i = 0; i < 10; i++)
            {
                Console.Write("Jmeno: ");

                if ((input = Console.ReadLine()) == string.Empty)
                {
                    break;
                }
                else
                {
                    lineToWrite = input;
                }

                Console.Write("Vek: ");

                if ((input = Console.ReadLine()) == string.Empty)
                {
                    break;
                }
                else
                {
                    lineToWrite += ";" + input;
                }

                Console.Write("Barva: ");

                if ((input = Console.ReadLine()) == string.Empty)
                {
                    break;
                }
                else
                {
                    lineToWrite += ";" + input;
                }

                sr.WriteLine(lineToWrite);

            }

            RunNumbers();
        }

        public void RunNumbers()
        {
            Console.Write("Kolik čísel chceš vygenerovat: ");
            var rand = new Random();
            int amount = SafelyConvertToInt(Console.ReadLine());
            for (int i = 0; i < amount; i++)
            {
                RunNumber_Write(rand.Next(1, 101));
            }
        }

        public int SafelyConvertToInt(string s)
        {
            if (int.TryParse(s, out int result))
            {
                return result;
            }
            return 0;
        }
        public void RunNumber_Write(int number) 
        {
            using var sr = new StreamWriter("./../../../number.txt", true);

            sr.WriteLine(number);
        }
    }
}
