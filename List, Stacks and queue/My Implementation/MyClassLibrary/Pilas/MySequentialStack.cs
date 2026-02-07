using System;
using System.Collections.Generic;
using System.Text;

namespace Proyecto
{
    /// <summary>
    /// Clase para manipular la estructura de dato "pila secuencial"
    /// </summary>
    /// <typeparam name="T">
    /// La clase es de tipo genérico
    /// </typeparam>
    public  class MySequentialSatck<T> : MyStack<T>
    {
        /// <summary>
        /// Declaro una constante que almacena
        /// el número de posiciones de mi pila por defecto. 
        /// </summary>
        protected const int valueDefault = 1000;
       
        /// <summary>
        /// Crea una nueva instancia de la pila .
        /// </summary>
        public MySequentialSatck():base() 
        {
           
        }
       
        #region Métodos,propiedades e iteradores que se implementan en esta clase .
    
        /// <summary>
        /// Propiedad que me devuelve el primer elemento de la  pila.
        /// O(1)
        /// </summary>
        public override T Peek
        {
            get
            {
                if (!IsEmpty)
                    return myStack[Count - 1];
                else 
                    throw new Exception("La pila está vacía");
            }
        }

        /// <summary>
        /// Método que me permite eliminar el primer elemento de la pila.
        /// O(n)
        /// </summary>
        /// <returns>
        /// Te devuelve el elemento que eliminaste.
        /// </returns>
        public override T Pop()
        {
            if (!IsEmpty)
            {
                T temp = Peek;
                myStack.RemoveAt(Count - 1);
                return temp;
            }
            else
                throw new Exception("El elemento no ha podido ser eliminado");
        }

        /// <summary>
        /// Método que te permite adicionar un elemento .
        /// O(1)
        /// </summary>
        /// <param name="item">
        /// Recibe como parámetro el objeto que va a adicionar. 
        /// </param>
        public override void Add(T item)
        {
            try
            {
                myStack.Add(item);
            }
            catch (InvalidOperationException) 
            { 
                throw new InvalidOperationException("La pila está llena");
            }
            catch (Exception error)
            {
                throw new InvalidOperationException(error.Message);
            }
        }

        /// <summary>
        /// Método que pone en cero la cantidad de posiciones de la pila.
        /// O(1)
        /// </summary>
        public override void Clear()
        {
            myStack.Clear();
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
            return  myStack.Remove(item)   ;
        }

        /// <summary>
        /// Propiedad que me permite saber si la pila está llena.
        /// O(1)
        /// </summary>
        public override bool IsFull
        {
            get
            { return myStack.IsFull; }
        }

        /// <summary>
        /// Iterador que me posibilita recorrer toda mi pila.
        /// O(n)
        /// </summary>
        /// <returns>
        /// Me retorna cada elemento de la pila.
        /// </returns>
        public override IEnumerator<T> GetEnumerator()
        {
            foreach (T var in myStack.Reverse())
                yield return var;

        }

        /// <summary>
        /// Itera sobre mi pila pero en sentido contrario.
        /// O(n)
        /// </summary>
        /// <returns>
        /// Retorna cada elemento de la pila.
        /// </returns>
        public override IEnumerable<T> Reverse()
        {
            foreach (T var in myStack)
                yield return var;

        }
      
        #endregion
    }
 }

