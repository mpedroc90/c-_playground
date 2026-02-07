using System;
using System.Collections.Generic;
using System.Text;

namespace Proyecto
{
    /// <summary>
    /// Clase para manipular la estructura de dato "pila"
    /// </summary>
    /// <typeparam name="T">
    /// La clase es de tipo genérico
    /// </typeparam>
    public abstract class MyStack<T> : MyCollection<T>,IStack<T>
    {

        /// <summary>
        /// Variable que almacena los elementos deseados en la pila secuencial .
        /// </summary>
        protected MyList<T> myStack;

        /// <summary>
        /// Creo una nueva instancia de la pila
        /// </summary>
        public MyStack()
        {

        }

        /// <summary>
        /// Propiedad que te permite saber la cantidad de elementos
        /// que hay en la pila.
        /// </summary>
        public override int Count
        {
            get
            {
                return myStack.Count;
            }
           
        }
          

        #region Métodos que no se implementan en esta clase .

        public abstract T Peek{get;}
        public virtual void Push(T item) { Add(item); }
        public abstract T Pop();
        public abstract IEnumerable<T> Reverse();


        #endregion
    }
}
