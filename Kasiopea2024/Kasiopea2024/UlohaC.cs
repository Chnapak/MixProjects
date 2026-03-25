using System.Collections.Immutable;
using System.IO;

namespace Kasiopea2024
{
    public class UlohaC
    {
        public void Run() 
        {
            StreamReader r = new StreamReader("./C-tezky.txt");
            using (StreamWriter w = new StreamWriter("./outputC.txt", false))
            {

                string t = r.ReadLine();
                for (int i = 0; i < SafelyConvertToInt(t); i++)
                {
                    int n = SafelyConvertToInt(r.ReadLine());
                    string ballsLine = r.ReadLine();
                    string[] balls = ballsLine.Split(" ");
                    Array.Sort(balls);
                    
                    int max = 1;
                    int counter = 1;
                    string remember = balls[0];

                    for (int j = 1; j < balls.Length; j++)
                    {
                        if (balls[j] == remember)
                        {
                            counter++;
                        } 
                        else
                        {
                            remember = balls[j];
                            counter = 1;
                        }

                        if (counter >= max)
                        {
                            max = counter;
                        }
                    }
                    Console.WriteLine(max);
                    w.WriteLine(max);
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
