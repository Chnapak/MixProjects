using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;
using System.Globalization;

namespace Kasiopea;

internal class SMS
{
    public void Run()
    {
        using StreamWriter sw = new StreamWriter("vystup.txt", true);
        using StreamReader sr = new StreamReader("E-lehky.txt");

        int amount_t = int.Parse(sr.ReadLine()!);

        for (int i = 0; i < amount_t; i++)
        {
            int amount_n = int.Parse(sr.ReadLine()!);
            string sms = sr.ReadLine()!;
            string[] words = new string[amount_n];
            bool[] resolved = new bool[amount_n];

            for (int j = 0; j < resolved.Length; j++)
            {
                resolved[j] = false;
            }

            for (int j = 0; j < amount_n; j++)
            {
                words[j] = sr.ReadLine()!;
            }

            Array.Sort(words, (x,y) => x.Length.CompareTo(y.Length));

            foreach (string word in words)
            {
                List<int> list = FindAllSubstringIndexes(sms, word);

            }
            for (int j = 0; j < amount_n; j++) 
            {
                for (int k = 0; k < amount_n; k++)
                {
                    if ()
                }
            }
        }
    }

    static List<int> FindAllSubstringIndexes(string text, string substring)
    {
        List<int> indexes = new List<int>();

        int index = 0;
        while ((index = text.IndexOf(substring, index)) != -1)
        {
            indexes.Add(index);
            index += substring.Length;
        }

        return indexes;
    }
}
