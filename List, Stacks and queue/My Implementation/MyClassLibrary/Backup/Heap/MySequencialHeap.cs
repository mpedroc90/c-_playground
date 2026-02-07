using System;
using System.Collections.Generic;
using System.Text;


namespace Proyecto
{
    public class MySequentialHeap<T> : MyHeap<T>
    {

        protected MyList<T> listHeap ;

       
        protected Comparison<T> Delegates;

        public MySequentialHeap(Comparison<T> comparison, int myGrow)
        {
            if (myGrow > 1)
                {
                    listHeap = new MyInfiniteArrayList<T>(myGrow);
                    Delegates = comparison;
                    listHeap.Add(default(T));
                }
                else
                    throw new ArgumentOutOfRangeException("Factor de crecimiento está fuera de rango.");
         }
        public MySequentialHeap(Comparison<T> comparison,int lenght, int myGrow)
        {
            if (myGrow > 1)
            {
                listHeap = new MyInfiniteArrayList<T>(lenght,myGrow);
                Delegates = comparison;
                listHeap.Add(default(T));
            }
            else
                throw new ArgumentOutOfRangeException("Factor de crecimiento está fuera de rango.");
        }
        public MySequentialHeap(Comparison<T> comparison)
        {
            listHeap = new MyInfiniteArrayList<T>();
            Delegates = comparison;
            listHeap.Add(default(T));
       
        }

        public void siftup(int n)
        {
            if (n > 1 && n < listHeap.Count)
            {
                while (n / 2 > 0 && Delegates(listHeap[n], listHeap[n / 2]) < 0)
                {
                    T aux = listHeap[n];
                    listHeap[n] = listHeap[n / 2];
                    listHeap[n / 2] = aux;
                    n /= 2;
                }
            }
        }

        public  override void Insert(T item) 
        {
            int obj = listHeap.Count;
            listHeap.Add(item);
         
            while (obj > 1 && Delegates(listHeap[obj], listHeap[obj / 2]) < 0)
            {
                Swap(obj, obj / 2);
                obj =obj / 2;
            }

        }

       public void DoDownHeap(int n)
        {
            if (n >= 1 && n < listHeap.Count)
            {
                int i = 2 * n;
                while ( i<listHeap.Count && Delegates(listHeap[n], listHeap[i]) > 0 )
                {
                    if ( i+1<listHeap.Count && Delegates(listHeap[i], listHeap[i + 1]) > 0 )
                        i++;
                    if (Delegates(listHeap[n], listHeap[i]) > 0)
                    {
                        T aux = listHeap[n];
                        listHeap[n] = listHeap[i];
                        listHeap[i] = aux;
                    }

                    n = i;
                    i *= 2;
                }


            }
        }

        public override T First
        {
            get
            {
                if (!listHeap.IsEmpty)
                    return listHeap[1];
                else
                    throw new Exception("No hay elementos en el heap");
            }
        }

       public override T RemoveFirst()
        {
         if (!IsEmpty)
            {
              T aux = First;
              listHeap[1] = listHeap[Count];
              RemoveLast();
              DoDownHeap(1);
            return aux;
             }
            else
                throw new InvalidOperationException("No hay elementos en el heap.");

        }

        public override void RemoveLast()
        {
            if (listHeap.Count > 0)
            {
                listHeap.RemoveAt(Count);
            }
            else
                throw new InvalidOperationException("No exixten elementos en el heap.");
        }

        public override void Add(T item)
        {
            Insert(item);
        }

        public  override void Clear()
        {
            listHeap.Clear();
            listHeap.Add(default(T));
            
        }

        public override int Count
        {
            get { return listHeap.Count-1 ; }

        }

        public override bool Remove(T item)
        {
            int pos = -1;
            int i = 1;
            foreach (T listHeap in this)
            {
                if (listHeap.Equals(item))
                {
                    pos = i;
                    break;
                }
                i++;
           }

            if (pos != -1)
            {
         
                    Swap(pos, Count);
                    RemoveLast();
                    DoDownHeap(pos);
                
             
                return true;
            }
            else
                return false;

        }

        public override IEnumerator<T> GetEnumerator()
        {

            MySequentialHeap<T> aux = new MySequentialHeap<T>(Delegates);
            aux = Clone();
            while (!aux.IsEmpty)
                yield return aux.RemoveFirst();
            
        }

        public MySequentialHeap<T> Clone()
        {
                MySequentialHeap<T> aux = new MySequentialHeap<T>(Delegates);
                for (int i = 1; i <= Count ; i++)
                    aux.Insert(listHeap[i]);
                return aux;
    
        }

        protected void Swap(int index1, int index2)
        {
            if (index1 > 0 && index2 >= 0 && index1 < listHeap.Count && index2 < listHeap.Count)
            {
                T aux = listHeap[index1];
                listHeap[index1] = listHeap[index2];
                listHeap[index2] = aux;
            }
            else
                throw new ArgumentOutOfRangeException("Los indices están fuera de rango.");
        }



       
      

     
    }
       
    
}
