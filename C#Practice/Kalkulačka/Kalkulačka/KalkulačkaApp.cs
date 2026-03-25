namespace Kalkulacka
{
    public class KalkulačkaApp
    {
        public void Calculator()
        {
           bool proceed = true;

            while (proceed)
            {
                Console.WriteLine("Zadej operaci: (add, sub, mul, div)");
                string op = Console.ReadLine();

                if (op != "exit")
                {

                    if (op.Length != 3)
                    {
                        Calculator();
                    }

                    Console.WriteLine("Zadej číslo:");
                    int first = SafelyConvertToInt(Console.ReadLine());
                    Console.WriteLine("Zadej číslo:");
                    int second = SafelyConvertToInt(Console.ReadLine());

                    ProcessUserInput(op, first, second); ;
                }
                else
                {
                   break;
                }
            }
        }

        public int SafelyConvertToInt(string input)
        {
            if (int.TryParse(input, out int result))
            {
                return result;
            }
            else
            {
                return 0;
            }
        }

        public void ProcessUserInput(string op, int cislo1, int cislo2)
        {
            if (op == "add")
            {
                Console.WriteLine(cislo1+cislo2);
            }
            else if (op == "sub")
            {
                Console.WriteLine(cislo1-cislo2);
            }
            else if (op == "mul")
            {
                Console.WriteLine(cislo1*cislo2);
            }
            else if (op == "div")
            {
                Console.WriteLine(cislo1/cislo2);
            }
            else
            {
                Console.WriteLine("Neplatná operace");
            }
        }
    }
}
