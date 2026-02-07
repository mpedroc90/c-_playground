using System;
using System.Collections.Generic;
using System.Text;

namespace MyList
{
    public abstract class MyList<T>:IList<T>
    {
        protected int count;

        /// <summary>
        /// built the object 
        /// </summary>
        public MyList()
        {
            count = 0;
        }

        #region Miembros de IList<T>


        /// <summary>
        /// return the index of an item in the list
        /// </summary>
        /// <param name="item">item to search</param>
        /// <returns>returns -1 if not find. </returns>
        public virtual int IndexOf(T item)
        {
            int i = 0;
            foreach (T var in this)
            {
                if (var.Equals(item))
                    return i;
                i++;
            }
            return -1;

        }

        public abstract void Insert(int index, T item);

        public abstract void RemoveAt(int index);

        public abstract T this[int index]
        {
            get ;
            
            set;
        }

        #endregion

        #region Miembros de ICollection<T>

        public  abstract void Add(T item);

        public abstract void Clear();

        /// <summary>
        /// Return true, if the data is searched in the list
        /// </summary>
        /// <param name="item">The item to find </param>
        /// <returns></returns>
        public virtual bool Contains(T item)
        {
            return IndexOf(item) != -1;
        }


        /// <summary>
        /// Copy the elements of the list to another list begining from an index
        /// </summary>
        /// <param name="array">array where the elements going to copy</param>
        /// <param name="arrayIndex">index where must begin the copy</param>
        public abstract void CopyTo(T[] array, int arrayIndex);

        
        /// <summary>
        /// return the count of item of a List
        /// </summary>
        public virtual int Count
        {
            get { return count; }
        }

        /// <summary>
        /// Return if the list is read only or not
        /// </summary>
        public virtual bool IsReadOnly
        {
            get { return false; }
        }
       
        /// <summary>
        /// Return if the array is full or not
        /// </summary>
        public virtual bool IsFull 
        {
            get { return false; }
        }

        /// <summary>
        /// Return if the sequency  array is empty or not
        /// </summary>
        public virtual bool IsEmpty
        {
            get { return count == 0; }
        }



        /// <summary>
        /// Remove an item of the list
        /// </summary>
        /// <param name="item">iten to remove</param>
        /// <returns>if can remove retuns true else false</returns>
        public virtual bool Remove(T item)
        {
            int aux = IndexOf(item);
            if (aux != -1)
                RemoveAt(aux);
            return aux != -1;
        }

        #endregion

        #region Miembros de IEnumerable<T>

        public abstract IEnumerator<T> GetEnumerator();
       
        #endregion

        #region Miembros de IEnumerable

        /// <summary>
        /// call an Iterator
        /// </summary>
        /// <returns>return an iterator</returns>
        System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }

        #endregion

       


      
        
            
        

       
    }
}
