using System;
using System.Collections.Generic;
using System.Text;

namespace Proyecto
{
    /// <summary>
    /// Clase para manipular la estructura de dato "cola fija secuencial"
    /// </summary>
    /// <typeparam name="T">
    /// La clase es de tipo genérico
    /// </typeparam>
    public class MyFixedSequentialQueue<T> : MySequentialQueue<T>
    {
        /// <summary>
        /// Creo una nueva instancia de la cola con el parámetro recibido.
        /// </summary>
        /// <param name="length">
        /// Recibe como parámetro la longitud de la cola.
        /// </param>
       public MyFixedSequentialQueue(int length )
            : base(length)
        { }


       /// <summary>
       /// Creo una nueva instancia de la cola .
       /// </summary>
        public MyFixedSequentialQueue()
            : base()
        {
            myQueue = new T[defaultLength];
        }

       #region Métodos que se implementan en esta clase .
      
       /// <summary>
       /// Método que te adiciona un elemento..
       /// O(1)
       /// </summary>
       /// <param name="item">
       /// Recibe como parámetro el objeto que vas a adicionar.
       /// </param>
        public override void Add(T item)
        {
            EnQueue(item);
        }

       /// <summary>
       /// Propiedad que te permite saber si la cola está llena.
       /// O(1)
       /// </summary>
        public override bool IsFull
        {
            get {return  count == myQueue.Length ; }
        }
       #endregion

       
    }
}
