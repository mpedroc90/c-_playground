using System;
using System.Collections.Generic;
using System.Text;

namespace Proyecto
{
    /// <summary>
    /// Clase para manipular la estructura de dato "lista simplemente enlazada" .  
    /// </summary>
    /// <typeparam name="T">
    /// La clase es de tipo genérico.
    /// </typeparam>
    public  class MySimpleLinkedList<T> : MyLinkedList<T>
    {
       
        /// <summary>
        /// Crea una nueva instancia del objeto .
        /// </summary>
        public MySimpleLinkedList()
            : base() { }


        #region Métodos e indexador que se implementan en esta clase .

        /// <summary>
        /// Método que te permite adicionar un elemento en la última posición. O(1)
        /// </summary>
        /// <param name="item">
        /// Recibe como parámetro el objeto que va a adicionar. 
        /// </param>
        public override void Add(T item)
        {
            MyNode<T> aux = new MyNode<T>(item);
            if (IsEmpty)
                first = last = aux;
            else
            {
                last.Next = aux;
                last = aux;

            }
            count++;
       }

       /// <summary>
       /// Método que elimina un elemento dada la posición.
       /// O(n)
       /// </summary>
       /// <param name="index">
       /// Recibe como parámetro la posición que quiero eliminar y 
       /// me actualiza la cantidad de posiciones que tengo en la lista.
       /// </param>
        public override void RemoveAt(int index)
        {
            MyNode<T> current = first;
            if (index > 0 && index <= Count)
            {
                if (index == 1)
                    this.Clear();
                else
                {
                    for (int i = 0; i < index - 1; i++)
                        current = current.Next;

                    if (index != count-1)
                        current.Next = current.Next.Next;
                    else
                    {
                        current.Next = null;
                        last = current;
                    }
                    count--;
                }
            }
            else
            {
                if (index == 0)
                {
                    first = first.Next;
                    count--;
                }
                else
                    throw new IndexOutOfRangeException("Posición fuera de rango");
            }
        }

        /// <summary>
        /// Método que te inserta un elemento en la lista según la posición especificada. 
        /// O(n)
        /// </summary>
        /// <param name="index">
        /// Recibe como parámetro la posición donde se desea ubicar el objeto a insertar.
        /// </param>
        /// <param name="item">
        /// Recibe como parámetro, el objeto que va a insertar.
        /// </param>
        public override void Insert(int index, T item)
        {
            if (index >= 0 && index < Count)
            {
                if (index == 0)
                {
                    MyNode<T> node = new MyNode<T>(item, first);
                    first = node;
                }
                else
                {
                    MyNode<T> aux = first;
                    MyNode<T> node = new MyNode<T>(item, null);
                    for (int i = 0; i < index - 1; i++)
                    {
                        aux = aux.Next;
                    }
                    node.Next = aux.Next;
                    aux.Next = node;

                }
                count++;
            }
            else
                throw new IndexOutOfRangeException("Posición fuera de rango");
              
                        
        }

        /// <summary>
        /// Método que pone en cero la cantidad de posiciones de mi arreglo. 
        /// O(1)
        /// </summary>
        public override void Clear()
        {
            last = first = null;
        }  

        /// <summary>
        /// Indexador: Me permite acceder a un elemento de la lista enlazada.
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
                int k = 0;
                if (index >= 0 || index < Count)
                    foreach (T variable in this)
                    {
                        if (k == index)
                        {
                            return variable;

                        }
                        k++;
                    }
                return default(T);
            }
            set
            {
                if (index >= 0 || index < Count)
                    this[index] = value;
                else
                    throw new ArgumentOutOfRangeException("La posición está fuera  del arreglo.");

            }
        }

        #endregion

    }
}
