using System;
using System.Collections.Generic;
using System.Text;

namespace Proyecto
{

    /// <summary>
    /// Clase para manipular la estructura de dato "lista infinita" .  
    /// </summary>
    /// <typeparam name="T">
    /// La clase es de tipo genérico.
    /// </typeparam>
    public  class MyInfiniteArrayList<T> : MyArrayList<T>
    {
        /// <summary>
        /// Constante que me va a guardar el factor de crecimiento que va a tener la lista por defecto.
        /// </summary>
        public const int DefaultGrowList =2;

        /// <summary>
        /// Variable que va a contener el factor de crecimiento.
        /// </summary>
        private int myGrow;

        /// <summary>
        /// Creo una nueva instancia de la lista con el parámetro recibido
        /// </summary>
        /// <param name="growList">
        /// Recibe el número en que se va a inicializar el factor de crecimiento
        /// </param>
        public MyInfiniteArrayList(int lenght,int growList)
            : base(lenght)
        {
            if (growList >= 1)
                myGrow = growList;
            else
                throw new ArgumentOutOfRangeException("El factor de crecimiento no es el adecuado");
        }
        /// <summary>
        /// Creo una nueva instancia de la lista con el parámetro recibido
        /// </summary>
        /// <param name="growList">
        /// Recibe el número en que se va a inicializar el factor de crecimiento
        /// </param>
        public MyInfiniteArrayList()
            : base()
        {
           
        }

        /// <summary>
        /// Crea una nueva instancia del objeto con el factor de crecimiento 1.1 .
        /// </summary>
        public MyInfiniteArrayList(int growList)
            : base()
        {
            if (growList >= 1)
                myGrow = growList;
            else
                throw new ArgumentOutOfRangeException("El factor de crecimiento no es el adecuado");

        }
       
       #region Métodos y propiedades que se implementan en esta clase .
      
        /// <summary>
        /// Propiedad que me muestra el factor de crecimiento
        /// </summary>
        public int MyGrow
        {
            get { return myGrow; }
        }

        /// <summary>
        /// Método que te inserta un elemento en la lista según la posición especificada.
        /// O(n)
        /// </summary>
        /// <param name="index">
        /// Recibe como parámetro la posición donde se desea ubicar el objeto a insertar.
        /// </param>
        /// <param name="item">
        /// Recibe como parámetro, el objeto que va a insertar.
        /// </param>
        public override void Insert(int index, T item)
        {
            if (index >= 0 && index < Count)
            {
                if (count == myArrayList.Length)
                    Grow();
                for (int i = count; i > index; i--)
                    myArrayList[i] = myArrayList[i - 1];
                myArrayList[index] = item;
                count++;

            }
            else
                throw new IndexOutOfRangeException("El índice fuera de rango");
        }

        /// <summary>
        /// Método que me va ha redimensionar la pila.
        /// O(n)
        /// </summary>
        private void Grow()
        {
            int newLength = myGrow + Count;
            T[] newArray = new T[newLength];
            for (int i = 0; i < Count; i++)
                newArray[i] = myArrayList[i];
            myArrayList = newArray;

        }

        /// <summary>
        /// Método que te permite adicionar un elemento en la última posición.
        /// O(n)
        /// </summary>
        /// <param name="item">
        /// Recibe como parámetro el objeto que va a adicionar. 
        /// </param>
        public override void Add(T item)
        {
            if (myArrayList == null || count == myArrayList.Length)
                Grow();
            myArrayList[count++] = item;
        }

        /// <summary>
        /// Propiedad que te permite saber si la lista está llena.
        /// </summary>
        public override bool IsFull
        {
            get { return false ; }
        }

       #endregion 
    }
}
