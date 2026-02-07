using System;
using System.Collections.Generic;
using System.Text;

namespace Proyecto
{
    public class Sorting<T>
    {

        public Sorting() { }

        void swap(ref T val1, ref T val2)
        {
            T aux = val1;
            val1 = val2;
            val2 = aux;
        }

        #region  **  BurbleSort **
        static public void BurbleSort(MyList<T> lista, Comparison<T> comparar)
        {
            for (int i = 0; i < lista.Count - 1; i++)
                for (int j = lista.Count - 1; j > i; j--)
                    if (comparar(lista[j-1], lista[j]) > 0)
                    {
                        T aux = lista[j];
                        lista[j] = lista[j - 1];
                        lista[j - 1] = aux;

                    }
        }
         #endregion

        #region  **  InsertionSort **
        static public void InsertionSort(MyList<T> lista, Comparison<T> comparar)
        {
            for (int j = 1; j < lista.Count; j++)
            {
                T key = lista[j];
                int i = j - 1;
                while (i >= 0 && comparar(lista[i], key) > 0)
                {
                    lista[i + 1] = lista[i];
                    i--;
                }
                lista[i + 1] = key;
            }
        }
         #endregion

        #region  **  MinimumSucessive **
        static public void MinimumSucessive(MyList<T> lista, Comparison<T> comparar)
        {
            for (int i = 0; i < lista.Count - 1; i++)
            {
                T aux = lista[i];
                int pos = i;
                for (int j = i + 1; j < lista.Count; j++)
                    if (comparar(aux, lista[j]) > 0)
                    {
                        aux = lista[j];
                        pos = j;
                    }
                aux = lista[pos];
                lista[pos] = lista[i];
                lista[i] = aux;


            }
        }

        #endregion

        #region  ** MergeSort **

        static public void MergeSort(MyList<T> lista, Comparison<T> comparar)
        {
            MergeSortAux(lista, 0, lista.Count - 1, comparar);
        }
        static protected void MergeSortAux(MyList<T> lista, int ini, int fin, Comparison<T> comparar)
        {

            if (ini < fin)
            {
                int mitad = 0;
                mitad = (ini + fin) / 2;

                MergeSortAux(lista, ini, mitad, comparar);
                MergeSortAux(lista, mitad + 1, fin, comparar);
                Merge(lista, ini, mitad, fin, comparar);
            }

        }
        static private void Merge(MyList<T> lista, int ini, int mitad, int fin, Comparison<T> comparar)
        {
            T[] B = new T[fin - ini + 1];
            int i = ini;
            int k = 0;
            int j = mitad + 1;
            while (i <= mitad && j <= fin)
            {
                if (comparar(lista[j], lista[i]) >= 0)
                    B[k++] = lista[i++];
                else
                    B[k++] = lista[j++];

            }

            while (i <= mitad)
                B[k++] = lista[i++];

            while (j <= fin)
                B[k++] = lista[j++];
            k = 0;
            for (int v = ini; v <= fin; v++)
                lista[v] = B[k++];

        }
        #endregion

        #region  ** QuickSort **
       
        static int Particionar(MyList<T> lista, int ini, int fin, Comparison<T> comparar)
        {
            T x = lista[ini];
            int q = ini;
            for (int s = ini + 1; s <= fin; s++)
            {
                if (comparar(x, lista[s]) > 0)
                {
                    q++;
                    T aux = lista[q];
                    lista[q] = lista[s];
                    lista[s] = aux;
                }
            }
            T aux1 = lista[q];
            lista[q] = lista[ini];
            lista[ini] = aux1;
            return q;

        }
        static public void QuickSort(MyList<T> lista, Comparison<T> comparar) 
        {
            QuickSortAux(lista, 0, lista.Count - 1,comparar);
        }
        static protected void QuickSortAux(MyList<T> lista, int ini, int fin, Comparison<T> comparar)
        {
            if (ini > fin) return;
            else
            {
                int pivote = (ini + fin) / 2;
                T aux = lista[ini];
                lista[ini] = lista[pivote];
                lista[pivote] = aux;


                pivote = Particionar(lista, ini, fin, comparar);

                QuickSortAux(lista, ini, pivote - 1, comparar);
                QuickSortAux(lista, pivote + 1, fin, comparar);
            }
        }
        #endregion

        #region  ** HeapSort **

        static public void HeapSort(MyList<T> lista, Comparison<T> comparar)
        {
            MySequentialHeap<T> aux = new MySequentialHeap<T>(comparar);
            foreach (T var in lista)
                aux.Insert(var);
            lista.Clear();
            while (!aux.IsEmpty)
                lista.Add(aux.RemoveFirst());
        }
        #endregion
    }
}
