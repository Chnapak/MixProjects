using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PraSe
{
    public class Advent
    {
        public void Day10()
        {
            int counter = 0;

            for (int i = 1; i <= 1000000; i++)
            {
                if ((i % 1000) > (i % 1001)) 
                {
                    counter++;
                }
            }

            Console.WriteLine(counter);
        }
    }
}
