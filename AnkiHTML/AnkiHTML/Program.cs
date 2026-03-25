namespace AnkiHTML;

using System;
using System.Drawing;
using System.IO;
using System.Reflection;
using System.Runtime.InteropServices.Marshalling;
using System.Security.AccessControl;

internal class Program
{
    static void Main(string[] args)
    {   
        using (var streamw = new StreamWriter($"ankiHTML.tsv"))
        {
            while (true)
            {
                Console.WriteLine("Choose wordtype:");
                Console.WriteLine("1) Nouns");
                Console.WriteLine("2) Adjectives");
                Console.WriteLine("3) Pronouns");
                Console.WriteLine("4) Numbers");
                Console.WriteLine("5) Verbs");
                Console.WriteLine("6) Adverb");
                Console.WriteLine("7) Prepositions");
                Console.WriteLine("8) Conjuction");
                Console.WriteLine("9) Particle");
                Console.WriteLine("10) Interjection");
                Console.WriteLine("-1) Exit");
                int type = SafelyConvertToInt(Console.ReadLine()!);
                Console.Clear();

                if (type == -1)
                {
                    break;
                }

                switch (type)
                {
                    default:
                        streamw.Write(GermanGeneral(type) + "\t");
                        streamw.Write(English(type) + "\t" + TagGenerator(type));
                        break;
                    case 1:
                        streamw.Write(GermanNoun() + "\t");
                        streamw.Write(English(type) + "\t" + "noun");
                        break;
                    case 2:
                        streamw.Write(GermanAdjective() + "\t");
                        streamw.Write(English(type) + "\t" + "adjective");
                        break;
                }
                streamw.Write('\n');
            }
        }
    }

    private static string GermanGeneral(int type)
    {
        throw new NotImplementedException();
    }

    private static string TagGenerator(int type)
    {
        throw new NotImplementedException();
    }

    private static string GermanAdjective()
    {
        Console.WriteLine("Enter base form of adjective: ");
        string pozitiv = (Console.ReadLine()!);
        string baseForm = string.Empty;
        string comperative = string.Empty;
        string superlative = string.Empty;

        Console.Clear();

        while (true) {
            Console.WriteLine("Is adjective regular or irregular: ");
            Console.WriteLine("r) regular");
            Console.WriteLine("i) irregular");
            string regularity = (Console.ReadLine()!);

            Console.Clear();

            if (regularity == "r")
            {
                while (true)
                {
                    Console.WriteLine("Is there an extra umlaut in the comperative form: ");
                    Console.WriteLine("a) ä");
                    Console.WriteLine("o) ö");
                    Console.WriteLine("u) ü");
                    Console.WriteLine("n) There isn't one");
                    string umlaut = (Console.ReadLine()!);
                    Console.Clear();

                    if (umlaut == "a")
                    {
                        baseForm = UmlautAdjectiveAdder("a", "ä", pozitiv);
                        break;
                    }
                    else if (umlaut == "o")
                    {
                        baseForm = UmlautAdjectiveAdder("o", "ö", pozitiv);
                        break;
                    }
                    else if (umlaut == "u")
                    {
                        baseForm = UmlautAdjectiveAdder("u", "ü", pozitiv);
                        break;
                    }
                    else if (umlaut == "n")
                    {
                        baseForm = pozitiv;
                        break;
                    }
                    else
                    {
                        continue;
                    }
                }

                comperative = baseForm;
                superlative = baseForm;

                if (comperative.EndsWith("el"))
                {
                    comperative = comperative.Replace("el", "l") + "er";
                }
                else if (comperative.EndsWith("er"))
                {
                    while (true)
                    {
                        Console.WriteLine("Is er replaced with r in the comperative form?");
                        Console.WriteLine("y) Yes");
                        Console.WriteLine("n) No");
                        string answer = (Console.ReadLine()!);

                        Console.Clear();

                        if (answer == "y")
                        {
                            comperative = comperative.Replace("er", "r") + "er";
                            break;
                        }
                        else if (answer == "n")
                        {
                            comperative = comperative + "er";
                            break;
                        }
                        else
                        {
                            continue;
                        }
                    }
                }
                else if (comperative.EndsWith("e"))
                {
                    comperative += "r";
                }
                else
                {
                    comperative += "er";
                }

                if (superlative.EndsWith("d") || superlative.EndsWith("t") || superlative.EndsWith("s") || superlative.EndsWith("ß") || superlative.EndsWith("z") || superlative.EndsWith("x"))
                {
                    superlative += "este";
                }
                else if (superlative.EndsWith("isch"))
                {
                    superlative += "ste";
                }
                else
                {
                    while (true)
                    {
                        Console.WriteLine("Does it end with este or ste?");
                        Console.WriteLine("e) este");
                        Console.WriteLine("s) ste");
                        string ending = (Console.ReadLine()!);

                        Console.Clear();

                        if (ending == "e")
                        {
                            superlative += "este";
                            break;
                        }
                        else if (ending == "s")
                        {
                            superlative += "ste";
                            break;
                        }
                        else
                        {
                            continue;
                        }
                    }
                }

                superlative = "am " + superlative;

                break;
            }
            else if (regularity == "i")
            {
                Console.WriteLine("Enter the comperative: ");
                comperative = Console.ReadLine()!;
                Console.Clear();
                Console.WriteLine("Enter the superlative: ");
                superlative = Console.ReadLine()!;
                Console.Clear();

                comperative = Highlight(comperative);
                superlative = Highlight(superlative);
                break;
            }
            else
            {
                continue;
            }
        }

        Console.WriteLine("Enter example (use <b> and </b> to bold the word): ");
        string example = Console.ReadLine()!;
        Console.Clear();

        return $"<div style=\"text-align: center;\">{pozitiv} ({comperative}, {superlative})</div><div style=\"text-align: center;\"><i>Adjektiv</i></div><div style=\"text-align: left;\">zum Beispiel: {example}</div>"; ;
    }

