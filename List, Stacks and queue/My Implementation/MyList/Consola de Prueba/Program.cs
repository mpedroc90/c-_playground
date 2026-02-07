/*
 * Creado por SharpDevelop.
 * Usuario: Info
 * Fecha: 19/10/2010
 * Hora: 2:08
 * 
 * Para cambiar esta plantilla use Herramientas | Opciones | Codificación | Editar Encabezados Estándar
 */
using System;
using System.Collections.Generic;
using MyList;

namespace Consola_de_Prueba
{
	class Program
	{
		public static void Main(string[] args)
		{
           MyList<int> test = new MySimpleCircularLinkedList<int>();
            
            int[] array = new int[7];
            test.Insert(0, 1);
            test.Add(2);
            test.Add(3);
            test.Add(4);
            test.Insert(4,564654654);
            test.Add(5);
            test.Add(6);
            test.Add(7);
            test.Insert(8, 8);
            
            test.CopyTo(array, 2);
                               
            foreach (int var in test)
            {
                Console.WriteLine(var);
            }
             Console.WriteLine();
            foreach (int var in array)
            {
                Console.WriteLine(var);    
            }
            
            

			Console.ReadKey(true);
		}
	}
}
