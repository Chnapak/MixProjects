namespace ThreeWords
{
    public class ThreeWordsApp
    {
        public void Run()
        {
            string first;
            string second;
            string third;

            bool running = true;
            while (running == true)
            {
                Console.WriteLine("Zadej tři slova:");
                first = Console.ReadLine();
                if (first != "exit")
                {
                    second = Console.ReadLine();
                    if (second != "exit")
                    {
                        third = Console.ReadLine();
                        if (third != "exit")
                        {
                            Console.WriteLine(third);
                            Console.WriteLine(second);
                            Console.WriteLine(first);
                            Console.WriteLine("");
                            break;
                        }
                        running = false;
                        break;
                    }
                    running = false;
                    break;
                }
                else
                {
                    running = false;
                }
            }
        }
    }
}
