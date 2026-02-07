using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;

namespace WindowsFormsApplication1
{
    internal class RamdonNumbers
    {
        private HashSet<long> existSeed = new HashSet<long>();

        private StreamWriter _file;

        private long seed= DateTime.Now.Ticks; 

        public void Clear()
        {
            existSeed.Clear();
            seed = DateTime.Now.Ticks; 
        }

        public IEnumerable<double> Save(string fileName)
        {

            _file = new StreamWriter(fileName);
            foreach (var l in existSeed)
            {
                yield return double.Parse("0," + l);
                _file.WriteLine(l);
            }

            _file.Flush();

        }


        public double NextNumber
        {
            get
            {

                aaaa:
                string value = seed.ToString();

                if (value.Length < 5)
                {
                    seed = DateTime.Now.Ticks;
                    goto aaaa;
                }


                int middle = value.Length/2;
                long number = long.Parse(value.Substring(middle - 2, middle + 2));

                //cantidad generada hasta el momento
                if (existSeed.Contains(number))
                    seed = DateTime.Now.Ticks;
                else
                {
                    seed = number*number;

                    existSeed.Add(number);


                }
                return number/(double)Math.Pow(10,number.ToString().Length);
            }
        }

        public IEnumerable<double> GenerateAndSave(int cant, string fileName, bool keepBeforeElements = false)
        {

            if (keepBeforeElements)
                foreach (var d in Save(fileName)) ;
             else
            {
                _file = new StreamWriter(fileName);
                existSeed = new HashSet<long>();
            }

             int c = 0;
            while (c++ < cant)
            {
                
               double aux = NextNumber;
               yield return aux;
               _file.WriteLine("{0}", aux);
            
            }


            _file.Flush();
            _file.Close();





        }



    }
}
