using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _20250904_InterfacesDemo
{
    public class DoubleContainer : IContainer<double>
    {
        private double[] _items = new double[] { 12.12, -3.1, 9.34 };


        public double this[int index]
        {
            get
            {
                // index validation

                return _items[index];    // boxing
            }
            set
            {
                //_items[index] = (double)value;    // ??? unboxing
                _items[index] = value;    // ??? unboxing
            }
        }

        public int Size
        {
            get
            {
                return _items.Length;
            }
        }
    }
}
