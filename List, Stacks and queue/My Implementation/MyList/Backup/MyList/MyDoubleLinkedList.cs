using System;
using System.Collections.Generic;
using System.Text;

namespace MyList
{
   public class MyDoubleLinkedList<T>: MyLinkedList<T>
    {
    
       public MyDoubleLinkedList() : base() {  }

       public override void Add(T item)
       {
           MyDoubleNode<T> Aux = new MyDoubleNode<T>(item,null,Last as MyDoubleNode<T>);
           
           if (IsEmpty) First =  Aux;
           else
           Last.Next=Aux;
           Last = Aux;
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
                    MyDoubleNode<T> Current = First as MyDoubleNode<T>;
                    while (k < index - 1)
                    { Current = ( Current.Next as MyDoubleNode<T>); k++; }
                    MyNode<T> aux = new MyDoubleNode<T>(item, Current.Next as MyDoubleNode<T>,Current as MyDoubleNode<T>);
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
                        First =(First.Next as MyDoubleNode<T>);
                    }
                    else if (index == count - 1)
                    {
                        Last = (Last as MyDoubleNode<T>).Previous;
                        Last.Next = null;
                    }
                    else
                    {
                        int k = 0;
                        MyDoubleNode<T> Current = First as MyDoubleNode<T>;
                        while (Current != null && k < index - 1)
                        {
                            Current = (Current.Next as MyDoubleNode<T>);
                            k++;
                        }
                        if (Current.Next.Next != null)
                            (Current.Next.Next as MyDoubleNode<T>).Previous = Current;
                        Current.Next = Current.Next.Next;
                        if (index == count - 1)
                            Last = (Current.Next as MyDoubleNode<T>);

                    }
                     count--;
            }
            else
                throw new IndexOutOfRangeException("El Indice no se encuentra en el rango de la lista ");

        }

       public IEnumerable<T> Reverse()
       {
           MyDoubleNode<T> Current = (Last as MyDoubleNode<T>);
           int k = count - 1;
           while (k>=0)
           {
               yield return Current.Data;
               Current = Current.Previous; 
               k--;
           }
       }


    }
}

