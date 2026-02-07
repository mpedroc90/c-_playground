using System;
using System.Collections.Generic;
using System.Text;

namespace Proyecto
{
    public class MyInfiniteSequentialQueue<T> : MySequentialQueue<T> 
    {

        /// <summary>
        /// Variable que contiene el factor de crecimiento.
        /// </summary>
        public int growFactor = 2;

        /// <summary>
        /// Propiedad que me devuelve el factor de crecimiento
        /// </summary>
        public double GrowFactor
        {
            get { return growFactor ; }
         
        }

        /// <summary>
        /// Creo una nueva instancia de la pila con el parámetro recibido.
        /// </summary>
        /// <param name="length">
        /// Recibe como parámetro la longitud del arreglo
        /// </param>
        /// <param name="growFactor">
        /// Recibe como parámetro el factor de crecimiento
        /// </param>
        public MyInfiniteSequentialQueue(int length,int growFactor)
            : base(length)
        {
            this.growFactor = growFactor; 
        }  
        
        /// <summary>
        /// Creo una nueva instancia de la pila .
        /// </summary>
        public MyInfiniteSequentialQueue(int growFactor)
           :base()
        {
            this.growFactor = growFactor;

        } /// <summary>
        /// Creo una nueva instancia de la pila .
        /// </summary>
        public MyInfiniteSequentialQueue()
            : base()
        {
          

        }

        /// <summary>
        /// Método que te adiciona un elemento al final de la pila
        /// O(n)
        /// </summary>
        /// <param name="item">
        /// Recibe como parámetro el objeto qeu va a adicionar
        /// </param>
        public override void EnQueue(T item)
        {
            if (IsEmpty) Grow();
            else
            {
                if (count == myQueue.Length)
                    Grow();
            }
            base.EnQueue(item);
        }

        /// <summary>
        /// Método para el factor de crecimiento
        /// O(n),donde n es la cantidad de iteraciones que me va a ejecutar el método.
        /// </summary>
        private void Grow()
        {
            double aux = 0;
            if (IsEmpty)
                aux = 1;
            else
                aux = (double)growFactor + myQueue.Length;
            T[] array = new T[(int)aux];
            if (!IsEmpty)
                CopyTo(array, 0);
            myQueue = array;
        }   
  


        /// <summary>
        /// Método que te adiciona un elemneto al final de la pila
        /// O(n)
        /// </summary>
        /// <param name="item">
        /// Recibe como parámetro el elemneto que se va a adicionar
        /// </param>
        public override void Add(T item)
        {
            EnQueue(item);
        }

        /// <summary>
        /// Propiedad que te dice si la pila está llena 
        /// O(1)
        /// /// </summary>
        public override bool IsFull
        {
            get { return false; }
        }
    }
}
