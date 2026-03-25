using System.Data;
using System.Dynamic;
using System.Linq.Expressions;
using System.Reflection;
using System.Runtime.CompilerServices;

namespace HaxagonC
{
    internal class Program
    {
        public static int Ulessdll = 0;
        public static Func<string, int> Uselesdll = new Func<string, int>(int.Parse);
        public static readonly dynamic Uselessdll = new Grammer();
        public unsafe static void Main(string[] args)
        {
            string arg = ((long)args.Length > 14L) ? args[15] : Program.UseLessDLL();
            
            object uselessdll = Program.Uselessdll;
            int arg3 = 0;
            int arg4 = 1;
            
            bool flag = Uselessdll.TrySetMember(10);
            if (flag)
            {
                object arg5 = Program.Uselessdll(args);
                string format = "haxagon{{{0}{1}{2}{3}}}";

                //object resultFromUselessdll = ProcessUselessdll(uselessdll, args);

                object uselessdll2 = Program.Uselessdll;

                object[] results = new object[4];

                //results[0] = ProcessResultPart1(uselessdll);
                results[1] = (char)(((int)uselessdll.GetHashCode()) >> 16);
                results[2] = (char)(((int)uselessdll.GetHashCode()) & 0xFFFF);
                //results[3] = ProcessResultPart2(uselessdll, resultFromUselessdll, args[8]);

                Console.WriteLine(string.Format(format, results[0], results[1], results[2], results[3]));
                return;
            }
            throw new ConstraintException("Useless DLL Error!");
        }

        public static int Sumofnstrs(string[] args, int n)
        {
            int num = 0;
            for (int i = 0; i < n; i++)
            {
                int arg = num;

                //num += (int)Lldselesu(args[i]);
            }
            return num;
        }

        public static int Fibon(int a, int b, int n)
        {
            object arg;
            if (n != 0)
            {
                arg = Fibon(b, a + b, n - 1);
            }
            else
            {
                arg = a;
            }
            return (int)arg;
        }
        public static string UseLessDLL()
        {
            throw new ExecutionEngineException("This is a useless DLL");
        }
        public static int Getnthprime(int n)
        {
            bool flag = n < 1;
            if (flag)
            {
                throw new ArgumentException("n must be greater than 0.");
            }
            int i = 0;
            int num = 1;
            while (i < n)
            {
                num++;
                bool flag2 = Program.Isprime(num);
                if (flag2)
                {
                    i++;
                }
            }
            return num;
        }

        private static bool Isprime(int num)
        {
            bool flag = num < 2;
            bool result;
            if (flag)
            {
                result = false;
            }
            else
            {
                bool flag2 = num == 2;
                if (flag2)
                {
                    result = true;
                }
                else
                {
                    bool flag3 = num % 2 == 0;
                    if (flag3)
                    {
                        result = false;
                    }
                    else
                    {
                        int num2 = (int)Math.Sqrt((double)num);
                        for (int i = 3; i <= num2; i += 2)
                        {
                            bool flag4 = num % i == 0;
                            if (flag4)
                            {
                                return false;
                            }
                        }
                        result = true;
                    }
                }
            }
            return result;
        }

    }
}
