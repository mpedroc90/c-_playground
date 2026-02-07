using System;
using System.Collections.Generic;
using System.Text;

namespace Proyecto
{

    /// <summary>
    /// Clase para manipular la estructura de dato "Lista Fija".
    /// </summary>
    /// <typeparam name="T">
    /// El tipo de parámetro que utilizamos es genérico.
    /// </typeparam>
    public  class MyFixedArrayList<T>:MyArrayList<T>
    {

        /// <summary>
        /// Declaro una constante que va a ser el número de posiciones de mi lista por defecto. 
        /// </summary>
        public const int ValueDefault = 1000;

        /// <summary>
        /// Creo una nueva instancia de la lista
        /// </summary>
        public MyFixedArrayList()
            : base()
        {
            myArrayList = new T[ValueDefault];
        }

        /// <summary>
        /// Creo una nueva instancia de la lista con el parámetro recibido
        /// </summary>
        /// <param name="length">
        /// El parámetro que va a recibir va a ser la longitud de la lista 
        /// </param>
        public MyFixedArrayList(int length)
            : base()
        {
            if (length <= 0)
                throw new ArgumentOutOfRangeException("La longitud de la lista está fuera de rango");
            else
                myArrayList = new T[length];
        } 

       
       #region Métodos y propiedades que se implementan en esta clase .

    
        /// <summary>
        /// Método que te inserta un elemento en la lista según la posición especificada.
        /// O(n)
        /// </summary>
        /// <param name="index">
        /// Recibe como parámetro la posición donde se desea ubicar el objeto a insertar.
        /// </param>
        /// <param name="item">
        /// Recibe como parámetro el objeto que va a insertar.
        /// </param>
        public override void Insert(int index, T item)
        {
            if (!IsFull)
            {   
                if (index >= 0 && index < count)
                {
                    for (int i = count; i > index; i--)
                        myArrayList[i] = myArrayList[i - 1];
                    myArrayList[index] = item;
                    count++;
                }
                else
                    throw new InvalidOperationException("La posición no está en el rango estimado");
                 
            }
            else
            throw new InvalidOperationException("La lista está llena");
            
                
        }

        /// <summary>
        /// Propiedad que te permite saber si la lista está llena. O(1)
        /// </summary>
        public override bool IsFull
        {
            get { return count == myArrayList.Length ; }
        }

        /// <summary>
        /// Método que te permite adicionar un elemento en la última posición.
        /// O(1)
        /// </summary>
        /// <param name="item">
        /// Recibe como parámetro el objeto que va a adicionar. 
        /// </param>
        public override void Add(T item)
        {
            if (!IsFull)
                myArrayList[count++] = item;
            else
                throw new InvalidOperationException("La lista está llena");
        }


        #endregion

    }
}
