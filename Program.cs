using System;
using Bank;
using Bank_etap_pierwszy;

namespace Bank
{
    internal class Program
    {
        static void Main(string[] args)
        {
            KontoBankowe konto = new KontoBankowe();
            Automat automat = new Automat();
            Bankomat bankomat = new Bankomat();
            Wplatomat wplatomat = new Wplatomat();

            automat.WrzucMonety(konto, "5 2 1 0.5");
            automat.WrzucMonete(konto, "2");
            automat.WrzucMonety(konto, "abc 999");

            wplatomat.WplacGotowke(konto, 20m);
            wplatomat.WplacMonety(konto, "1 0.5 0.2 zly");
            wplatomat.PokazStatystyki();

            bankomat.ZaladujMonety(5, 3);
            bankomat.ZaladujMonety(2, 3);
            bankomat.Wyplac(konto, 7);

            Console.WriteLine(konto.StanKonta());
            Console.WriteLine("Suma wpłat: " + konto.SumaWplat());

            Console.WriteLine("Największa wpłata: " + konto.NajwiekszaWplata());
            Console.WriteLine("Historia wpłat: " + konto.PobierzHistorie());

            KontoBankowe drugieKonto = new KontoBankowe();
            Console.WriteLine("Drugie konto -> " + drugieKonto.StanKonta()
                + ", suma wpłat: " + drugieKonto.SumaWplat()
                + ", max wpłata: " + drugieKonto.NajwiekszaWplata());
        }
    }
}