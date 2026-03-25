using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Kasiopea2024
{
    public class UlohaB
    {
        public void Run()
        {
            StreamReader r = new StreamReader("./B-tezky.txt");
            using (StreamWriter w = new StreamWriter("./outputA.txt", false))
            {

                int t = SafelyConvertToInt(r.ReadLine());
                for (int i = 0; i < t; i++)
                {
                    string n = r.ReadLine();
                    string book = r.ReadLine();
                    string[] books = (book).Split("");

                    while (book[0] == '_')
                    {
                        book = book.Substring(1);
                    }

                    while (book[book.Length - 1] == '_')
                    {
                        book = book.Substring(0, book.Length-1);
                    }

                    book = book.Replace("K", "");
                    int counter = book.Length;

                    Console.WriteLine(counter);
                    w.WriteLine(counter);
                }
            }
        }
        public int SafelyConvertToInt(string s)
        {
            if (int.TryParse(s, out int n))
            {
                return n;
            }
            else return 0;
        }
    }
}
