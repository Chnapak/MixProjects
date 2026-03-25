using System.IO;

namespace CheckForDuplicates
{
    internal class Program
    {
        static void Main(string[] args)
        {
            using (StreamReader sr = new StreamReader("input.txt"))
            {
                bool found = false;
                string[] Songs = new string[0];

                while (true)
                {
                    found = false;

                    string input = sr.ReadLine()!;
                    input.Trim();

                    for (int i = 0; i < Songs.Length; i++)
                    {
                        if (Songs[i] == input)
                        {
                            Console.WriteLine("PISNICKA UZ JE V PLAYLISTU #" + (i + 1) + " a #" + (Songs.Length + 1));
                            Console.WriteLine("Chces nechat (Y/N)");
                            string answer = Console.ReadLine()!.ToLower();
                            if (answer == "n")
                            {
                                found = true;
                            }
                        }
                    }

                    if (!found)
                    {
                        Array.Resize(ref Songs, Songs.Length + 1);
                        Songs[Songs.Length - 1] = input;
                    }
                }
            }
            
        }
    }
}