namespace Palivo
{
    public class DojezdApp
    {
        public void Run()
        {
            Console.WriteLine("Zadej rozpočet: (Kč)");
            double rozpocet = SafelyConvertToInt(Console.ReadLine());
            Console.WriteLine("Zadej cenu paliva: (Kč/litr)");
            double cena = SafelyConvertToInt(Console.ReadLine());
            Console.WriteLine("Zadej objem paliva: (litr)");
            double objem = SafelyConvertToInt(Console.ReadLine());
            Console.WriteLine("Zadej spotřebu paliva: (litr/100 km)");
            double spotreba = SafelyConvertToInt(Console.ReadLine());
            Console.WriteLine("Zadej vzdálenost");
            double vzdalenost = SafelyConvertToInt(Console.ReadLine());

            if (objem<0||spotreba<0||vzdalenost<0||rozpocet<0||cena<0)
            {
                Console.WriteLine("Input musí být kladná či nulová čísla.");
                Run();
            }

            double maxVzdalenost = (objem / spotreba) * 100 + ((rozpocet/cena)/spotreba)*100;
            double dojezd = (objem / spotreba) * 100;

            if(vzdalenost<=dojezd)
            {
                Console.WriteLine("Tankuješ: 0 litrů" );
                Console.WriteLine("Zbyde: " + rozpocet + " Kc");
                Console.WriteLine("Max: " + maxVzdalenost + "km");
                Console.WriteLine("Dojedeš");
            }
            else
            {
                double zbytekCesty = vzdalenost - dojezd;
                double potrebnePalivo = (zbytekCesty / 100) * spotreba;

                if (potrebnePalivo*cena>=rozpocet)
                {
                    Console.WriteLine("Tankuješ: " + (rozpocet / cena) + " litrů");
                    Console.WriteLine("Zbyde: 0 Kč");
                    Console.WriteLine("Max: " + maxVzdalenost + " km");
                    Console.WriteLine("Nedojedeš");
                }
                else
                {
                    Console.WriteLine("Tankuješ: " + potrebnePalivo + " litrů");
                    Console.WriteLine("Zbyde: " + (rozpocet - potrebnePalivo / cena) + " Kč");
                    Console.WriteLine("Max: " + maxVzdalenost + " km");
                    Console.WriteLine("Dojedeš");
                }
            }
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
}
