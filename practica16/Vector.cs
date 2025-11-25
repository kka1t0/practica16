using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace practica16
{
    internal class Vector
    {
        private double[] data;

        public Vector(params double[] values)
        {
            data = values;
        }

        public double this[int index]
        {
            get => data[index];
            set => data[index] = value;
        }

        public static double operator *(Vector v1, Vector v2)
        {
            double result = 0;
            for (int i = 0; i < v1.data.Length; i++)
            {
                result += v1.data[i] * v2.data[i];
            }
            return result;
        }

        public override string ToString()
        {
            return $"[{string.Join(", ", data)}]";
        }
    }
}
