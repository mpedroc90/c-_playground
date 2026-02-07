using System;
using System.Collections.Generic;
using System.Text;

namespace MyList
{
    public class MyDinamicList<T>:SequentialList<T>
    {
        public readonly double FactorGrowIncrease;
        
        /// <summary>
        /// Built the object 
        /// </summary>
        /// <param name="factorGrowIncrease">Stablish the length of the array </param>
        public MyDinamicList(double factorGrowIncrease)
            : base()
        {
            FactorGrowIncrease = factorGrowIncrease;
            values = new T[1];
            Grow();
        }

      
        public MyDinamicList()
        : base()
        {
            FactorGrowIncrease = 1.1;
         
            values= new T[1];
            Grow();

        }



        /// <summary>
        ///  Rise the length of the array
        /// </summary>
        protected virtual void Grow ()
        {
            double aux = (double)FactorGrowIncrease*values.Length  ;
            
            T[] array = new T[(int)Math.Ceiling(aux)];
            values.CopyTo(array,0);
            values = array;
        }

        /// <summary>
        /// Add the item at the end of the list.
        /// </summary>
        /// <param name="item"></param>
        public override void Add(T item)
        {
            if (count==values.Length)
           		 Grow();
            values[count++] = item;
            
            
        }
       
        /// <summary>
        /// Insert a Item in a specific position
        /// </summary>
        /// <param name="index">the position to store the item</param>
        /// <param name="item">the item to store</param>
        public override void Insert(int index, T item)
        {
            if (count == values.Length)
                Grow();  
            if (index >= 0 && index <= count)
            {
                 
                    for (int i = count ; i > index; i--)
                        values[i] = values[i - 1];
                    values[index] = item;
                    count++;
                }
                else
                    throw new IndexOutOfRangeException("El Indice no se encuentra en el rango del arreglo ");
            
        }

       
    }
}
