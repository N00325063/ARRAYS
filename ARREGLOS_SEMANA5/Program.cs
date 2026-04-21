using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization.Formatters;
using System.Text;
using System.Threading.Tasks;

namespace ARREGLOS_SEMANA5
{
    internal class Program
    {
        static void Main(string[] args)
        {
            /*
            int[] Notas = new int[7];
            string[] Cursos = new string[7];
            string[] IntegrantesCurso=new string[28];
            bool [] AsistenciasClase=new bool[32];
            decimal [] IngresosMensuales= new decimal[12];
            decimal[] GastosMensuales=new decimal[12];
            double[] TiempoClase=new double[2];*/
            string[] Productos = new string[10];
            int opcion;
            do 
            {
                Console.WriteLine("MENU");
                Console.WriteLine("1. Insertar ");
                Console.WriteLine("2. Buscar ");
                Console.WriteLine("3. Modificar ");
                Console.WriteLine("4. Eliminar ");
                Console.WriteLine("5. Mostrar ");
                Console.WriteLine("0. Salir ");
                Console.WriteLine("Opcion: ");
                opcion = int.Parse(Console.ReadLine());
                switch (opcion) 
                {
                    case 1:
                        for(int i=0;i<Productos.Length;i++)
                        {
                            Console.WriteLine("Ingrese el producto ");
                            Productos[i] = Console.ReadLine();
                        }
                        break;

                    case 2:
                        Console.WriteLine("Ingrese el producto a buscar: ");
                        string buscar = Console.ReadLine();
                        for(int i=0; i<Productos.Length;i++)
                        {
                            if (Productos[i] == buscar) 
                            {
                                Console.WriteLine("Producto encontrado en la posicion :" + i);
                            }
                            else 
                            {
                                Console.WriteLine("Producto no encontrado: ");
                            }
                        }
                        break;

                    case 3:
                        Console.WriteLine("Ingrese producto a modificar ");
                        string mod = Console.ReadLine();
                        for (int i=0;i < Productos.Length;i++)
                        {
                            if (Productos[i] == mod) 
                            {
                                Console.WriteLine("Ingrese nuevo nombre");
                                Productos[i] = Console.ReadLine();
                                Console.WriteLine("Producto modificado");
                                break;
                            }
                            else 
                            {
                                Console.WriteLine("Producto no encontrado");
                            }
                        }
                        break;
                        
                    case 4:
                        Console.WriteLine("Ingrese el producto a eliminar ");
                        string eliminar = Console.ReadLine();
                        for (int i = 0;i < Productos.Length; i++) 
                        {
                            if (Productos[i]== eliminar) 
                            {
                                for (int j=0; j<Productos.Length; j++) 
                                {

                                }
                            }
                        }
                        break;
                }
            }
            while (opcion!=0);
        }
    }
}
