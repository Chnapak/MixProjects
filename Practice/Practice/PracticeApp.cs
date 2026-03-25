using System.Security.Cryptography.X509Certificates;

namespace Practice
{
    public class PracticeApp
    {
        public void Run()
        {
            string a = Console.ReadLine();
            int b = SafelyConvertToInt(a);
            Console.WriteLine(b);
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
