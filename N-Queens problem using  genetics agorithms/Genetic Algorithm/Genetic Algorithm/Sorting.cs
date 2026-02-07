using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace GeneticAlgorithms
{
        
         static class Sorting
        {


         


            static int Particionar(List<Individuo> lista, int ini, int fin)
            {
                Individuo x = lista[ini];
                int q = ini;
                for (int s = ini + 1; s <= fin; s++)
                    if (x.Heuristic>lista[s].Heuristic)
                    {
                        q++;
                        Individuo aux = lista[q];
                        lista[q] = lista[s];
                        lista[s] = aux;
                    }
                
                Individuo aux1 = lista[q];
                lista[q] = lista[ini];
                lista[ini] = aux1;
                return q;
            }

            static public void QuickSort(List<Individuo> lista)
            
            {
                QuickSortAux(lista, 0, lista.Count - 1);
            }


            static  void QuickSortAux(List<Individuo> lista, int ini, int fin)
            {
                if (ini > fin) return;
                else
                {
                    int pivote = (ini + fin) / 2;
                    Individuo aux = lista[ini];
                    lista[ini] = lista[pivote];
                    lista[pivote] = aux;


                    pivote = Particionar(lista, ini, fin);

                    QuickSortAux(lista, ini, pivote - 1);
                    QuickSortAux(lista, pivote + 1, fin);
                }
            }
          
        }
    }

