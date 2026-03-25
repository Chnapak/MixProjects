using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace SouboryProcvičování
{
    internal class SouboryProcvičováníII
    {
        public void RunInput()
        {
            FormatPeople();
            FormatNumbers();
        }
        public void FormatPeople()
        {

        }
        public void FormatNumbers()
        {
            var numberdata = GetNumberData();
            Console.WriteLine(numberdata.Sum());
            Console.WriteLine(numberdata.Average());
            Console.WriteLine(numberdata.Max());
            Console.WriteLine(numberdata.Min());
        }
        public int[] GetNumberData()
        {
            string[] content = File.ReadAllLines("./../../../number.txt");
            int[] data = new int[content.Length];

            for (int i = 0; i < content.Length; i++) 
            {
                data[i] = ToInt(content[i]);
            }

            return data;
        }

        public int ToInt(string s)
        {
            if (int.TryParse(s, out int result))
            {
                return result;
            }
            return 0;
        }
    }
}
