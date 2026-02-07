using System;
using System.Collections.Generic;
using System.Text;

namespace MyList
{
   public class MyFixedList<T> : SequentialList<T>
    {   
        /// <summary>
        /// default value;
        /// </summary>
        public int DefaultValue = 1000000;
     
        /// <summary>
        /// built the object with a default size
        /// </summary>
        public MyFixedList():base()
        {

            values = new T[DefaultValue];
        }

        /// <summary>
        /// Add the item at the end of the list.
        /// </summary>
        /// <param name="item"></param>
        public override void Add(T item)
        {
            if (!IsFull)
                values[count++] = item;
            else
                throw new OutOfMemoryException("El arreglo esta lleno");
        }
        /// <summary>
        /// Return the capacity of the list
        /// </summary>
        public int Length 
        {
            get { return values.Length; }
        }

        /// <summary>
        /// built the object with a specific length
        /// </summary>
        /// <param name="length">Length to built the List</param>
        public MyFixedList(int length)
            : base()
        {
            values = new T[length];
        }
        
        /// <summary>
        /// Insert a element in a position 
        /// </summary>
        /// <param name="index">index where insert</param>
        /// <param name="item">item to insert</param>
        public override void Insert(int index, T item)
        {
            if (!IsFull)
            {
                if (index >= 0 && index <= count)
                {
                    for (int i = values.Length - 1; i > index; i--)
                        values[i] = values[i - 1];
                    values[index] = item;
                    count++;
                }
                else
                  throw new IndexOutOfRangeException("El Indice no se encuentra en el rango del arreglo ");
            }
            else
                throw new OutOfMemoryException("El arreglo esta lleno");
        }
    
      
        public override bool IsFull
       {
           get
           {
               return count==values.Length;
           }
       }
  
    }
}
