using System.Globalization;

namespace MatOlymp;

public class Calculation
{
    public void Run()
    {
        Console.WriteLine("This program has been created to resolve a problem 1 from section B the Czech math olympiad of 2023/24.");
        while (true)
        {
            Console.WriteLine("Enter set of natural numbers devided by semicolon(s) - ;");

            string input = Console.ReadLine()!;
            input.Remove(' ');
            string[] elements_input = input.Split(';');

            int[] numbers = new int[elements_input.Length];

            for (int i = 0; i<elements_input.Length; i++)
            {
                if (SafelyConvertToInt(elements_input[i]) >= 0)
                {
                    numbers[i] = SafelyConvertToInt(elements_input[i]);
                }
                else
                {
                    Console.WriteLine("There seems to be an error, try again.");
                    break;
                }

                if (i == elements_input.Length - 1)
                {
                    var Set = new Set(numbers);
                    string divisor;

                    while (true)
                    {
                        Console.WriteLine("Enter a number which shall be the factor of the sum of a subset of the set entered.");

                        divisor = Console.ReadLine()!;

                        if (SafelyConvertToInt(divisor) >= 0)
                        {
                            break;
                        }
                    }

                    Console.WriteLine("--------- Characteristics of this set ---------");
                    Console.WriteLine("Number of elements:\t" + numbers.Length);
                    Console.WriteLine("Number of subsets:\t" + (2 ^ numbers.Length));

                    int divisablesubsets = 0;

                    for (int j = 1; j<= numbers.Length; j++)
                    {
                        Console.WriteLine($"Number of subsets of {j} elements divisible by {divisor}:\t" + FindAllSubsets(numbers, j, SafelyConvertToInt(divisor));
                    }
                }
            }
        }
    }

    public int FindAllSubsets(int[] numbers, int num_elements, int div)
    {
        int count = 0;


    }

    public int Factorial (int x)
    {
        int factorial = 1;

        for (int i = 1; i <= x; i++)
        {
            factorial = factorial * i;
        }

        return factorial;
    }
    public int SafelyConvertToInt(string s)
    {
        if (int.TryParse(s, out int result))
        {
            return result;
        }
        return -1;
    }
}

