using System;
using System.Collections.Generic;
using System.Text;

namespace Proyecto
{

    /// <summary>
    /// Clase para manipular la estructura de dato " pila secuencial infinita" .  
    /// </summary>
    /// <typeparam name="T">
    /// La clase es de tipo genérico.
    /// </typeparam>
    public class MyInfiniteSequentialStack<T>:MySequentialSatck<T>
    {
        /// <summary>
        /// Propiedad que me devuelve el factor de crecimiento.
        /// </summary>
        public int MyGrow
        {
            get { return (myStack as  MyInfiniteArrayList<T>).MyGrow; }
          
        }

        /// <summary>
        /// Creo una nueva instancia de la pila.
        /// </summary>
        public MyInfiniteSequentialStack(int growList)
            : base()
        {
            myStack = new MyInfiniteArrayList<T>(growList);
        }

        /// <summary>
        /// Creo una nueva instancia de la pila con el parámetro recibido .
        /// </summary>
        /// <param name="growList">
        /// Recibe el número en que se va a inicializar el factor de crecimiento
        /// </param>
        public MyInfiniteSequentialStack(int lenght,int growList)
           : base()

        {
            if (growList >= 1)
                myStack = new MyInfiniteArrayList<T>(lenght,growList);
            else
                throw new ArgumentOutOfRangeException("Factor de crecimiento fuera de rango");
        }

   
       
    }
}
