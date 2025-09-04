using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _20250904_InterfacesDemo
{
    public struct IntContainer : IContainer<int>
    {
        private int[] _items;

        public IntContainer(params int[] source)
        {
            _items = (int[])source.Clone();
            //_items = source;
        }

        public int this[int index] 
        {
            get
            { 
                // index validation
                return _items[index];    
            }
            set
            {
                //_items[index] = (int)value;    // ??? unboxing
                _items[index] = value;    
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

