using System;
using System.Collections.Generic;
using System.Text;

namespace MyList
{
    public class MySimpleCircularLinkedList<T>:MySimpleLinkedList<T>
    {
        public MySimpleCircularLinkedList():base(){}
        public override void Add(T item)
        {
            base.Add(item);
            Last.Next = First;
        }
        public override void RemoveAt(int index)
        {
            base.RemoveAt(index);
            if(index==count-1)
                Last.Next = First;

        }

    }
}
