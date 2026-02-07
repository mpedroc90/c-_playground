using System;
using System.Collections.Generic;
using System.Text;

namespace MyList
{
    public class MySimpleLinkedList<T>:MyLinkedList<T>
    {
        public MySimpleLinkedList() : base() {  }

        public override void Add(T item)
        {
            MyNode<T> Aux = new MyNode<T>(item);
            
            if (IsEmpty)
                First = Last = Aux;
            else
            {
                Last.Next = Aux;
                Last = Aux;

            }
            count++;
        }

        public override void Insert(int index, T item)
        {
            if (index >= 0 && index <= count)
            {

                if (count == index)
                    this.Add(item);
                else
                {
                    int k = 0;
                    MyNode<T> Current = First;
                    while ( k < index - 1) 
                    { Current = Current.Next; k++; }
                    MyNode<T> aux = new MyNode<T>(item, Current.Next);
                    Current.Next = aux;
                    count++;
                }
            }
            else
                throw new IndexOutOfRangeException("El Indice no se encuentra en el rango de la lista ");
        }

        public override void RemoveAt(int index)
        {
                if (index >= 0 && index < count)
                {
                    if (count == 1)
                         this.Clear();
                    else
                         if (index == 0)
                         {
                             First = First.Next;
                         }
                         else
                         {
                             MyNode<T> Current = First;
                             for (int i = 0; i <  index-1 ; i++)
                                 Current = Current.Next; 
                            
                             Current.Next = Current.Next.Next;
                             if (index == count-1)
                                 Last = Current.Next;
                            
                         }
                     count--;
                }
                else
                    throw new IndexOutOfRangeException("El Indice no se encuentra en el rango de la lista ");
            
        }

        

    }
}