    private static string UmlautAdjectiveAdder(string letter, string umlaut, string pozitiv)
    {
        string[] parts = pozitiv.Split(letter);
        return parts[0] + Highlight(umlaut) + parts[1]; 
    }

    private static string GermanNoun()
    {
        string input = string.Empty;
        string color = string.Empty;
        string gender = string.Empty;
        string genitiveString = string.Empty;
        string pluralString = string.Empty;
        while (true)
        {

            Console.WriteLine("Choose gender:");
            Console.WriteLine("r) der");
            Console.WriteLine("e) die");
            Console.WriteLine("s) das");

            input = (Console.ReadLine()!);

            Console.Clear();

            if (input == "r")
            {
                gender = "der";
                color = "rgb(1, 158, 255);";
                break;
            }
            else if (input == "e")
            {
                gender = "die";
                color = "rgb(255, 0, 127);";
                break;
            }
            else if (input == "s")
            {
                gender = "das";
                color = "rgb(1, 158, 255);";
                break;
            }
            else
            {
                continue;
            }
        }

        while (true)
        {
            Console.WriteLine("Choose genetive ending:");
            Console.WriteLine("1) -(e)s");
            Console.WriteLine("2) -");
            Console.WriteLine("3) -(e)n");
            Console.WriteLine("4) Different");

            int genitive = SafelyConvertToInt(Console.ReadLine()!);

            Console.Clear();

            if (genitive == 1)
            {
                genitiveString = "-(e)s";
                break;
            }
            else if (genitive == 2)
            {
                genitiveString = "-";
                break;
            }
            else if (genitive == 3)
            {
                genitiveString = "-(e)n";
                break;
            }
            else if (genitive == 4)
            {
                Console.WriteLine("Input the genitive ending");
                string different = Console.ReadLine()!;
                genitiveString = Highlight(different);
                break;
            }
            else
            {
                continue;
            }
        }

        while (true)
        {
            Console.WriteLine("Choose genetive ending:");
            Console.WriteLine("10) -er");
            Console.WriteLine("11) -er and umlaut");
            Console.WriteLine("20) -e");
            Console.WriteLine("21) -e and umlaut");
            Console.WriteLine("3) -s");
            Console.WriteLine("4) -(e)n");
            Console.WriteLine("50) without");
            Console.WriteLine("51) umlaut");

            int plural = SafelyConvertToInt(Console.ReadLine()!);

            Console.Clear();

            if (plural % 10 == 1)
            {
                Console.WriteLine("Enter umlaut: ");
                string umlaut = Console.ReadLine()!;
                pluralString += Highlight(umlaut) + " ";
            }

            if (plural == 10 || plural == 11)
            {
                pluralString += "-er";
                break;
            }
            else if (plural == 20 || plural == 21)
            {
                pluralString += "-e";
                break;
            }
            else if (plural == 3)
            {
                pluralString += "-s";
                break;
            }
            else if (plural == 4)
            {
                pluralString += "-(e)n";
                break;
            }
            else if (plural == 50)
            {
                pluralString += "-";
                break;
            }
            else if (plural == 51)
            {
                break;
            }
            else
            {
                continue;
            }
        }

        Console.WriteLine("Enter the german word:");
        string word = Console.ReadLine()!;
        Console.Clear();

        Console.WriteLine("Enter example (use <b> and </b> to bold the word): ");
        string example = Console.ReadLine()!;
        Console.Clear();

        string output = $"<div style=\"text-align: center;\"><span style=\"color: {color}\">{gender}</span>{word} ({genitiveString}, {pluralString})</div><div style=\"text-align: center;\"><i>Namenwort</i></div><div style=\"text-align: left;\">zum Beispiel: {example}</div>";
        return output;
    }

    private static string English(int type)
    {
        string output = "<div style=\"text-align: center;\"><ol>";
        while (true)
        {
            Console.WriteLine("Enter a definition: ");
            Console.WriteLine("-1) Exit: ");

            string input = Console.ReadLine()!;
            Console.Clear();

            if (input == "-1")
            {
                output += "<br><i>";
                switch (type)
                {
                    case 1: 
                        output += "Noun"; 
                        break;
                    case 2:
                        output += "Adjective";
                        break;
                    case 3:
                        output += "Pronoun";
                        break;
                    case 4:
                        output += "Number";
                        break;
                    case 5:
                        output += "Verb";
                        break;
                     // Add the rest
                }

                output += "</i></li></ol></div>";
                return output;
            }

            output += $"<li style=\"text-align: center;\">{input}</li>";
        }
    }
    
    private static int SafelyConvertToInt(string s)
    {
        if (int.TryParse(s, out int result))
        {
            return result;
        }
        return 0;
    }

    private static string Highlight(string s)
    {
        return "<span style = \"background-color: rgb(170, 0, 0);\">" + s + "</span>";
    }
}
