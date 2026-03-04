using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace actividad_10__05
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Cree un diccionario que almacene usuario y contraseña. Imprima la contraseña de un usuario específico.");
            Dictionary<string,string>validar=new Dictionary<string,string>();
            string usuario;
            string contra;
            int opcion;
            do
            {
                Console.WriteLine("1. ingresar usuario");
                Console.WriteLine("2. ver contrasena");
                Console.WriteLine("0. salir");
                int.TryParse(Console.ReadLine(), out opcion);
                switch (opcion)
                {
                    case 1:




                        Console.WriteLine($"Ingrese usuario");
                        usuario = Console.ReadLine();
                        if (validar.ContainsKey(usuario))
                        {
                            Console.WriteLine("usuario ya existen");
                        }
                        else
                        {
                            Console.WriteLine("ingrese contrasena:");
                            contra= Console.ReadLine();
                            validar .Add(usuario,contra);

                        }

                        break;
                    case 2:
                        bool val=false;
                        while (val != true)
                        {


                            Console.WriteLine("ingrese el usuario que desea ver contrasena");
                            usuario = Console.ReadLine();
                            if (validar.ContainsKey(usuario))
                            {
                                Console.WriteLine("el " + usuario + " su contrasena es:" + validar[usuario]);
                                val = true;
                            }
                            else
                            {
                                Console.WriteLine("usuario no existente");
                            }
                        }
                            break;
                    default:
                        Console.WriteLine("ingrese valor valido");
                        break;
                }

            }
            while (opcion != 0);
            Console.WriteLine("hasta luego");

        }
    }
}
