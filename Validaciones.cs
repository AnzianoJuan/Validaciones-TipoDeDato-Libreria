using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ValidacionesTiposDatos
{
    internal class Validaciones
    {
        public static void Validar(string cadena,out int numeroEntero)
        {
            while(!int.TryParse(cadena,out numeroEntero))
            {
                Console.Write("INGRESE NUMERO ENTERO : ");
                cadena = Console.ReadLine();
            }
        }

        public static void Validar(string cadena, out float numeroFloat)
        {
            while (!float.TryParse(cadena, out numeroFloat))
            {
                Console.Write("INGRESE NUMERO DECIMAL : ");
                cadena = Console.ReadLine();
            }
        }

        public static void Validar(string cadena, out long numeroLargo)
        {
            while(!long.TryParse(cadena,out numeroLargo))
            {
                Console.Write("INGRESE NUMERO CORRECTO : ");
                cadena = Console.ReadLine();
            }
        }



    }
}
