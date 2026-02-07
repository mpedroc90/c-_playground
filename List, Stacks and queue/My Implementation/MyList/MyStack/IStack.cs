using System;
using System.Collections.Generic;
using System.Text;

namespace MyStack
{
    interface IStack<T>:ICollection<T>
    {
        
        T Pop();
        void Push(T item);
        T Peek { get;}
        bool IsEmpty { get;}
        bool IsFull {  get;}

    }
}
