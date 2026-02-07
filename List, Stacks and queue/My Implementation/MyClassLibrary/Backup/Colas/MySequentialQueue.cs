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
    public abstract  class MySequentialQueue<T> : MyQueue<T>
    {
        /// <summary>
        /// Tamaño por defecto de la cola.
        /// </summary>
        protected const int defaultLength = 1000;
       
        /// <summary>
        /// Variable para apuntar el primer elemento de la pila
        /// </summary>
        protected int first;
        protected int count;
        
        /// <summary>
        /// variable para apuntar al último elemento de la pila
        /// </summary>
        protected int last;

        /// <summary>
        /// Variable que almacena los elementos deseados en la pila.
        /// </summary>
        public T[] myQueue;

        /// <summary>
        /// Creo una nueva instancia de la pila con el parámetro recibido.
        /// </summary>
        /// <param name="length">
        /// Recibe como parámetro la longitud del arreglo
        /// </param>
        public MySequentialQueue(int length  )
        {
            if (length > 0)
            {
                myQueue = new T[length];
                first = 0;
                last = 0;
                count = 0;
            }
            else
                throw new ArgumentOutOfRangeException("Longitud fuera de rango");

        }

        /// <summary>
        /// Creo una nueva instancia de la pila .
        /// </summary>
        public MySequentialQueue()
        {
           
                myQueue = new T[defaultLength];
                first = 0;
                last = 0;
                count = 0;


        }

        #region Métodos que se implementan en la cola.

        /// <summary>
        /// Propiedad que me devuelve el primer elemento de la pila 
        /// O(1)
        /// </summary>
        public override  T Peek    
        {
            get
            {
                if (Count > 0)
                    return myQueue[first];
                else
                    throw new InvalidOperationException("La cola está vacía.");           
            }
        }

        /// <summary>
        /// Método que me permite eliminar el primer elemento de la pila y me muestra
        /// el elemento eliminado.
        /// O(1)
        /// </summary>
        /// <returns>
        /// Te devuelve el objeto que eliminaste
        /// </returns>
        public override T DeQueue()
        {
            if (Count > 0)
            {
                T aux = Peek;
                if (first+1 != last)                
                    first = (first + 1) % myQueue.Length;
                else
                   last = first = 0;                   
                count--;                
                return aux;                  
            }
            else
                throw new InvalidOperationException("Count no exist.");
        }

        /// <summary>
        /// Adiciona un elemento a la cola
        /// O(1)
        /// </summary>
        /// <param name="item"></param>
        public override void EnQueue(T item)
        {
            if (last == myQueue.Length) 
                   last = 0;
            if (Count != myQueue.Length)
            {
                myQueue[last++] = item;
                count++;
            }
            else throw new OutOfMemoryException("La cola está llena");
        }


        /// <summary>
        /// Método que te hace cero el contador del arreglo.
        /// O(1)
        /// </summary>
        public override void Clear()
        {
            count=first=last =0;
        }                         
        
        /// <summary>
         /// Método que te elimina un elemento de tu pila.
         /// O(n)
         /// </summary>
         /// <param name="item">
         /// Recibe como parámetro el objeto que va a eliminar.
         /// </param>
         /// <returns>
         /// Retorna verdadero si lo elimina al elemnto sino retorna falso.
         /// </returns>
        public override bool Remove(T item)    
        {
           int k=0;
            T[] aux = new T[myQueue.Length];
          
            int c=0;
            foreach (T var in this)
            {
                if (!var.Equals(item) || c==1) 
                      aux[k++] = var;
                else  c++;
  
            }
            if (c >= 1)
            {
               myQueue = aux;
                first = 0;
               last= --count;
                return true;
            }
            else return false;

          
        }
        

        /// <summary>
        /// Itera sobre mi pila ordenadamente.
        /// O(n)
        /// </summary>
        /// <returns>
        /// Retorna cada elemento de la pila.
        /// </returns>
        public override IEnumerator<T> GetEnumerator()
        {
            if (first < last)
                for (int i = first; i < last; i++)
                    yield return myQueue[i];
            else
            {
                for (int i = first; i < myQueue.Length; i++)
                    yield return myQueue[i];
                for (int i = 0; i < last; i++)
                    yield return myQueue[i];
            }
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
            if (first < last)
                for (int i = last-1; i >= first; i--)
                    yield return myQueue[i];
            else
            {
                for (int i = last - 1; i >= 0; i--)
                    yield return myQueue[i];
                for (int i = myQueue.Length - 1; i >= first; i--)
                    yield return myQueue[i];
            }
        }

        /// <summary>
        /// Propiedad que te muestra la cantidad de elementos que tiene la cola. O(1)
        /// </summary>
        public override int Count
        {
            get { return count; }
        }
        #endregion
    }
}
