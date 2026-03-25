namespace Sentences
{
    public class BankomatApp
    {
        public void Run()
        {
            int bankomat = 1000;
            int change;
            while (true)
            {
                Console.WriteLine("Withdraw or deposit: ");
                change = SafelyConvertToInt(Console.ReadLine());
                if (change + bankomat < 0 || change + bankomat == 10000)
                {
                    Console.WriteLine("Not possible!");
                    continue;
                }
                else if (change == 0)
                {
                    Console.WriteLine(0);
                    break;
                }
                Console.WriteLine(change+bankomat);
                bankomat += change;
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
    }
}
