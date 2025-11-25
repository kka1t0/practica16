using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace practica16
{
    internal class Time
    {
        private int hours;
        private int minutes;
        private int seconds;

        public Time(int hours, int minutes, int seconds)
        {
            this.hours = hours;
            this.minutes = minutes;
            this.seconds = seconds;
        }

        public static bool operator >(Time t1, Time t2)
        {
            if (t1.hours != t2.hours) return t1.hours > t2.hours;
            if (t1.minutes != t2.minutes) return t1.minutes > t2.minutes;
            return t1.seconds > t2.seconds;
        }

        public static bool operator <(Time t1, Time t2)
        {
            return !(t1 > t2) && !(t1.hours == t2.hours && t1.minutes == t2.minutes && t1.seconds == t2.seconds);
        }

        public int this[int index]
        {
            get
            {
                return index switch
                {
                    0 => hours,
                    1 => minutes,
                    2 => seconds
                };
            }
            set
            {
                switch (index)
                {
                    case 0: hours = value; break;
                    case 1: minutes = value; break;
                    case 2: seconds = value; break;
                }
            }
        }
        public override string ToString()
        {
            return $"{hours:D2}:{minutes:D2}:{seconds:D2}";
        }
    }
}