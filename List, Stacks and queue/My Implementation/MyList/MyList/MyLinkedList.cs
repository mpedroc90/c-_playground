using System;
using System.Collections.Generic;
using System.Text;

namespace MyList
{
    public  abstract class  MyLinkedList<T>:MyList<T>
    {

        protected  MyNode<T> First;
        protected  MyNode<T> Last;

        public MyLinkedList():base() 
        {
            First = Last = null;
        }

        public override T this[int index]
        {
            get
            {
                if (index >= 0 && index < count)
                {
                    int k = 0;
                    foreach (T var in this)
                    {
                        if (k == index)
                            return var;
                        k++;
                    }
                    return default(T);
                    
                }
                else throw new IndexOutOfRangeException("El Indice no se encuentra en el rango de la lista ");
            }
            set
            {
                if (index >= 0 && index < count)
                {
                    int k = 0;
                    MyNode<T> Current = First;
                    while (Current.Next != null && k<index )
                    {  Current = Current.Next; k++; }
                    Current.Data=value;

                }
                else
                    throw new IndexOutOfRangeException("El Indice no se encuentra en el rango de la lista ");
            }
        }
        

       

        /// <summary>
        /// Clear the list
        /// </summary>
        public override void Clear()
        {
            First = Last = null;
        }

        

        /// <summary>
        /// Pass throught item of the list
        /// </summary>
        /// <returns>return each one</returns>
        public override IEnumerator<T> GetEnumerator()
        {
            MyNode<T> Current = First;
            for (int i = 0; i < count; i++)
            {
                yield return Current.Data;
                Current = Current.Next;
            }
                
        }

        public override void CopyTo(T[] array, int arrayIndex)
        {
            if (array != null)
            {
                if (count- arrayIndex <= array.Length && arrayIndex >= 0 && arrayIndex < count)
                {
                    int pos = 0;
                    int i=0;
                    foreach (T var in this)
                    {  
                        if (pos >= arrayIndex)
                          array[i++] = var;
                        pos++;
                      
                    } 
                 }
                 
                else
                    throw new IndexOutOfRangeException("El Indice no se encuentra en el rango");
            }
            else
                throw new ArgumentNullException("El arreglo no puede ser nulo");
        }

        

      

       

       
    }
}
