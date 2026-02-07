using System;
using System.Collections.Generic;
using System.Text;

namespace Proyecto
{
    public abstract class MyCollection<T> : IMyCollections<T>
    {
        #region Miembros de ICollection<T>

        public abstract void Add(T item);
        public abstract bool Remove(T item);

        /// <summary>
        /// Propiedad que te permite saber la cantidad de elementos existentes
        /// </summary>
        public abstract int Count { get;  }
        public abstract void Clear();
        public abstract bool Contains(T item);


        /// <summary>
        /// Método que copia de un arreglo para otro dada una posición. 
        /// O(n)
        /// </summary>
        /// <param name="array">
        /// Recibe como parámetro un nuevo arreglo, en el cual voy a copiar 
        /// los elementos a partir de la posición deseada del arreglo de mi lista, 
        /// hacia el nuevo arreglo.
        /// </param>
        /// <param name="myArrayIndex">
        /// Recibe como parámetro la posición a partir de donde quiero comenzar
        /// a copiar los elemtos de mi lista, para el nuevo arreglo.
        /// </param>
        public virtual void CopyTo(T[] array, int index)
        {
            if (array != null)
            {
                if (array.Length - index >= Count && index >= 0)
                {
                    foreach (T aux in this)
                        array[index++] = aux;
                }
                else
                    throw new ArgumentOutOfRangeException("La posición está fuera de rango.");
            }
            else
                throw new ArgumentNullException("El arreglo es nulo.");



        }

        /// <summary>
        /// Propiedad que me dice si es de sólo lectura.
        /// O(1)
        /// </summary>
        public virtual bool IsReadOnly
        {
            get
            {
                return false;
            }
        }

        /// <summary>
        /// Método que te permite saber si está vacía.
        /// O(1)
        /// </summary>
        /// <returns>
        /// Te devuelve falso si está llena y verdadero si está vacía.
        /// </returns>
        public virtual bool IsEmpty { get { return Count == 0; } }

        /// <summary>
        /// Propiedad que te permite saber si está llena.
        /// O(1).
        /// </summary>
        public virtual bool IsFull { get { return false; } }
        public abstract IEnumerator<T> GetEnumerator();


        /// <summary>
        /// Iterador  O(n).
        /// </summary>
        /// <returns>
        /// Me retorna cada elemento.
        /// </returns>
        System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }

        #endregion




    }
}

