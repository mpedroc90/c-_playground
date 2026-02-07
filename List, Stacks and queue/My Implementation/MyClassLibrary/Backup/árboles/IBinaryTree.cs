using System;
using System.Collections.Generic;
using System.Text;

namespace Proyecto
{
   public interface IBinaryTree<T>:ITree<T>
    {
        IBinaryTree<T> LeftChild { get;set; }
        IBinaryTree<T> RightChild { get;set;}
        /// <summary>
        /// Prototipo del iterador que recorre el árbol devolviendo de manera intercalada hijo -padre- hijo
        /// </summary>
        IEnumerable<T> InOrder { get;}
    }
}
