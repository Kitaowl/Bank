using Bank;
using Bank_etap_pierwszy;

namespace Bank
{
    internal class Program
    {
        static void Main(string[] args)
        {
            KontoBankowe kontoBankowe = new KontoBankowe();
            Automat automat = new Automat();

            automat.WrzucMonety(kontoBankowe, "5 2 1 0.5 0.2 abc 3");

            string spamMonet = "";
            for (int i = 0; i < 15; i++) spamMonet += "5 ";
            automat.WrzucMonety(kontoBankowe, spamMonet.Trim());

            Console.WriteLine();    
            Console.WriteLine(kontoBankowe.StanKonta());
            Console.WriteLine("Historia wpłat: " + kontoBankowe.PobierzHistorie());
            Console.WriteLine("Numer konta: " + kontoBankowe.Numer);
            automat.PokazMonety();

            KontoBankowe drugieKonto = new KontoBankowe();
            Console.WriteLine("Numer drugiego konta: " + drugieKonto.Numer);

            Bankomat bankomat = new Bankomat();
            bankomat.ZaladujMonety(5, 4);
            bankomat.ZaladujMonety(2, 5);

            bankomat.Wyplac(kontoBankowe, 12);
            bankomat.Wyplac(kontoBankowe, 999);
            bankomat.Wyplac(kontoBankowe, 3);

            Console.WriteLine(kontoBankowe.StanKonta());
            bankomat.PokazMonety();
        }
    }
}