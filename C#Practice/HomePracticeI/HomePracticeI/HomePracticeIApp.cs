using System.ComponentModel;
using System.Security.Cryptography.X509Certificates;

namespace HomePracticeI
{
    public class HomePracticeIApp
    {
        public void PickApp()
        {
            string Option;
            int Choice;
            Console.WriteLine("Zvol program:");
            Console.WriteLine("1 => Porovnavani.");
            Console.WriteLine("2 => Scitani, nasobeni a porovnani.");
            Console.WriteLine("3 => Kalkulacka.");
            Choice = SafelyConvertInt(Console.ReadLine());

            if (Choice == 1)
            {
                Comparasion();
            }
            else if (Choice == 2)
            {
                OperationsAndComparasions();
            }
            else if (Choice == 3)
            {
                Calculator();
            }
            else
            {
                PickApp();
            }
        }
        public int SafelyConvertInt(string input)
        {
            if(int.TryParse(input, out int result))
            {
                return result;
            }
            else
            {
                return 0;
            }
        }
        public void Comparasion()
        {
            int firstComp;
            int secondComp;
            Console.WriteLine("Zadej first:");
            firstComp = SafelyConvertInt(Console.ReadLine());
            Console.WriteLine("Zadej second:");
            secondComp = SafelyConvertInt(Console.ReadLine());

            if (firstComp >= secondComp)
            {
                Console.WriteLine(firstComp);
            }
            else
            {
                Console.WriteLine(secondComp);
            }
            Console.WriteLine("Je vetsi.");
        }
        public void OperationsAndComparasions()
        {
            int firstOperations;
            int secondOperations;
            int thirdOperations;
            int fourthOperations;
            Console.WriteLine("Zadej first:");
            firstOperations = SafelyConvertInt(Console.ReadLine());
            Console.WriteLine("Zadej second:");
            secondOperations = SafelyConvertInt(Console.ReadLine());
            Console.WriteLine("Zadej third:");
            thirdOperations = SafelyConvertInt(Console.ReadLine());
            Console.WriteLine("Zadej fourth:");
            fourthOperations = SafelyConvertInt(Console.ReadLine());
            
            Console.WriteLine(firstOperations + " + " + secondOperations);
            Console.WriteLine(thirdOperations + " * " + fourthOperations);
            if ((firstOperations + secondOperations) >= (thirdOperations * fourthOperations))
            {
                Console.WriteLine(firstOperations + secondOperations);
            }
            else
            {
                Console.WriteLine(thirdOperations * fourthOperations);
            }
            Console.WriteLine("Je vetsi.");
        }
        public void Calculator()
        {
            int firstCalc;
            double secondCalc;
            string Operation;
            Console.WriteLine("Zadej first:");
            firstCalc = SafelyConvertInt(Console.ReadLine());
            Console.WriteLine("Zadej second:");
            secondCalc = SafelyConvertInt(Console.ReadLine());
            PrintDelimiter();
            Console.WriteLine("Vyber operaci:");
            Console.WriteLine("Add => +");
            Console.WriteLine("Sub => -");
            Console.WriteLine("Mul => *");
            Console.WriteLine("Div => /");
            Operation = Console.ReadLine().ToLower();
            if (Operation == "add")
            {
                Console.WriteLine(firstCalc + secondCalc);
            }
            else if (Operation == "sub")
            {
                Console.WriteLine(firstCalc - secondCalc);
            }
            else if (Operation == "mul")
            {
                Console.WriteLine(firstCalc * secondCalc);
            }
            else if (Operation == "div")
            {
                Console.WriteLine(firstCalc / secondCalc);
            }
            else
            {
                Calculator();
            }
            Console.WriteLine("Je vysledkem.");
        }
        public void PrintDelimiter()
        {
            Console.WriteLine("###############");
        }
    }
}
