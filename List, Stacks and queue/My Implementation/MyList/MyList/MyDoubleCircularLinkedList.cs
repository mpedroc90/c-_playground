using System;
using System.Collections.Generic;
using System.Text;

namespace MyList
{
   public class MyDoubleCircularLinkedList<T>:MyDoubleLinkedList<T>
    {
        public MyDoubleCircularLinkedList():base() { }
        
        public override void Add(T item) 
        {
            base.Add(item);
            Last.Next = First;
            (First as MyDoubleNode<T>).Previous = (Last as MyDoubleNode<T>);
        }
        public override void RemoveAt(int index)
        {
            base.RemoveAt(index);
            if(index==count-1)
                Last.Next = First;
            (First as MyDoubleNode<T>).Previous = (Last as MyDoubleNode<T>);
            }
    }
}
