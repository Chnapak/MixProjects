namespace SecondTry
{
    public class SecondTryApp
    {
        public void Run()
        {
            Console.WriteLine("Zadej first:");
            string first = Console.ReadLine();
            Console.WriteLine("Zadej first:");
            string second = Console.ReadLine();

            if (first.Length >= second.Length){
                Console.WriteLine(first.ToUpper() + second.ToLower());
            }
            else{
                Console.WriteLine(second.ToUpper() + first.ToLower());
            }
        }
    }
}