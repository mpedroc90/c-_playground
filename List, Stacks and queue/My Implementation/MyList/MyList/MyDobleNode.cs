using System;
using System.Collections.Generic;
using System.Text;

namespace MyList
{
   public class MyDoubleNode<T>:MyNode<T>
    {
        protected MyDoubleNode<T> previous;
        
        public MyDoubleNode<T> Previous
        {
            get { return previous; }
            set { previous = value; }
        }

       public MyDoubleLinkedList<T> MyDoubleLinkedList
       {
           get
           {
               throw new System.NotImplementedException();
           }
           set
           {
           }
       }
   
        public MyDoubleNode():base()
        {
            previous = null; 
        }
        public MyDoubleNode(T data):base(data)
        {
            previous = null;
        }

        
        public MyDoubleNode(T data, MyDoubleNode<T> next):base (data,next)
            
        {
            this.previous = null;
        }
      
        public MyDoubleNode(T data, MyDoubleNode<T> next, MyDoubleNode<T> previous)
            : base(data,next)
        {
            this.previous = previous;
        }

    }
}
