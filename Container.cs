using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _20250904_InterfacesDemo
{
    public class Container<T> : IContainer<T>
    {
        private T[] _items;

        public Container(params T[] items)
        {
            _items = (T[])items.Clone();
        }

        public T this[int index]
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
