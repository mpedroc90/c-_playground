using System;
using System.Collections.Generic;
using System.Text;

namespace Proyecto
{
    /// <summary>
    /// Clase para manipular la estructura de dato "lista doblemente enlazada".
    /// </summary>
    public  class MyDoubleLinkedList<T> : MyLinkedList<T>
    {

        /// <summary>
        /// Crea una nueva instancia del objeto .
        /// </summary>
        public MyDoubleLinkedList()
            : base()
        {

        }


        #region Métodos, propiedad e indexador que se implementan en esta clase.
      

        /// <summary>
        /// Método para adicionar un elemento al final de la lista.
        /// O(1).
        /// </summary>
        /// <param name="data">
        /// Dato que se va a agregar a la lista.
        /// </param>
        public override void Add(T data)
        {
            MyDoubleNode<T> node = new MyDoubleNode<T>(data);
            if (IsEmpty)
            {
                 first= node;
                last = node;
            }
            else
            {
                last.Next = node;
                node.Previous = (last as MyDoubleNode<T>);
                last = node;
            }
            count++;
        }

        /// <summary>
        /// Método para insertar un elemento en una posición determinada de la lista.
        /// O(1)
        /// </summary>
        /// <param name="data">
        /// Dato que se va a insertar en la lista.
        /// </param>
        /// <param name="index">
        /// Posición en que se quiere insertar el dato.
        /// </param>
        public override void  Insert(int index, T item)
        {
            if ((index >= 0) && (index <= Count))
            {
                if (index == Count)
                    this.Add(item);
                else
                {
                    MyDoubleNode<T> node = new MyDoubleNode<T>(item);
                    if (index == 0)
                    {
                        node.Next = (MyDoubleNode<T>)first;
                        ((MyDoubleNode<T>)first).Previous = node;
                        first = node;
                    }
                    else
                    {
                        MyDoubleNode<T> aux = (MyDoubleNode<T>)first;
                        MyDoubleNode<T> anterior = null;
                        int i = 0;
                        while (i < index)
                        {
                            anterior = aux;
                            aux = (MyDoubleNode<T>)aux.Next;
                            i++;
                        }
                        anterior.Next = node;
                        node.Next = aux;
                        node.Previous = anterior;
                        aux.Previous = node;
                    }
                    count++;
                }
            }
        }

        /// <summary>
        /// Método para eliminar un elemento de la lista. 
        /// O(n)
        /// </summary>
        /// <param name="index">
        /// Posición del elemento que se quiere eliminar.
        /// </param>
        /// <returns>
        /// Devuelve la información que contiene el elemento que se pretende eliminar.
        /// </returns>
        public override void RemoveAt(int index)
        {
            if ((index >= 0) && (index < Count))
            {
                MyDoubleNode<T> aux = (MyDoubleNode<T>)first;
                if (index == 0)
                {
                    first = first.Next;
                    ((MyDoubleNode<T>)first).Previous = null;
                }
                else
                {
                    MyDoubleNode<T> anterior = null;
                    int i = 0;
                    while (i < index)
                    {
                        anterior = aux;
                        aux = (MyDoubleNode<T>)aux.Next;
                        i++;
                    }
                    anterior.Next = aux.Next;
                    if (index == (count- 1))
                    {
                        last = anterior;
                    }
                    else
                    {
                        ((MyDoubleNode<T>)aux.Next).Previous = anterior;
                    }
                }
                count--;
                
            }
            
        }
       
        /// <summary>
        /// Método para limpiar la lista.
        /// O(1)
        /// </summary>
        public override void Clear()
        {
            first = last = null; ;
        }
        
        /// <summary>
        /// Propiedad que te permite saber si la lista está llena.O(1)
        /// </summary>
        public override bool IsFull
        {
            get { return false; }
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
            }
        }

        #endregion

        public MyDoubleNode<T> MyDoubleNode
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
