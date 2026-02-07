using System;
using System.Collections.Generic;
using System.Text;

namespace Proyecto
{
    public class MyNTree<T>:MyTree<T>,INTree<T>
    {

        public MyList<INTree<T>> MyChild
        {
            get { return (myRoot as MyNTreeNode<T>).Child; }
            set { (myRoot as MyNTreeNode<T>).Child = value; }
        }
        public MyNTree(T pData):base()
        {
            myRoot = new MyNTreeNode<T>(pData);
        }
        public override bool IsLeaf 
        {
            get 
            {
                if (!IsEmpty) return MyChild.Count == 0;
                else return false;

            }
        }

        public virtual void RemoveAt(int index)
        {
            MyChild.RemoveAt(index);
        }
        public override void Add(T item)
        {
            MyChild.Add(new MyNTree<T>(item));
        }
        public override bool Remove(T item)
        {
            return MyChild.Remove(new MyNTree<T>(item));
        }
        public override IEnumerable<ITree<T>> Childs
        {
            get
            {
                if (!IsEmpty)
                    foreach (MyTree<T> var in MyChild)
                        yield return var;
                else
                    throw new ArgumentNullException("El árbol está vacío");
            }
        }

        public MyNTreeNode<T> MyNTreeNode
        {
            get
            {
                throw new System.NotImplementedException();
            }
            set
            {
            }
        }
    }
}
