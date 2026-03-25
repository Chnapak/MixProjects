using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SumOfToArrays
{
    internal class SplitArray
    {
        public void Run()
        {
            string input = "10/20/30/DETP;23/42/12/PAFG";


            string[] result = input.Split('/', ';');

            for (int i = 0; i<(result.Length/4); i++) 
            {
                Console.WriteLine(result[i*4]);
            }
        }
    }
}
