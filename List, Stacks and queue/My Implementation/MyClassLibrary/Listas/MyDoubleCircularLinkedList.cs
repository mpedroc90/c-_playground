using System;
using System.Collections.Generic;
using System.Text;

namespace Proyecto
{
    /// <summary>
    /// Clase para manipular la estructura de dato "lista doblemente circular enlazada".
	/// </summary>
    public  class MyDoubleCircularLinkedList<T>: MyDoubleLinkedList<T>
    {
        
        /// <summary>
        /// Declaro una variable que va hacer el último nodo de mi lista doblemente enlazada. 
        /// </summary>
        protected MyDoubleNode<T> Last;
       
        /// <summary>
        /// Declaro una variable que va hacer el primer nodo de mi lista doblemente enlazada. 
        /// </summary>
        protected MyNode<T> First;

        /// <summary>
        /// Creo una nueva instancia de la lista.
        /// </summary>
        public MyDoubleCircularLinkedList()
            : base()
        {
        }


        #region Métodos que se implementan en esta clase .		

		/// <summary>
		/// Método para adicionar un elemento al final de la lista 
        /// O(1)
		/// </summary>
		/// <param name="data">Dato que se va a agregar a la lista</param>
		public override  void Add(T data)
		{
            base.Add(data);
            last.Next = first;
            (first as MyDoubleNode<T>).Previous = (last as MyDoubleNode<T>);
 		
		}

		/// <summary>
		/// Método para insertar un elemento en una posición determinada de la lista
        /// O(1)
		/// </summary>
		/// <param name="data">
        /// Dato que se va a insertar en la lista
        /// </param>
		/// <param name="index">
        /// Posición en que se quiere insertar el dato
        /// </param>
		public override void  Insert(int index, T item)
		{
            base.Insert(index, item);
			if (index ==0)
             (first as MyDoubleNode<T>).Previous = (last as MyDoubleNode<T>);
					
		}       

		/// <summary>
		/// Método para eliminar un elemento de la lista
        /// O(n)
		/// </summary>
		/// <param name="index">
        /// Posición del elemento que se quiere eliminar
        /// </param>
		/// <returns>
        /// Devuelve la información que contiene el elemento que se pretende eliminar
        /// </returns>
        public override void RemoveAt(int index)
        {
            base.RemoveAt(index);
                
            last.Next = first;
            (first as MyDoubleNode<T>).Previous = (last as MyDoubleNode<T>);
        }
        
        #endregion
    }
}
