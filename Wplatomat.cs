using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using Bank;

namespace Bank_etap_pierwszy
{
    internal class Wplatomat
    {
        private readonly Dictionary<decimal, int> _przyjeteMonety = new Dictionary<decimal, int>();

        public Wplatomat()
        {
            foreach (decimal nominal in Automat._przyjmowaneMonety)
            {
                _przyjeteMonety[nominal] = 0;
            }
        }

        public void WplacGotowke(KontoBankowe konto, decimal kwota)
        {
            if (konto == null)
            {
                Console.WriteLine("Błąd wpłatomatu: brak konta.");
                return;
            }

            if (kwota <= 0)
            {
                Console.WriteLine("Wpłatomat: kwota wpłaty musi być większa od zera.");
                return;
            }

            konto.Wplac(kwota);
            Console.WriteLine($"Wpłatomat: wpłacono {kwota} zł na konto {konto.Numer}.");
        }

        public void WplacMonety(KontoBankowe konto, string ciagMonet)
        {
            if (konto == null)
            {
                Console.WriteLine("Błąd wpłatomatu: brak konta.");
                return;
            }

            string[] elementy = ciagMonet.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            int przyjete = 0;
            int odrzucone = 0;
            decimal suma = 0;

            foreach (string element in elementy)
            {
                string ujednolicony = element.Replace(',', '.');
                bool ok = decimal.TryParse(
                    ujednolicony,
                    NumberStyles.AllowDecimalPoint,
                    CultureInfo.InvariantCulture,
                    out decimal wartosc
                );

                if (!ok || Array.IndexOf(Automat._przyjmowaneMonety, wartosc) == -1)
                {
                    odrzucone++;
                    continue;
                }

                _przyjeteMonety[wartosc]++;
                przyjete++;
                suma += wartosc;
            }

            if (suma > 0)
            {
                konto.Wplac(suma);
            }

            Console.WriteLine($"Wpłatomat: przyjęto {przyjete} monet ({suma} zł), odrzucono: {odrzucone}.");
        }

        public void PokazStatystyki()
        {
            decimal suma = 0;
            Console.WriteLine("Monety przyjęte przez wpłatomat:");
            foreach (var kvp in _przyjeteMonety)
            {
                Console.WriteLine($"- Nominał {kvp.Key} zł: {kvp.Value} szt.");
                suma += kvp.Key * kvp.Value;
            }
            Console.WriteLine($"Łączna suma monet przyjętych we wpłatomacie: {suma} zł");
        }
    }
}