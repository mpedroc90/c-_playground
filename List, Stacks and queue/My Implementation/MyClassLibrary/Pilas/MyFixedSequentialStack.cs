using System;
using System.Collections.Generic;
using System.Text;

namespace Proyecto
{
    /// <summary>
    /// Clase para manipular la estructura de dato "pila fija secuencial"
    /// </summary>
    /// <typeparam name="T">
    /// La clase es de tipo genérico
    /// </typeparam>
    public class MyFixedSequentialStack<T>:MySequentialSatck<T>
    {
   
        /// <summary>
        /// Creo una nueva instancia de la pila con el parámetro recibido .
        /// </summary>
        /// <param name="length">
        /// El parámetro que va a recibir es la longitud de la pila
        /// </param>
        public  MyFixedSequentialStack(int length):base() 
        {
            if (length <= 0)
                throw new ArgumentOutOfRangeException("Longitud fuera de rango");
            else
                myStack = new MyFixedArrayList<T>(length);
        }

        /// <summary>
        /// Crea una nueva instancia de la pila .
        /// </summary>
        public MyFixedSequentialStack()
            : base()
        {
            myStack = new MyFixedArrayList<T>();
        }
      
    }
}
