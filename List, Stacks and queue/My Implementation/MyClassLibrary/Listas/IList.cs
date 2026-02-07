using System;
using System.Collections.Generic;
using System.Text;

namespace Proyecto
{

    /// <summary>
    /// Es la interface que posibilita manipular la estructura de dato "Lista".
    /// </summary>
    /// <typeparam name="T">
    /// El tipo de parámetro que utilizamos es genérico.
    /// </typeparam>
    interface IList<T> : ICollection<T>
    {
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
       
       
        /// <summary>
        /// Es el prototipo del método que te busca dado un objeto especificado te devuelve la posición.
        /// </summary>
        /// Recibe como parámetro un objeto, que va hacer el elemento que se va a buscar.
        /// Retorna la posición donde va a estar ese elemento.
        int IndexOf(T item);
        
        /// <summary>
        /// Prototipo de la función que te inserta un elemento deseado en una posición dada.
        /// </summary>
        /// Recibe como parámetro una posición que va hacer la posición donde quiere insertar el elemento.
        /// También recibe como parámetro un objeto, que es el que se va a insertar en la posición especificada.
        void Insert(int index, T item);
        
        /// <summary>
        /// Prototipo de la función que quita un elemnto que se encuentra en la posición especificada 
        /// </summary>
        /// Recibe como parámetro una posición, que es la que va as er eliminada de la lista.
        void RemoveAt(int index);
       
        /// <summary>
        /// Prototipo del indexador
        /// </summary>
        /// Recibe la posición del objeto en la lista al cual que quieres acceder
       T this[int index]
        {
            get;
            set;
        }
       
    }

}
