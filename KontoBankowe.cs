using System;
using System.Collections.Generic;
using System.Text;

namespace Bank
{
    internal class KontoBankowe
    {
        private decimal _saldo;
        
        public decimal Saldo
        {
            get { return _saldo; }
            private set { _saldo = value; }
        }

        private readonly List<decimal> _historiaWplat = new List<decimal>();

        public void Wplac(decimal kwota)
        {
            Saldo += kwota;
            _historiaWplat.Add(kwota);
        }

        public string PobierzHistorie()
        {
            if (_historiaWplat.Count == 0)
            {
                return "Liczba wpłat: 0 (brak wpłaty)";
            }

            return $"Liczna wpłat: {_historiaWplat.Count} | Kwoty: {string.Join(", ", _historiaWplat)}";
        }

        public string StanKonta()
        {
            return "Saldo: " + _saldo;
        }

        private static int _licznikKont = 0;
        private readonly string _numer;

        public KontoBankowe()
        {
            _licznikKont++;
            _numer = "KONTO-" + _licznikKont;
        }

        public string Numer
        {
            get { return _numer; }
        }
        public bool Wyplac(decimal kwota)
        {
            if (kwota <= 0 || kwota > _saldo)
            {
                return false;
            }

            _saldo -= kwota;
            return true;
        }

        public decimal SumaWplat()
        {
            decimal suma = 0;
            foreach (decimal kwota in _historiaWplat)
            {
                suma += kwota;
            }
            return suma;
        }

        public decimal NajwiekszaWplata()
        {
            if (_historiaWplat.Count == 0)
            {
                return 0;
            }
        
            decimal max = _historiaWplat[0];
            foreach (decimal kwota in _historiaWplat)
            {
                if (kwota > max)
                {
                    max = kwota;
                }
            }
            return max;
        }
    }
}
