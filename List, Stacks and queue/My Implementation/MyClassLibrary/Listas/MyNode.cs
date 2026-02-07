using System;
using System.Collections.Generic;
using System.Text;

namespace Proyecto
{

    /// <summary>
    /// Clase para representar un nodo de una lista enlazada .
    /// </summary>
    public class MyNode<T>
    {
        /// <summary>
        /// Declaro la variable que almacena los elementos del nodo.
        /// </summary>
        T data;

        /// <summary>
        /// Variable que almacena quien es el próximo nodo.
        /// </summary>
        MyNode<T> next;

        /// <summary>
        /// Creo una nueva instancia de la lista con el parámetro recibido.
        /// </summary>
        /// <param name="pdata">
        /// Recibe como parámetro el dato en que se inicializará el objeto. 
        /// </param>
        /// <param name="pNext">
        /// Recibe como parámetro en que se inicializará el nodo. 
        /// </param>
        public MyNode (T pdata, MyNode<T> pNext)
        {
            this.data = pdata;
            this.next = pNext;
        }
        
        /// <summary>
        /// Creo una nueva instancia de la lista con el parámetro recibido. 
        /// </summary>
        /// <param name="pdata">
        /// Recibe como parámetro el dato en que se inicializará el objeto. 
        /// </param>
        public MyNode(T pdata)
        {
            this.data = pdata;
            this.next = null;
        }

        /// <summary>
        /// Propiedad que muestra el elemento contenido en el nodo.
        /// </summary>
        public T Data
        {
            get
            {
                return data;
            }
            set { data = value; }
        }

        /// <summary>
        /// Propiedad que muestra quien es el siguiente nodo .
        /// </summary>
        public MyNode<T> Next
        {
            get
            {
                return next;
            }
            set { next = value; }
        }

        public MyLinkedList<T> MyLinkedList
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
