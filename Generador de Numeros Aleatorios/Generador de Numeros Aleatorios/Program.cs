using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;

namespace Generador_de_Numeros_Aleatorios
{
    class Program
    {
        
        
        
        private static void Generate(int cant)
        {
          

            try
            {
                var existSeed = new HashSet<long>();
               Console.SetOut(new StreamWriter("ramdon numbers.txt")); 
                
                long seed = DateTime.Now.Ticks;
                int c = 0;
                while (c<cant)
                {
                   
                    string value = seed.ToString();

                    if (value.Length < 5)
                    {
                        seed = DateTime.Now.Ticks;
                        continue;
                    }

                    int middle = value.Length/2;
                    long number = long.Parse(value.Substring(middle - 2, middle + 2));
                    c++;
                    if (existSeed.Contains(number))
                    
                    {
                        Console.WriteLine("0.{0}-{1}", number, c);
                        seed = DateTime.Now.Ticks;
                       
                    }

                    else
                    {
                        seed = number*number;
                        existSeed.Add(number);
                        Console.WriteLine("0.{0}-{1}", number,c);
                       
                    }

                }
            }
            catch(Exception e)
            {
                Console.WriteLine(e.Message);
            }
            finally
            {
                Console.Out.Flush();
            }










        }

        static void Main(string[] args)
        {

           
                Generate(30);
            
          
        }
    }
}
