namespace StringWriter
{
    public class StringWriterApp
    {
        public void Run()
        {
            string memor = "";
            bool procceed = true;
            int counter = 0;
            while (procceed)
            {
                Console.WriteLine("Zadej slovo:");
                string add = Console.ReadLine();

                if (add != ":q")
                {
                    if(memor != null)
                    {
                        Console.WriteLine(memor + " " + add);
                        memor = Sentence(memor, add);
                        counter++;
                        continue;
                    }

                    memor = add; 
                    counter++;
                }
                else if (add == null)
                {
                    continue;
                }
                else
                {
                    Console.WriteLine(counter);
                    break;
                }
            }
        }
        public string Sentence(string a, string b)
        {
            return (a + " " + b);
        }
    }
}
