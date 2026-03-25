using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RandomNumbersII
{
    internal class RandomNumbersII
    {
        public void Run()
        {

            var rand = new Random();
            bool proceed = true;

            while (proceed)
            {
                Console.Write("Počet vygenerovaných čísel: ");
                int amountToGenerate = SafelyConvertToInt(Console.ReadLine());

                int AmountOfOdds = 0;
                int AmountOfEvens = 0;

                int[] oddNumbers = new int[amountToGenerate];
                int[] evenNumbers = new int[amountToGenerate];

                for (int i = 0; i < amountToGenerate; i++)
                {
                    int generatedNumber = rand.Next(1, amountToGenerate);

                    if (generatedNumber % 2 == 0)
                    {
                        evenNumbers[AmountOfEvens] = generatedNumber;
                        AmountOfEvens++;
                    }
                    else
                    {
                        oddNumbers[AmountOfOdds] = generatedNumber;
                        AmountOfOdds++;
                    }
                }

                Array.Resize(ref oddNumbers, AmountOfOdds);
                Array.Resize(ref evenNumbers, AmountOfEvens);

                Console.Write("Licha cisla:");
                EvaluteArray(oddNumbers);
                Console.Write("Suda cisla:");
                EvaluteArray(evenNumbers);
            }
        }
        public void EvaluteArray(int[] array)
        {
            Console.Write(" pocet " + array.Length);
            Console.Write(" soucet " + array.Sum());
            Console.Write(" nejmensi " + array.Min());
            Console.WriteLine(" max " + array.Max());
            string outputMessage = string.Empty;
            for (int i = 0; i < array.Length; i++)
            {
                if (i != array.Length - 1)
                {
                    outputMessage += array[i] + ", ";
                }
                else
                {
                    outputMessage += array[i];
                }
            }
            Console.WriteLine(outputMessage);
        }
        public int SafelyConvertToInt(string s)
        {
            if (int.TryParse(s,out int value)) return value;
            return 0;
        }
    }
}
