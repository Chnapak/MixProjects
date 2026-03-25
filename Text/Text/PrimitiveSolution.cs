namespace Text
{
    public class TextApp
    {
        public void Test() {
            string first = Console.ReadLine();
            string second = Console.ReadLine();
            if (first.Length > second.Length){
                Console.WriteLine(first.ToUpper() + second.ToLower());
            }
            else
            {
                Console.WriteLine(second.ToUpper() + first.ToLower());
            }
            
        }
    }
}
