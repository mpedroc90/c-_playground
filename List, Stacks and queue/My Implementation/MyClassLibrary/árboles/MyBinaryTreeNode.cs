using System;
using System.Collections.Generic;
using System.Text;

namespace Proyecto
{
    public class MyBinaryTreeNode<T>:MyNode<T>
    {
        IBinaryTree<T> leftChild;
        IBinaryTree<T> rightChild;

        public IBinaryTree<T> LeftChild
            {
                get { return leftChild;}
                set { leftChild = value; }
            }
         
        public IBinaryTree<T> RightChild
            {
                get { return  rightChild;;}
                set {  rightChild = value; }
            }

      

         public MyBinaryTreeNode(T values)
                : base(values)
            {
                leftChild = null;
                rightChild = null;

            }

        public MyBinaryTreeNode(T values,IBinaryTree<T> pleftChild )
            : base(values)
        {
            leftChild = pleftChild;
            rightChild = null;

        }
          public MyBinaryTreeNode(T values,IBinaryTree<T> pleftChild, IBinaryTree<T> prightChild)
            : base(values)
        {
            leftChild = pleftChild;
            rightChild = prightChild;

        }
    }
}
