using System;
using System.Collections.Generic;
using System.Text;

namespace Proyecto
{
     /// <summary>
     ///Es la interface que posibilita manipular la estructura de dato "Pila".
     /// </summary>
     /// <typeparam name="T">
     /// La interface es del tipo genérico.
     /// </typeparam>
    public interface IStack<T> : ICollection<T>
    {
        /// <summary>
        /// Devuelve el elmento del tope de la pila.
        /// </summary>
        T Peek { get; }
        
        /// <summary>
        /// Inserta un elememento en el tope de la pila. 
        /// </summary>
        /// Recibe como parametro el elemento que quiero insertar.
        void Push(T item);
        
        /// <summary>
        /// Prototipo de la función que me muestra el elemento del 
        /// tope de la pila y lo elimina.
        /// </summary>
        T Pop();

        /// <summary>
        /// Prototipo de la función encargada de decirme si la pila esta vacía.
        /// </summary>
        bool IsEmpty { get; }

        /// <summary>
        /// Prototipo de la propiedad que medice si la pila esta llena.
        /// </summary>
        bool IsFull { get; }
    }
  
}
