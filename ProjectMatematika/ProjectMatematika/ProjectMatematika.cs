namespace ProjectMatematika
{
    public class ProjectMatematika
    {
        public void Run()
        {
            string inputNumber = Console.ReadLine()!;
            int baseNumber = SafelyConvertToInt(Console.ReadLine()!);

            int[] values = ValuesOfDigits(inputNumber, baseNumber);
            double inDecimal = InDecimal(values, baseNumber);
            Console.WriteLine(inDecimal);


        }
        public int[] ValuesOfDigits(string s, int b_ase)
        {
            char[] chars = { 'A', 'B', 'C', 'D', 'E', 'F', 'G', 'H', 'I', 'J', 'K', 'L', 'M', 'N', 'O', 'P', 'Q', 'R', 'S', 'T', 'U', 'V', 'W', 'X', 'Y', 'Z' };
            int[] values = new int[s.Length];

            for (int i = 0; i < s.Length; i++)
            {
                int digit = SafelyConvertToInt(s[i].ToString());

                if (Array.IndexOf(chars, s[i]) == -1)
                {
                    values[i] = digit;
                }
                else
                {
                    if (Array.IndexOf(chars, s[i]) + 10 < b_ase)
                    {
                        values[i] = Array.IndexOf(chars, s[i]) + 10;
                    }
                    else
                    {
                        Console.WriteLine("Neplatne cislo");
                        Run();
                    }
                }
            }

            return values;
        }
        public double InDecimal(int[] values, int baseNumber)
        {
            double sum = 0;

            for (int i = 0; i < values.Length; i++)
            {
                if (values[i] > baseNumber)
                {
                    Console.WriteLine("Neplatné číslo!");
                    Run();
                }

                sum += values[(values.Length - 1) - i] * Math.Pow(baseNumber, i);
            }

            return sum;
        }
        public int SafelyConvertToInt(string s)
        {
            if (int.TryParse(s, out int result))
            {
                return result;
            }
            return 0;
        }
    }
}
