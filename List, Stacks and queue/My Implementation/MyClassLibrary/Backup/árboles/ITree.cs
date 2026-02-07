using System;
using System.Collections.Generic;
using System.Text;
using System.Collections;

namespace Proyecto
{
    /// <summary>
    /// Es la interface que posibilita manipular la estructura de dato "árboles"
    /// </summary>
    /// <typeparam name="T">
    /// El tipo de parámetro que utilizamos es genérico.
    /// </typeparam>
    public interface ITree<T> :IMyCollections<T>
    {
        /// <summary>
        /// Prototipo de la propiedad que almacena la información del árbol
        ///</summary>
        T Data { get; set;}

        /// <summary>
        /// Prototipo de la propiedad que te  devuelve la altura del árbol
        /// </summary>
        int HeightTree { get;}

        /// <summary>
        /// Prototipo de la propiedad que te devuelve si es una hoja
        /// </summary>
        bool IsLeaf { get; }

        /// <summary>
        /// Prototipo del iterador que recorre el árbol devolviendo primero al padre y despúes sus hijos
        /// </summary>
        IEnumerable<T> PreOrder { get;}

        /// <summary>
        /// Prototipo del iterador que recorre el árbol devolviendo primero sus hijos u despúes al padre
        /// </summary>
        IEnumerable<T> PostOrder { get;}

        /// <summary>
        /// Prototipo del iterador que recorre el árbol devolviendo sus hijos 
        /// </summary>
        IEnumerable<ITree<T>> Childs { get; }

    }
}
