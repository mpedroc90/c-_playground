using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Grafo;
using Grafo.Algoritmo;

namespace Prueba
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Probando grafo");
            Grafo<char> grafo = new Grafo<char>();

            grafo.AdicionarNodo('a');
            grafo.AdicionarNodo('b');
            grafo.AdicionarNodo('c');
            grafo.AdicionarNodo('d');
            grafo.AdicionarNodo('e');
            grafo.AdicionarNodo('f');
            grafo.AdicionarNodo('g');
            grafo.AdicionarNodo('z');

            Console.WriteLine("Revisando si inserto nodo");
            foreach(var item in grafo.NodosColeccion)
                Console.Write(item.Valor+",");
            Console.WriteLine();

            grafo.AdicionarArista('a', 'b', 2);
            grafo.AdicionarArista('a', 'f', 1);
            grafo.AdicionarArista('b', 'a', 2);
            grafo.AdicionarArista('b', 'c', 2);
            grafo.AdicionarArista('b', 'd', 2);
            grafo.AdicionarArista('b', 'e', 4);

            grafo.AdicionarArista('c', 'b', 2);
            grafo.AdicionarArista('c', 'e', 3);
            grafo.AdicionarArista('c', 'z', 1);

            grafo.AdicionarArista('d', 'b', 2);
            grafo.AdicionarArista('d', 'e', 4);
            grafo.AdicionarArista('d', 'f', 3);


            grafo.AdicionarArista('e', 'b', 4);
            grafo.AdicionarArista('e', 'c', 3);
            grafo.AdicionarArista('e', 'd', 4);
            grafo.AdicionarArista('e', 'g', 7);


            grafo.AdicionarArista('f', 'a', 1);
            grafo.AdicionarArista('f', 'd', 3);
            grafo.AdicionarArista('f', 'g', 5);

            grafo.AdicionarArista('g', 'f', 5);
            grafo.AdicionarArista('g', 'e', 7);
            grafo.AdicionarArista('g', 'z', 6);

            grafo.AdicionarArista('z', 'c',1);
            grafo.AdicionarArista('z', 'g', 6);

            Console.WriteLine("Revisando si arista");
            foreach (var item in grafo.AristaColeccion)
                Console.WriteLine(item);
            Console.ReadLine();
            


            //Probando Disjktra
            Console.WriteLine("Revisando Disjktra");
            Disjktra<char> D = new Disjktra<char>(grafo, new Nodo<char>('a'));

            Console.WriteLine(D[new Nodo<char>('z')]);
            Console.WriteLine(D[new Nodo<char>('e')]);
            Console.ReadLine();
          

            
        }
    }
}
