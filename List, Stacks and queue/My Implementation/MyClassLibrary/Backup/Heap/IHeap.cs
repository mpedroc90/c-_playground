using System;
using System.Collections.Generic;
using System.Text;

namespace Proyecto
{
    interface IHeap<T> : IMyCollections<T>
    {
        void Insert(T item);
        T First { get; }
        T RemoveFirst();
        void RemoveLast();

    }
}
