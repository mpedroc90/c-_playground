using System;
using System.Collections.Generic;
using System.Text;

namespace Proyecto
{
    /// <summary>
    /// Clase que posibilita manipular la estructura de dato "Pila enlazada".
    /// </summary>
    /// <typeparam name="T">
    /// El tipo de parámetro que utilizamos es genérico.
    /// </typeparam>
    public class MyLinkedStack<T>:MyStack<T>
    {


        /// <summary>
        /// Creo una nueva instancia de la pila
        /// </summary>
        public MyLinkedStack()
        {
           myStack = new MySimpleLinkedList<T>();
        }

        /// <summary>
        /// Método que pone en cero el contador
        /// y los nodos (primero y último) apuntan al vacío.
        /// O(1)
        /// </summary>
        public override void Clear()
        {
            myStack.Clear();
        }

        /// <summary>
        /// Método que te elimina un elemento de la pila.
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
             return myStack.Remove(item);

        }

        /// <summary>
        /// Propiedad que me devuelve el primer elemento de la pila .
        /// O(1)
        /// </summary>
        public override T Peek 
        {
            get
            {
                try
                {
                    return myStack[0];
                }
                catch { throw new Exception("No hay mas elementos en la  pila"); }

            }
        
        }

        /// <summary>
        /// Método que me permite eliminar el primer elemento de la pila.
        /// O(n)
        /// </summary>
        /// <returns>
        /// Te devuelve el objeto que eliminaste
        /// </returns>
        public override T Pop()
        {
            try
            {
                T aux = Peek;
                myStack.RemoveAt(0);
                return aux;
            }
            catch { throw new Exception("La pila se ha vaciado"); }

        }

        /// <summary>
        /// Método que te permite adicionar un elemento en la última posición.
        /// O(n)
        /// </summary>
        /// <param name="item">
        /// Recibe como parámetro el objeto que va a adicionar. 
        /// </param>
        public override void Add(T item)
        {
            myStack.Insert(0, item);
        }

        /// <summary>
        /// Verifica si existe un elemento en la pila.
        /// O(n)
        /// </summary>
        /// <param name="item">
        /// Recibe el elemento que queremos encontrar.
        /// </param>
        /// <returns>
        /// Devuelve verdadero si está en la pila, en caso contrario devuelve falso.
        /// </returns>
        public override bool Contains(T item)
        {
            return myStack.Contains(item);
        }


        /// <summary>
        /// Itera sobre mi lista ordenadamente.
        /// O(n)
        /// </summary>
        /// <returns>
        /// Retorna cada elemento de la lista.
        /// </returns>
        public override IEnumerator<T> GetEnumerator()
        {
            return myStack.GetEnumerator();
        }

        /// <summary>
        /// Iterador que recorre mi lista  de manera inversa.
        /// O(n)
        /// </summary>
        /// <returns>
        ///  Retorna cada elemento de la lista.
        /// </returns>
        public override IEnumerable<T> Reverse()
        {
            return myStack.Reverse();
        }
    }
}
