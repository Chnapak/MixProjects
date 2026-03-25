namespace SpanishHomework
{
    internal class App
    {
        public void Run()
        {
            //Input
            string link = "./ComprendiendolaCulturaHispana.txt";

            string[] lines = GetData(link);

            foreach (string line in lines)
            {
                if (line.Contains("isimo ")) {
                    Console.WriteLine(line);
                }
            }
        }

        public string[] GetData(string file) 
        {
            string[] data = File.ReadAllLines(file);

            return LookForPeriods(data);
        }

        public string[] LookForPeriods(string[] data)
        {
            List<string> senteces = new List<string>();

            foreach (string line in data)
            {
                string[] newArray = line.Split(". ");

                foreach (string sentece in newArray)
                {
                    senteces.Add(sentece);
                }
            }
            string[] output = senteces.ToArray();

            return output;
        }
    }
}
