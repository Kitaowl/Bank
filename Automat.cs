using System;
using System.Collections.Generic;
using System.Text;
using System.Globalization;

namespace Bank
{
    internal class Automat
    {
        private readonly Dictionary<decimal, int> _iloscMonet = new Dictionary<decimal, int>();
        private readonly Dictionary<decimal, int> _maxPojemnosc = new Dictionary<decimal, int>();
        public static readonly decimal[] _przyjmowaneMonety = new decimal[] { 5, 2, 1, 0.5m, 0.2m, 0.1m };

        private const int DomyslnaPojemnosc = 10;

        public Automat()
        {
            foreach (decimal nominal in _przyjmowaneMonety)
            {
                _iloscMonet[nominal] = 0;
                _maxPojemnosc[nominal] = DomyslnaPojemnosc;
            }
        }

        public void WrzucMonete(KontoBankowe konto, string moneta)
        {
            string monetaUjednoliconyZapis = moneta.Replace(",", ".");
            bool czyUdanyParse = decimal.TryParse(monetaUjednoliconyZapis, NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture, out decimal wartoscMonety);

            if (!czyUdanyParse)
            {
                Console.WriteLine("Nieudany odczyt monety.");
                return;
            }

            bool czyPrzyjeta = false;

            foreach (decimal nominal in _przyjmowaneMonety)
            {
                if (wartoscMonety == nominal)
                {
                    if (_iloscMonet[nominal] >= _maxPojemnosc[nominal])
                    {
                        Console.WriteLine($"Brak miejsca na monetę {nominal} zł. Moneta zwrócona.");
                        return;
                    }
                    konto.Wplac(nominal);
                    _iloscMonet[nominal]++;
                    Console.WriteLine("Moneta przyjęta: " + nominal);
                    czyPrzyjeta = true;
                }
            }

            if (!czyPrzyjeta)
            {
                Console.WriteLine("Takiej monety nie znam.");
            }
        }

        public void PokazMonety()
        {
            decimal sumaWszystkich = 0;
            Console.WriteLine("Stan monet w automacie:");
            foreach (var kvp in _iloscMonet)
            {
                Console.WriteLine($"Nominał {kvp.Key} zł: {kvp.Value} szt.");
                sumaWszystkich += kvp.Key * kvp.Value;
            }
            Console.WriteLine($"Łączna wartość wszystkich monet: {sumaWszystkich} zł");
        }

        public void WrzucMonety(KontoBankowe konto, string ciagMonet)
        {
            string[] monety = ciagMonet.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            int przyjeteSztuki = 0;
            int zwroconeSztuki = 0;
            decimal sumaPrzyjetych = 0;

            foreach (string moneta in monety)
            {
                string monetaUjednoliconyZapis = moneta.Replace(",", ".");
                bool czyUdanyParse = decimal.TryParse(monetaUjednoliconyZapis, NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture, out decimal wartoscMonety);

                if (!czyUdanyParse)
                {
                    zwroconeSztuki++;
                    continue;
                }

                bool czyZnanyNominal = false;
                foreach (decimal nominal in _przyjmowaneMonety)
                {
                    if (wartoscMonety == nominal)
                    {
                        czyZnanyNominal = true;
                        if (_iloscMonet[nominal] < _maxPojemnosc[nominal])
                        {
                            _iloscMonet[nominal]++;
                            przyjeteSztuki++;
                            sumaPrzyjetych += nominal;
                        }
                        else
                        {
                            Console.WriteLine($"Brak miejsca na monetę {nominal} zł – moneta zwrócona.");
                            zwroconeSztuki++;
                        }
                        break;
                    }
                }

                if (!czyZnanyNominal)
                {
                    zwroconeSztuki++;
                }
            }

            if (sumaPrzyjetych > 0)
            {
                konto.Wplac(sumaPrzyjetych);
            }

            Console.WriteLine($"Wrzuceno ciąg: \"{ciagMonet}\" -> Przyjęto monet: {przyjeteSztuki}, Zwrócono monet: {zwroconeSztuki}");
        }
    }
}