using System;
using System.Collections.Generic;
using System.Text;
using System.Collections;

namespace Proyecto
{
    /// <summary>
    /// Clase para manipular la estructura de dato "lista enlazada" .  
    /// </summary>
    /// <typeparam name="T">
    /// La clase es de tipo genérico.
    /// </typeparam>
    public abstract class MyLinkedList<T> : MyList<T>
    {
        /// <summary>
        /// Declaro una variable que va hacer el primer nodo de mi lista enlazada. 
        /// </summary>
        protected MyNode<T> first;

        /// <summary>
        /// Declaro una variable que va hacer el último nodo de mi lista enlazada. 
        /// </summary>
        protected MyNode<T> last;

        /// <summary>
        /// Creo una nueva instancia de la lista
        /// </summary>
        public MyLinkedList()
        {
            first = last = null;
        }

        #region Métodos,indexador e iterador que se implementan en esta clase.
       
        /// <summary>
        /// Itera sobre la lista enlazada ordenadamente.
        /// O(n)
        /// </summary>
        /// <returns>
        /// Retorna cada elemento de la lista.
        /// </returns>
        public  override IEnumerator<T> GetEnumerator()
        {
            MyNode<T> current = first;
            for (int i = 0; i < count; i++)
            {
                yield return current.Data;
                current = current.Next;
            }
              
        }
         
        /// <summary>
        /// Itera sobre la lista enlazada de manera inversa.
        /// O(n)
        /// </summary>
        /// <returns>
        ///  Retorna cada elemento de la lista.
        /// </returns>
        public override IEnumerable<T> Reverse() 
        {
            T[] aux = new T[count];
            CopyTo(aux, 0);
            for (int i = count-1; i>=0; i--)
            {
                yield return aux[i];
            }
        
        }

        /// <summary>
        /// Indexador: Me permite acceder a un elemento de la lista enlazada
        /// </summary>
        /// <param name="index">
        /// Recibe como parámetro la posicion del elemento al que quiero acceder.
        /// </param>
        /// <returns>
        /// Me elemento el objeto que estaba buscando.
        /// </returns>
        public override T this[int index]
        {
            get
            {
                int j = 0;
                if (index >= 0 || index < Count)
                    foreach (T variable in this)
                    {
                        if (j == index)
                           return variable;
                        j++;
                    }
                return default(T);
            }
            set
            {
                if (index >= 0 && index < count)
                {
                    int k = 0;
                    MyNode<T> Current = first;
                    while (Current.Next != null && k < index)
                    { Current = Current.Next; k++; }
                    Current.Data = value;

                }
                else
                    throw new IndexOutOfRangeException("El Indice no se encuentra en el rango de la lista ");
            }

        }

        #endregion

        public MyNode<T> MyNode
        {
            get
            {
                throw new System.NotImplementedException();
            }
            set
            {
            }
        }
    }
}
