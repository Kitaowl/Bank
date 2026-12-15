using Bank;
using System;
using System.Collections.Generic;
using System.Net.WebSockets;
using System.Reflection.Metadata.Ecma335;
using System.Security.Cryptography.X509Certificates;
using System.Text;

namespace Bank_etap_pierwszy
{
    internal class Bankomat
    {
        private readonly Dictionary<decimal, int> _pojemnik = new Dictionary<decimal, int>();

        public Bankomat()
        {
            foreach (decimal nominal in Automat._przyjmowaneMonety)
            {
                _pojemnik[nominal] = 0;
            }
        }

        public void ZaladujMonety(decimal nominal, int liczbaMonet)
        {
            if (!_pojemnik.ContainsKey(nominal))
            {
                Console.WriteLine($"Nieznany nominał: {nominal} zł.");
                return;
            }

            if (liczbaMonet <= 0)
            {
                Console.WriteLine("Nic nie zostało wrzucone.");
                return;
            }

            _pojemnik[nominal] += liczbaMonet;
            Console.WriteLine($"Załadowano {liczbaMonet} monet o nominale {nominal} zł.");
        }

        public void Wyplac(KontoBankowe konto, decimal kwota)
        {
            if (kwota <= 0)
            {
                Console.WriteLine("Odmowa wypłaty: kwota musi być większa od zera.");
                return;
            }

            if (konto.Saldo < kwota)
            {
                Console.WriteLine("Odmowa: niewystarcza środków na koncie.");
                return;
            }

            decimal pozostalo = kwota;
            Dictionary<decimal, int> doWydania = new Dictionary<decimal, int>();

            foreach (decimal nominal in Automat._przyjmowaneMonety)
            {
                int dostepne = _pojemnik[nominal];
                int potrzebne = (int)(pozostalo / nominal);
                int uzyte = Math.Min(potrzebne, dostepne);

                if (uzyte > 0)
                {
                    doWydania[nominal] = uzyte;
                    pozostalo = Math.Round(pozostalo - uzyte * nominal, 2);
                }
            }

            if (pozostalo != 0)
            {
                Console.WriteLine("Odmowa wypłaty: bankomat nie może wydać tej kwoty.");
                return;
            }

            if (!konto.Wyplac(kwota))
            {
                Console.WriteLine("Odmowa wypłaty: nie udało się pobrać środków z konta.");
                return;
            }

            Console.WriteLine($"Wypłacono {kwota} zł. Wydane monety:");
            foreach (var kvp in doWydania)
            {
                _pojemnik[kvp.Key] -= kvp.Value;
                Console.WriteLine($"- {kvp.Key} zł: {kvp.Value} szt.");
            }
        }

        public void PokazMonety()
        {
            decimal suma = 0;
            Console.WriteLine("Stan monet w bankomacie:");

            foreach (var kvp in _pojemnik)
            {
                Console.WriteLine($"Nominał {kvp.Key} zł: {kvp.Value} szt.");
                suma += kvp.Key * kvp.Value;
            }

            Console.WriteLine($"Łączna wartość monet w bankomacie: {suma} zł");
        }
    }
}