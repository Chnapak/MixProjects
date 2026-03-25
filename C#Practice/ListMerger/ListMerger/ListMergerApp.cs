using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ListMerger
{
    internal class ListMergerApp
    {
        public void Run()
        {
            int[] digits = { 9,9,9};

            digits[digits.Length - 1] += 2;

            for (int i = 1; i < digits.Length; i++)
            {

                if (digits[digits.Length - i] >= 10)
                {
                    digits[digits.Length - (i + 1)] += 1;
                    digits[digits.Length - i] -= 10;
                }
            }

            if (digits[0] >= 10)
            {
                int[] moreDigits = new int[digits.Length+1];
                moreDigits[0] = 1;
                moreDigits[1] = digits[0] - 10;

                for (int i = 2; i <= digits.Length; i++)
                {
                    moreDigits[i] = digits[i - 1];
                }

                foreach (int digit in moreDigits)
                {
                    Console.WriteLine(digit);
                }
                
            }
        }
    }
}
