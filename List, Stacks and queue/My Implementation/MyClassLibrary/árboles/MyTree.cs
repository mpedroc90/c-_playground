using System;
using System.Collections.Generic;
using System.Text;
using Proyecto;

namespace Proyecto
{
    public abstract class MyTree<T> : MyCollection<T>, ITree<T>
    {
        /// <summary>
        /// Declaro una variable raíz ,que almacena la información del árbol
        /// </summary>
        protected MyNode<T> myRoot;


        public override bool Contains(T item)
        {
            foreach (T aux in this)
                if (aux.Equals(item))
                    return true;
            return false;

        }

        /// <summary>
        /// Prototipo de la propiedad que almacena la información del árbol
        /// /// </summary>
        public virtual T Data
        {
            get
            {
                if (!IsEmpty) return myRoot.Data;
                else throw new InvalidOperationException("El árbol está vacío.");
               
                
            }
            set
            {
                if (!IsEmpty) myRoot.Data = value;
                else myRoot = new MyNode<T>(value); 
            }
        }

        /// <summary>
        /// Prototipo de la propiedad que almacena la información de la raíz del árbol
        /// /// </summary>
        public virtual T MyRoot
        {
            get
            {
                if (!IsEmpty)
                    return myRoot.Data;
                else
                    throw new NullReferenceException("El árbol esta vacio");
            }
            set
            {
                if (!IsEmpty)
                    myRoot.Data = value;
                else
                    throw new NullReferenceException("El arbol no existe");
            }
        }

        /// <summary>
        /// Creo una nueva instancia del árbol
        /// </summary>
        public MyTree() { }

        public virtual IEnumerable<T> PreOrder
        {
            get
            {
                yield return myRoot.Data;
                foreach (MyTree<T> var in Childs)
                    foreach (T aux in var.PreOrder)
                        yield return aux;
            }
        }
        public virtual IEnumerable<T> PostOrder
        {
            get
            {
                foreach (MyTree<T> var in Childs)
                    foreach (T aux in var.PostOrder)
                        yield return aux;
                yield return myRoot.Data;
            }
        }
        public abstract IEnumerable<ITree<T>> Childs { get; }
        public virtual int HeightTree
        {
            get

            {
                if (!IsEmpty)
                {
                    int aux = 0;
                    foreach (MyTree<T> var in Childs)
                        aux += var.HeightTree;
                    return aux + 1;
                }
                else
                    return 0;
            }
        }
        public abstract bool IsLeaf { get; }
        public override int Count
        {
            get
            {
                int count = 0;
                foreach (MyTree<T> var in Childs)
                    count += var.Count;
                return count + 1;
            }
        }
        public override bool IsEmpty
        {
            get { return myRoot == null; }

        }
        public override void Clear()
        {
            myRoot = null;
        }
    

        /// <summary>
        /// Iterador que recorre todo el árbol
        /// </summary>
        /// <returns>
        /// Devuelve cada elemento del árbol
        /// </returns>
        public override IEnumerator<T> GetEnumerator()
        {
            MyQueue<MyTree<T>> cola = new MyInfiniteSequentialQueue<MyTree<T>>();
            cola.EnQueue(this);
            while (!cola.IsEmpty)
            {
                MyTree<T> tree = cola.DeQueue();
                yield return tree.Data;
                foreach (MyTree<T> child in tree.Childs)
                    cola.EnQueue(child);
            }

        }
    }
       
}