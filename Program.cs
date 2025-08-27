using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ValidacionesTiposDatos
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string cadena;
            int numEnt;
            float numDec;
            long numLong;
            Console.Write("NUMERO ENTERO : ");
            cadena = Console.ReadLine();

            Validaciones.Validar(cadena, out numEnt);

            Console.Write("NUMERO DECIMAL : ");
            cadena = Console.ReadLine();

            Validaciones.Validar(cadena,out numDec);

            Console.Write("NUMERO LONG : ");
            cadena = Console.ReadLine();

            Validaciones.Validar(cadena, out numLong);

        }
    }
}
