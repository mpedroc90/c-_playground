using System;
using System.Collections.Generic;
using System.Text;

namespace MyStack
{
    class MySequentialStack<T>:MyStack<T>
    {
        public MySequentialStack() { }
        public override void Push(T item)
        {
            list.Add(item);
        }

        public override T Pop()
        {
            T aux = Peek;
            list.RemoveAt(list.Count - 1);
            return aux;

        }

        public override T Peek
        {
            get { return list[list.Count - 1]; } 
        }

        public override IEnumerator<T> GetEnumerator()
        {
            for (int i = Count - 1; i >= 0; i--)
                yield return list[i];
        }

        
    }
}
