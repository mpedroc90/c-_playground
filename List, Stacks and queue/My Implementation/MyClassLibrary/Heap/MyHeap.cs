using System;
using System.Collections.Generic;
using System.Text;

namespace Proyecto
{
    public abstract class MyHeap<T> : MyCollection<T>,IHeap<T>
    {
        #region Miembros de IHeap<T>

        public abstract void Insert(T item);
        public abstract T First
        {
            get;
        }
        public abstract T RemoveFirst();
        public abstract void RemoveLast();

        #endregion

        #region Miembros de ICollection<T>

        public override void Add(T item) { Insert(item); }
        public override bool Contains(T item)
        {
            int pos = -1;
            int i = 0;
            foreach (T listHeap in this)
            {
                if (listHeap.Equals(item))
                    pos = i;
                i++;

            }

            return pos != -1;

        }
        #endregion

    }
}
