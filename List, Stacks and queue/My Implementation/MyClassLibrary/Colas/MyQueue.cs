using System;
using System.Collections.Generic;
using System.Text;

namespace Proyecto
{
    /// <summary>
    /// Clase que posibilita manipular la estructura de dato "Cola".
    /// </summary>
    /// <typeparam name="T">
    /// El tipo de parámetro que utilizamos es genérico.
    /// </typeparam>
    public abstract class MyQueue<T> :MyCollection<T>, IQueue<T>
    {
    

        /// <summary>
        /// Creo una nueva instancia de la cola
        /// </summary>
        public MyQueue()
        {
            
        }

        #region Métodos que no se implementan en esta clase
        
        public abstract T Peek {get;}
        public abstract T DeQueue();
        public abstract void EnQueue(T item);
        public abstract IEnumerable<T> Reverse();       

        
        #endregion

        #region Métodos que se implementan en esta clase

        /// <summary>
        /// Verifica si existe un elemento en la cola.
        /// O(n)
        /// </summary>
        /// <param name="item">
        /// Recibe el elemento que queremos encontrar.
        /// </param>
        /// <returns>
        /// Devuelve verdadero si está en la cola, en caso contrario devuelve falso.
        /// </returns>
        public override bool Contains(T item)
        {
            foreach (T aux in this)
               if(aux.Equals(item))
                   return true;
           return false;
        }

        #endregion

    }
}
