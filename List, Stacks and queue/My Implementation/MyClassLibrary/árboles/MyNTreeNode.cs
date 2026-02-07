using System;
using System.Collections.Generic;
using System.Text;

namespace Proyecto
{
     public class MyNTreeNode<T> : MyNode<T>
        {

            protected MyList<INTree<T>> child;
            
            public MyList<INTree<T>> Child
            {
                get { return child; }
                set { child = value; }
            }

      
     
            public MyNTreeNode(T values)
                : base(values)
            {
                Data = values;
                child = new MyInfiniteArrayList<INTree<T>>();
            }
        }
}
