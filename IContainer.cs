using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _20250904_InterfacesDemo
{
    // interface definition - оголошення контракту!!!
    //public interface IContainer
    //{
    //    object this[int index] { get; set; }

    //    int Size { get; }
    //}

    public interface IContainer<T>
    {
        T this[int index] { get; set; }

        int Size { get; }
    }
}
