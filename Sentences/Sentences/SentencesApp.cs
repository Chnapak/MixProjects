namespace Sentences
{
    public class SentencesApp
    {
        public void Run()
        {
            string Output = string.Empty;
            string userInput;
            int counter = 0;
            while (true)
            {
                Console.WriteLine("Zadej slovo:");
                userInput = Console.ReadLine();
                if (userInput != ":q")
                {
                    Output = userInput + " " + Output;
                    Console.WriteLine(Output);
                    counter++;
                }
                else
                {
                    Console.WriteLine("Počet: " + counter);
                    break;
                }
            }
        }
    }
}
