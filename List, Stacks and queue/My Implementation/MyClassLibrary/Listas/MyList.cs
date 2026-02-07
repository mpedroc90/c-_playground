using System;
using System.Collections.Generic;
using System.Text;
using System.Collections;

namespace Proyecto
{
    /// <summary>
    /// Clase para manipular la estructura de dato "lista"
    /// </summary>
    /// <typeparam name="T">
    /// La clase es de tipo genérico
    /// </typeparam>
    public abstract class MyList<T>: MyCollection<T>,IList<T>
    {
        /// <summary>
        /// La cantidad de elementos de la lista.
        /// </summary>
        protected int count;

        /// <summary>
        /// Creo una nueva instancia de la lista.
        /// </summary>
        public MyList() { count = 0; }

        #region Métodos que se implementan en esta clase.

        /// <summary>
        /// Método que me permite saber el índice de un elemento. O(n)
        /// </summary>
        /// <param name="item">
        /// Recibe como parámetro un objeto.
        /// </param>
        /// <returns>
        /// Retorna la posicion del objeto y 
        /// si no se encuentra en la lista retorna -1.
        /// </returns>
        public virtual int IndexOf(T item)
        {
            int i = 0;
            foreach (T aux in this)
            {                
                if (aux.Equals(item))
                    return i;
                i++;
            }
            return -1;
        }
		
        /// <summary>
        /// Método que me posibilita saber si un elemento está contenido en la lista.
        /// Tiene O(n).
        /// </summary>
        /// <param name="item">
        /// Recibe como parámetro el objeto que se quiere verificar 
        /// si está en la lista.
        /// </param>
        /// <returns>
        /// Retorna verdadero si el objeto está contenido en la lista, 
        /// y falso en caso contrario.
        /// </returns>
        public override bool Contains(T item)
        {
            return IndexOf(item) != -1;
        }
        
        /// <summary>
        /// Método que te elimina un elemento de la lista.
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
            int aux = IndexOf(item);
            if (aux != -1)
            {
                RemoveAt(aux);
                return true;
            }
            else
                return false;
        }
      
        #endregion

        #region Propiedades que se implementan en esta clase .

        /// <summary>
        /// Propiedad que te muestra la cantidad de elementos que tiene la lista. O(1)
        /// </summary>
        public override int Count
        {
            get { return count; }
        }

        #endregion

        #region Iterador que se implementa en esta clase .
      
        /// <summary>
        /// Iterador que recorre la lista enlazada. 
        /// O(n)
        /// </summary>
        /// <returns>
        /// Retorna cada elemento de la lista.
        /// </returns>
        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }
        
        #endregion

        #region Métodos,indexador e iterador que no se implementan en esta clase.
        public abstract void Insert(int index, T item);
        public abstract void RemoveAt(int index);        
        public abstract T this[int index]
        {
            get;
            set;
        }
        public abstract IEnumerable<T> Reverse();
        #endregion       
    }
}
