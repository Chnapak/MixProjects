namespace Mocniny
{
    internal class MocninyApp
    {
        public void Run()
        {
            //HOTOVO
            string inputNumber = Console.ReadLine()!;
            int inputBase = SafelyConvertToInt(Console.ReadLine()!);
            double sum = 0;

            for (int i = 0; i < inputNumber.Length; i++)
            {
                int cifra = SafelyConvertToInt(inputNumber[(inputNumber.Length - 1) - i].ToString());
                double value = cifra * Math.Pow(inputBase, i);
                sum += value;
            }

            Console.WriteLine(sum);
        }
        public int SafelyConvertToInt(string s)
        {
            if (int.TryParse(s, out int result)){
                return result;
            }
            return 0;
        }
    }
}
