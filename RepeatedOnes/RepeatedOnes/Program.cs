namespace RepeatedOnes
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int known = 45; // Vím, že n=45 je řešení => je zbytečné hledat n>45
            int[] digits = new int[known]; // Vytvoří seznam cifer, ale v opačném pořadí. Místo na 45 cifer, víc nepotřebujeme.
            // Zatím digits je: ...00000

            for (int i = 1; i <= known; i++) // Opakování 45 krát
            {
                Console.Write($"f({i}): ");
                for (int j = 0; j < i; j++) // Přidá i-tý člen: 1, 11, 111, 1111...
                {
                    digits[j] += 1; // Přidá jedna ke každé cifře 
                }

                for (int j = 0; j < known; j++)
                {
                    // Projde, jestli někde není v cifře dvě cifry.
                    if (digits[j] >= 10)
                    {
                        digits[j] -= 10;
                        digits[j+1] += 1;

                        // Odečte desítku z špatně napsané cifry a napíše ji o cifru víš.
                    }
                }

                for (int j = known; j > 0; j--) 
                {
                    Console.Write(digits[j-1]); // Vypíše cifry
                }

                if ((digits[0] == 5 || digits[0] == 0) && (digits.Sum() % 9 == 0))
                {
                    // Podmínka dělitelnosti 45 ^^^^^
                    Console.WriteLine(" je dělitelné 45");
                }
                else
                {
                    Console.WriteLine(" není dělitelné 45");
                }
            }
        }
    }
}
