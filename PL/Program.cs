using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Remoting.Messaging;
using System.Text;
using System.Threading.Tasks;

namespace PL
{
    public class Program
    {   

        static void Main(string[] args)
        {

            // Bool para tener control de flujo en el while
            bool closeMenu = false;
           

            // Menu de Aplicacion CRUD
            while (!closeMenu) {

                //Mostrar el Menu

                Console.WriteLine("================= CRUD ====================");
                Console.WriteLine("1.Agregar Usuario");
                Console.WriteLine("2.Eliminar Usuario");
                Console.WriteLine("3.Editar Usuario");
                Console.WriteLine("4.Mostrar Usuarios");
                Console.WriteLine("5.Buscar Usuario por ID");
                Console.WriteLine("6.Salir de Crud");
                Console.WriteLine("Selecciona una opcion:");

                int userAction = Convert.ToInt32(Console.ReadLine());

                Console.Clear();

                switch (userAction) {

                    case 1:

                        // AGREGAR USUARIO 
                        //PL.Usuario.Add();
                        //PL.Usuario.AddEF();
                        PL.Usuario.AddEFSP();

                        break;
                    case 2:

                        // ELIMINAR USUARIO 
                        //PL.Usuario.Delete();
                        //PL.Usuario.DeleteEF();
                        PL.Usuario.DeleteEFSP();

                        break;
                    case 3:

                        // ACTUALIZAR DATOS DE USUARIO
                        //PL.Usuario.Update();
                        //PL.Usuario.UpdateEF();
                        PL.Usuario.UpdateEFSP();
                        break;

                    case 4:

                        // MOSTRAR A TODOS LOS USUARIOS 
                        //PL.Usuario.GetAll();
                        //PL.Usuario.GetAllEF();
                        PL.Usuario.GetAllEFSP();

                        break;
                    case 5:

                        // MOSTRAR REGISTRO POR ID
                        //PL.Usuario.GetById();
                        //PL.Usuario.GetByIdEF();
                        PL.Usuario.GetByIdEFSP();

                        break;
                    case 6:
                        PL.Usuario.LeerConsola2();
                        break;
                        
                    case 7:
                        // Control del Ciclo, se termina.
                        closeMenu = true;
                        break;
                    default:
                        Console.WriteLine("Opcion no valida, intenta de nuevo");
                        break;
                }
                Console.WriteLine("Presiona cualquier tecla para continuar..");
                Console.ReadKey();
                Console.Clear();
            }

        }
    }
}
