using System;
using System.Collections.Generic;
using System.Text;
using MyList;




namespace MyStack
{
    public  abstract class MyStack<T>: IStack<T>
    {

        protected MyList<T> list;

        #region Miembros de IStack<T>

        public abstract T Pop();
        
        public abstract void Push(T item);


        public abstract T Peek
        {
            get;
        }
        
        public bool IsEmpty
        {
            get { return list.Count == 0; }
        }

        public virtual bool IsFull
        {
            get { return false; }
        }

        #endregion
       
        #region Miembros de ICollection<T>

        public virtual void Add(T item)
        {
            Push(item);
        }

        public virtual void Clear() 
        {
            list.Clear();
        }

        public virtual bool Contains(T item) 
        {
            return list.Contains(item);
        }
        
        public virtual void CopyTo(T[] array, int arrayIndex) 
        {
            if(array!=null){
                if (array.Length - arrayIndex >= Count)
                {
                    foreach (T var in this)
                        array[arrayIndex++] = var;
                }
                else
                    throw new ArgumentException("no existe espacio en el arreglo a partir de la posicion para copiar la lista");
            }else throw new ArgumentNullException("El Arreglo no debe ser nulo");
        }
             
        public virtual int Count
        {
            get { return list.Count;  }
        }

        public  virtual bool IsReadOnly
        {
            get { return false; }
        }

        public virtual bool Remove(T item)
        {
           return  list.Remove(item);
        }

        #endregion

        #region Miembros de IEnumerable<T>

        public abstract IEnumerator<T> GetEnumerator();

        #endregion

        #region Miembros de IEnumerable

        System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }

        #endregion

        
    }
}
