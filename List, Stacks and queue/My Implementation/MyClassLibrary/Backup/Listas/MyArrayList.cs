using System;
using System.Collections.Generic;
using System.Text;


namespace Proyecto
{
    /// <summary>
    /// Clase para manipular la estructura de dato "lista".
    /// </summary>
    /// <typeparam name="T">
    /// La clase es del tipo genérico.
    /// </typeparam>
    public abstract class MyArrayList<T> : MyList<T>
    {

        /// <summary>
        /// Tamaño por defecto de la lista.
        /// </summary>
        protected const int defaultLength = 1000;

        /// <summary>
        /// Declaro una variable del tipo arreglo para poder almacenar 
        /// los datos de la lista.
        /// </summary>
        public T[] myArrayList;

        /// <summary>
        /// Creo una nueva instancia de la lista
        /// </summary>
        public MyArrayList()
            : base()
        {
            myArrayList = new T[defaultLength];
        }
        /// <summary>
        /// Creo una nueva instancia de la lista
        /// </summary>
        public MyArrayList(int lenght)
            : base()
        {
            myArrayList = new T[lenght];
        }


        #region Métodos, indexador e iterador que se implementan en esta clase .

        /// <summary>
        /// Método que elimina un elemento dada la posición. 
        /// O(n)
        /// </summary>
        /// <param name="index">
        /// Recibe como parámetro la posición que quiero eliminar y 
        /// me actualiza la cantidad de posiciones que tengo en la lista.
        /// </param>
        public override void RemoveAt(int index)
        {
            if (!IsEmpty)
            {
                if (index >= 0 && index < count)
                {
                    for (int i = index; i < count - 1; i++)
                        myArrayList[i] = myArrayList[i + 1];
                    count--;
                }
                else
                    throw new IndexOutOfRangeException("El índice no está en el rango de la lista ");
            }
            else throw new ArgumentNullException("La lista esta vacía");
        }

        /// <summary>
        /// Indexador que me permite iterar sobre el arreglo que tengo
        /// declarado como campo de esta clase.
        /// </summary>
        /// <param name="index">
        /// Recibe como parámetro la posicion del objeto que quiero acceder.
        /// </param>
        /// <returns>
        /// Me retorna el objeto que estaba buscando.
        /// </returns>
        public override T this[int index]
        {
            get
            {
                if (index >= 0 && index < count)
                    return myArrayList[index];
                else
                    throw new ArgumentOutOfRangeException("La posición está fuera de rango");
            }
            set
            {
                if (index >= 0 && index < Count)
                    myArrayList[index] = value;
                else
                    throw new ArgumentOutOfRangeException("La posición está fuera de rango");
            }

        }

        /// <summary>
        /// Método que pone en cero la cantidad de posiciones de mi arreglo.
        /// O(1)
        /// </summary>
        public override void Clear() 
        {
            count = 0;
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
            int index = IndexOf(item);
            if (index != -1)
            {
                RemoveAt(index);
                return true;
            }
            return false;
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
            for (int i = 0; i < count; i++)
            {
                yield return myArrayList[i];
            }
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
            for (int i = count - 1; i >= 0; i--)
            {
                yield return myArrayList[i];
            }
        }
       
        #endregion
    }
}
