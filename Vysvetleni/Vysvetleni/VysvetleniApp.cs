namespace Vysvetleni
{
    public class VysvetleniApp
    {
        public void Run()
        {
            Console.WriteLine("Zadej first:");
            string first = Console.ReadLine();
            Console.WriteLine("Zadej second:");
            string second = Console.ReadLine();
            if (first.Length >= second.Length) {
                Console.WriteLine(first.ToUpper() + second.ToLower());
            }
            else{
                Console.WriteLine(second.ToUpper() + first.ToLower());
            }
        }
    }
}
