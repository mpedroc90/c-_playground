using System;
using System.Collections.Generic;
using System.Text;

namespace MyList
{
   public class MyNode<T>
    {
        protected  T data;
        
        protected MyNode<T> next;

        /// <summary>
        /// Get or set the next of element of the list.
        /// </summary>
        public MyNode<T> Next
        {
            get { return next; }
            set { next = value; }
        }

        /// <summary>
        /// Get or Set the data of this node.
        /// </summary>
        public T Data
        {
            get { return data; }
            set { data = value; }
        }

       public MyLinkedList<T> MyLinkedList
       {
           get
           {
               throw new System.NotImplementedException();
           }
           set
           {
           }
       }

        /// <summary>
        /// Create a node  with the data.
        /// </summary>
        /// <param name="data"> data of the node</param>
        public MyNode(T data) 
        {
            this.data=data;
            next = null;
        }
        
        /// <summary>
        /// Create a node with the data and  a reference tp the next position
        /// </summary>
        /// <param name="data">data of the node</param>
        /// <param name="next">The node to do the reference</param>
        public MyNode(T data, MyNode<T> next)
        {
            this.data=data;
            this.next = next;

        }
       
        /// <summary>
        /// Create the Node by default
        /// </summary>
        public MyNode()
        {
            this.data=default(T);
            next = null;
        }




    }
}
