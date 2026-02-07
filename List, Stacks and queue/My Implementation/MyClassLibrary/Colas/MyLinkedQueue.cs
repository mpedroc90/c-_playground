using System;
using System.Collections.Generic;
using System.Text;

namespace Proyecto
{
    /// <summary>
    /// Clase que posibilita manipular la estructura de dato "cola enlazada".
    /// </summary>
    /// <typeparam name="T">
    /// El tipo de parámetro que utilizamos es genérico.
    /// </typeparam>
    public  class MyLinkedQueue<T> : MyQueue<T>
    {


        /// <summary>
        /// Variable que almacena los elementos deseados en la cola enlazada .
        /// </summary>
        protected MyLinkedList<T> myLinkedQueue;

        /// <summary>
        /// Creo una nueva instancia de la cola .
        /// </summary>
        public MyLinkedQueue()
        {
            myLinkedQueue = new MySimpleLinkedList<T>(); 
        }

        #region Métodos, propiedad e iterador que se implementan en esta clase .
      
        /// <summary>
        /// Método que pone en cero el contador
        /// y los nodos (primero y último) apuntan al vacío.
        /// O(1)
        /// </summary>
        public override void Clear()
        {
            myLinkedQueue.Clear(); 
        }
       
      

        /// <summary>
        /// Método que te elimina un elemento de la cola.
        /// O(n)
        /// </summary>
        /// <param name="item">
        /// Recibe como parámetro el elemento que quiero eliminar.
        /// </param>
        /// <returns>
        /// Retorna verdadero si lo elimina sino retorna falso.
        /// </returns>
        public override bool Remove(T item)
        {
            return myLinkedQueue.Remove(item);

        }

        /// <summary>
        /// Itera sobre mi cola ordenadamente.
        /// O(n)
        /// </summary>
        /// <returns>
        /// Retorna cada elemento de la cola.
        /// </returns>
        public override IEnumerator<T> GetEnumerator()
        {
            return myLinkedQueue.GetEnumerator();
        }
        /// <summary>
        /// Método que te adiciona al final de la cola.
        /// O(1)
        /// </summary>
        /// <param name="item">
        /// Recibe el elemento que se va a adicionar.
        /// </param>
        public override void EnQueue(T item)
        {
            myLinkedQueue.Add(item);
        }

        /// <summary>
        /// Propiedad que me devuelve el primer elemento de la cola .
        /// O(1)
        /// </summary>
        public override T Peek
        {
            get
            {
                try
                {
                    return myLinkedQueue[0];
                }
                catch { throw new Exception("No hay mas elementos en la  cola"); }

            }

        }

        /// <summary>
        /// Método que me permite eliminar el primer elemento de la cola.
        /// O(1)
        /// </summary>
        /// <returns>
        /// Te devuelve el elemento que eliminaste.
        /// </returns>
        public override T DeQueue()
        {
            T aux=Peek;
            myLinkedQueue.RemoveAt(0);
            return aux;
        }
        #endregion


        /// <summary>
        /// Método que te permite adicionar un elemento .
        /// O(1)
        /// </summary>
        /// <param name="item">
        /// Recibe como parámetro el objeto que va a adicionar. 
        /// </param>
        public override void Add(T item)
        {
            EnQueue(item);
        }


        /// <summary>
        /// Propiedad que te muestra la cantidad de elementos que tiene la cola. O(1)
        /// </summary>
        public override int Count
        {
            get { return myLinkedQueue.Count; }
        }

        /// <summary>
        /// Itera sobre mi cola pero en sentido contrario.
        /// O(n)
        /// </summary>
        /// <returns>
        /// Retorna cada elemento de la cola.
        /// </returns>
        public override IEnumerable<T> Reverse()
        {
            return myLinkedQueue.Reverse();
        }
    }

}
