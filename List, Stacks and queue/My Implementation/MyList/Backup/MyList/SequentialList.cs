using System;
using System.Collections.Generic;
using System.Text;

namespace MyList
{
    public abstract class SequentialList<T> : MyList<T>
    {
        protected T[] values;
        public SequentialList():base() {}



        /// <summary>
        /// Get and Set the values of the lits  
        /// </summary>
        /// <param name="index">Index where you want get or set</param>
        /// <returns>return the value of the item specified in the index </returns>
        public override T this[int index]
        { 
            get
            {
                if (index >= 0 && index < count)
                    return values[index];
                else
                    throw new IndexOutOfRangeException("El Indice no se encuentra en el rango del arreglo ");

            }
            set
            {
                if (index >= 0 && index < count)
                     values[index]=value;
                else
                    throw new IndexOutOfRangeException("El Indice no se encuentra en el rango del arreglo ");
            }
        }



        

        /// <summary>
        /// Clear the list.
        /// </summary>
        public override void Clear()
        {
            values = null; 
        }
   
        

        /// <summary>
        /// Copy the elements of the list to another list begining from an index
        /// </summary>
        /// <param name="array">array where the elements going to copy</param>
        /// <param name="arrayIndex">index where must begin the copy</param>
        public override void CopyTo(T[] array, int arrayIndex)
        {
            if (array != null)
            {

                if (array.Length-arrayIndex <= count && arrayIndex >=0 && arrayIndex < count)
                {

                    for (int i = 0; i < array.Length - arrayIndex; i++)
                        array[i] = values[arrayIndex++];

                }
                else
                    throw new IndexOutOfRangeException("El Indice no se encuentra en el rango");
            }
            else
                    throw new ArgumentNullException("El arreglo no puede ser nulo");

        }

    

        /// <summary>
        ///  Its' move throuhg the element of sequential list
        /// </summary>
        /// <returns>return an iterator</returns>
        public override IEnumerator<T> GetEnumerator()
        {
            for (int i = 0; i < count; i++)
                yield return values[i];
        }

       

        /// <summary>
        /// Remove an item on a specific position
        /// </summary>
        /// <param name="index">Stablish the position</param>
        public override void RemoveAt(int index)
        {
            if (!IsEmpty)
            {
                if (index >= 0 && index < count)
                {
                    for (int i = index; i < count - 1; i++)
                        values[i] = values[i + 1];
                    count--;
                }
                else
                    throw new IndexOutOfRangeException("El Indice no se encuentra en el rango de la lista ");
            }
            else throw new ArgumentNullException("La lista esta vacia");
        }
      
    }
}
