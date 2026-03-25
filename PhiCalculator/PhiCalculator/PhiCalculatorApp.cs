namespace PhiCalculator
{
    public class PhiCalculatorApp
    {
        public void Run()
        {
            int acc = Accuracy();
            double  newInt = 1;
            double oldInt = 1;
            for (int i = 0; i < acc; i++)
            {
                if(newInt >= oldInt)
                {
                    oldInt = newInt + oldInt;
                }
                else
                {
                    newInt = newInt + oldInt;
                }
            }
            Console.WriteLine("Phi 1 = " + (newInt/oldInt));
            Console.WriteLine("Phi 2 = " + (oldInt / newInt));
            Console.WriteLine(newInt + " " + oldInt);
        }
        public int Accuracy()
        {
            Console.WriteLine("Kolikrát chceš aby program sčítal?");
            return SafelyConvertToInt(Console.ReadLine());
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
