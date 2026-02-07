using System;
using System.Collections.Generic;
using System.Text;
using Proyecto;

namespace Proyecto
{
    public class MyBinaryTree<T> : MyTree<T>, IBinaryTree<T>
    {

        public MyBinaryTree(T value)
            : base()
        {
            myRoot = new MyBinaryTreeNode<T>(value);

        }

        public MyBinaryTree(T value, IBinaryTree<T> leftChild, IBinaryTree<T> rightChild)
        {

            myRoot = new MyBinaryTreeNode<T>(value, leftChild, rightChild);

        }

        public override bool IsLeaf { get { return (LeftChild == null && RightChild == null); } }

        public override IEnumerable<ITree<T>> Childs
        {
            get
            {
                if (LeftChild != null)
                    yield return LeftChild;
                if (RightChild != null)
                    yield return RightChild;
              
            }
        }


        #region Miembros de IBinaryTree<T>

        public IBinaryTree<T> LeftChild
        {
            get
            {
                if (!IsEmpty) return (myRoot as MyBinaryTreeNode<T>).LeftChild;
                else throw new InvalidOperationException("El árbol está vacío.");

            }
            set
            {
                if (!IsEmpty) (myRoot as MyBinaryTreeNode<T>).LeftChild = value;
                else throw new InvalidOperationException("El árbol está vacío.");

            }
        }

        public IBinaryTree<T> RightChild
        {
            get
            {
               if(!IsEmpty) return (myRoot as MyBinaryTreeNode<T>).RightChild;
               else throw new InvalidOperationException("El árbol está vacío.");
               
            }
            set
            {
               if(!IsEmpty) (myRoot as MyBinaryTreeNode<T>).RightChild = value;
               else throw new InvalidOperationException("El árbol está vacío.");
               
            }
        }

        public IEnumerable<T> InOrder
        {
            get
            {
                if (LeftChild != null)
                    foreach (T t in LeftChild.InOrder)
                        yield return t;
                yield return Data;
                if (RightChild != null)
                    foreach (T t in RightChild.InOrder)
                        yield return t;

            }
        }

        #endregion

      

        #region Miembros de MyCollection
       
        public override void Add(T item)
        {
            if (LeftChild == null) LeftChild = new MyBinaryTree<T>(item);
            else
            {
                if (RightChild == null) RightChild = new MyBinaryTree<T>(item);
                else throw new InvalidOperationException("Existe hijo derecho e izquierdo");
            }
        }
        public override bool Remove(T item)
        {
            if (!IsEmpty) 
            {
                if (myRoot.Data.Equals(item))
                { Clear(); return true; }
                else 
                   return RemoveChilds(item);

            }
            else return false;
                
        }
        public virtual bool RemoveChilds(T item)
        {
            if (LeftChild != null)
            {
                if (LeftChild.Data.Equals(item))
                    LeftChild = null; return true;
            }
            else
            {
                if (RightChild != null)
                    if (RightChild.Data.Equals(item))
                        RightChild = null; return true;
            }
        }
        
        #endregion
    }
}

