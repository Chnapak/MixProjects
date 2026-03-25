namespace WallsApp
{
    internal class WallsAppProgram
    {
        public void Run()
        {
            bool programIsTurnedOn = true;

            while (programIsTurnedOn)
            {
                bool proceed = true;
                double[] inputs = new double[0];
                double sum = 0;

                Console.WriteLine("Zadej rozměry (Dva inputy na plochu):" );
                while (proceed)
                {   
                    string input = Console.ReadLine();

                    if (input == "exit")
                    {
                        programIsTurnedOn = false;
                        break;
                    }
                    else if (input == "0")
                    {
                        if (inputs.Length % 2 != 0)
                        {
                            Console.WriteLine("Chybí ti jeden rozměr.");
                        }
                        else
                        {
                            for (int i = 0; i <= inputs.Length / 2; i += 2)
                            {
                                sum += inputs[i] * inputs[i + 1];
                            }

                            Console.WriteLine("Celkem plochy: " + sum + " m^2");
                            Console.WriteLine("Zadej vydatnost");
                            string[] inputOfPaint = Console.ReadLine().Split(" - ");

                             if (inputOfPaint.Length > 2)
                             {
                                continue;
                             }

                            if (inputOfPaint.Length == 1)
                            {
                                Console.WriteLine($"Potřebuješ {sum/ SafelyConvertToInt(inputOfPaint[0])} kg");
                            }
                            else
                            {
                                Console.WriteLine($"Potřebuješ {sum/SafelyConvertToInt(inputOfPaint[0])} až {sum/ SafelyConvertToInt(inputOfPaint[1])} kg");
                            }
                            // VYPOČET MATĚJI NEZAPOMEŇ
                        }
                    }
                    else if (SafelyConvertToInt(input) > 0)
                    {
                        Array.Resize(ref inputs, inputs.Length + 1);
                        inputs[inputs.Length - 1] = SafelyConvertToInt(input);
                    }
                    else
                    {
                        Console.WriteLine("Nevalidní hodnota!!");
                    }
                }
            }
        }
        public double SafelyConvertToInt(string s)
        {
            if (double.TryParse(s, out double result))
            {
                return result;
            }
            return -1;
        }
    }
}
