using System;
using System.Collections.Generic;
using System.IO.Compression;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace DictonaryProcuder
{
    internal class App
    {
        public string zipFilePath = "./file.zip";
        public string extractPath = "extract.zip";
        public void Run()
        {
            StreamWriter sw = new StreamWriter("wordlist.txt");
            int amountOfChars = 5;
            int repeated = 5;
            Recursive(amountOfChars, repeated, "", sw);
            
        }

        public void Recursive(int amountOfChars, int repeated, string combination, StreamWriter sw)
        {
            if (amountOfChars != 0)
            {
                for (int i = 0; i < 126 - 32; i++)
                {
                    Recursive(amountOfChars - 1, repeated, combination+Convert.ToChar(i+32), sw);
                }
            }
            else
            {
                sw.WriteLine(combination);
                //Test(combination);
            }
        }

        public void Test(string password)
        {
            
            try
            {
                using (Ionic.Zip.ZipFile zip = Ionic.Zip.ZipFile.Read(zipFilePath))
                {
                    zip.Password = password;
                    zip.ExtractAll(extractPath, Ionic.Zip.ExtractExistingFileAction.DoNotOverwrite);
                    Console.WriteLine($"Successfully extracted with password: {password}");
                }
            }
            catch (Ionic.Zip.BadPasswordException)
            {
                //Console.WriteLine($"Failed to extract with password: {password}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"An error occurred: {ex.Message} for password {password}");
            }
        }
    }
}
