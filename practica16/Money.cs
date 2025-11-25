using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace practica16
{
    internal class Money
    {
        public int Rubles { get; set; }
        public int Kopeks { get; set; }

        public Money(int rubles, int kopeks)
        {
            Rubles = rubles;
            Kopeks = kopeks;
        }

        public static Money operator +(Money m1, Money m2)
        {
            int totalKopeks = m1.Kopeks + m2.Kopeks;
            int rubles = m1.Rubles + m2.Rubles + totalKopeks / 100;
            int kopeks = totalKopeks % 100;
            return new Money(rubles, kopeks);
        }

        public static bool operator ==(Money m1, Money m2)
        {
            return m1.Rubles == m2.Rubles && m1.Kopeks == m2.Kopeks;
        }

        public static bool operator !=(Money m1, Money m2)
        {
            return !(m1 == m2);
        }

        public override string ToString()
        {
            return $"{Rubles} руб {Kopeks} коп";
        }
    }
}
