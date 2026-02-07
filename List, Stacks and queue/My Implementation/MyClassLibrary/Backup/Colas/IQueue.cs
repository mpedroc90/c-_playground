using System;
using System.Collections.Generic;
using System.Text;

namespace Proyecto
{

     /// <summary>
    /// Es la interface que posibilita manipular la estructura de dato "Cola".
     /// </summary>
     /// <typeparam name="T">
    /// El tipo de parámetro que utilizamos es genérico.
     /// </typeparam>
    interface IQueue<T>: ICollection<T>
    {
 
        /// <summary>
        /// Prototipo de la función que te retorna el primer objeto que aparece en la cola
        /// </summary>
        T Peek { get; }

        /// <summary>
        /// Prototipo de la función que te elimina y retorna el objeto que se encuentra en el inicio de la cola.
        /// </summary>   
        T DeQueue();

        /// <summary>
        /// Prototipo de la función que te adiciona un elemento al final de la cola.
        /// </summary>
        /// Recibe como parámetro un objeto, que va hacer el elemento que se va adicionar.
        void EnQueue(T item);

        /// <summary>
        /// Es el prototipo de la propiedad "Está llena".
        /// </summary>
        bool IsFull { get; }

        /// <summary>
        /// Es el prototipo de la función "Está vacía"
        /// </summary>
        /// Devuelve verdadero si está vacía.
        /// Devuelve  falso si está llena.
        bool IsEmpty { get; }
        
    }
 
}
