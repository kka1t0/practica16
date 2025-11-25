using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace practica16
{
    internal class Score
    {
        private int math;
        private int russian;
        private int physics;

        public int this[string subject]
        {
            get
            {
                return subject switch
                {
                    "Математика" => math,
                    "Русский" => russian,
                    "Физика" => physics
                };
            }
            set
            {
                switch (subject)
                {
                    case "Математика":
                        math = value;
                        break;
                    case "Русский":
                        russian = value;
                        break;
                    case "Физика":
                        physics = value;
                        break;
                }
            }
        }

        public override string ToString()
        {
            return $"Математика: {math}, Русский: {russian}, Физика: {physics}";
        }
    }
}
