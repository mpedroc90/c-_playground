using System;
using System.Collections.Generic;
using System.Text;
namespace Proyecto
{
    /// <summary>
    /// Clase para representar un nodo de una lista doblemente enlazada .
    /// </summary>
    public class MyDoubleNode<T> : MyNode<T>
    {
        /// <summary>
        /// Declaro una variable que va a representar el nodo siguiente. 
        /// </summary>
        private MyDoubleNode<T> previous;

        /// <summary>
        /// Propiedad que me va a mostrar quien es el nodo sucesor.
        /// </summary>
        public MyDoubleNode<T> Previous
        {
            get
            {
                return previous;
            }
            set
            {
                previous = value;
            }
        }

        public MyDoubleCircularLinkedList<T> MyDoubleCircularLinkedList
        {
            get
            {
                throw new System.NotImplementedException();
            }
            set
            {
            }
        }

        /// <summary>
        /// Creo una nueva instancia de la lista con el parámetro recibido.
        /// </summary>
        /// <param name="data">
        /// Recibe como parámetro el dato en que se inicializará el objeto.
        /// </param>
        public MyDoubleNode(T data)
            : base(data)
        {
            previous = null;
        }
    }
}
