namespace ThreeWords
{
    public class TisicApp
    {
        public void Run()
        {
            int left = 1000;
            int amount = 0;

            while (left > 0)
            {
                Console.WriteLine("Zadej cislo:");
                int entered = SafelyConvertToInt(Console.ReadLine());
                if (entered != -1)
                {
                    if(entered > left)
                    {
                        Console.WriteLine("Moc velké číslo");
                        continue;
                    }
                    else
                    {
                        left = left - entered;
                        Console.WriteLine("Zbývá: " + left);
                    }
                    amount++;
                    if (left == 0)
                    {
                        Console.WriteLine("Počet: " + amount);
                    }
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
            else if (input == "exit")
            {
                return -1;
            }
            else
            {
                return 0;
            }
        }
    }
}
