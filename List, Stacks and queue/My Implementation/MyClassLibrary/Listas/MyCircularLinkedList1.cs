using System;
using System.Collections.Generic;
using System.Text;

namespace Proyecto
{
    /// <summary>
    /// Clase para manipular la estructura de dato "lista circular enlazada".
    /// </summary>
    public  class MyCircularLinkedList<T> : MySimpleLinkedList<T>
    {

        /// <summary>
        /// Creo una nueva instancia de la lista
        /// </summary>
        public MyCircularLinkedList()
            : base()
        {

        }

        #region Métodos y propiedad que se implementan en esta clase .
    

        /// <summary>
        /// Método para adicionar un elemento al final de la lista 
        /// O(1).
        /// </summary>
        /// <param name="data">
        /// Dato que se va a agregar a la lista
        /// </param>
        public override void Add(T data)
         {
             base.Add(data);
             last.Next=first;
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
        public override void  RemoveAt(int index) 
        {

            base.RemoveAt(index);
            if (index == count - 1)
                last.Next = first;

        }

        /// <summary>
        /// Propiedad que te permite saber si la lista está llena.O(1)
        /// </summary>
        public override bool IsFull
        {
            get { return false; }
        }

        #endregion
    }
    
}
