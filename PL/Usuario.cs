using BL;
using ML;
using System;
using System.IO;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.XPath;
using System.Text.RegularExpressions;
using DL_EF;
using System.Data.Entity.Core.Common.CommandTrees.ExpressionBuilder;
using System.Linq.Expressions;

namespace PL
{
    public class Usuario
    {
        ML.Result result = BL.Usuario.GetAllUsers();

        //AGREGAR USUARIO

        //pullic static void Add()
        //publlic static void AddEF()
        public static void AddEFSP() {

            ML.Usuario usuario = new ML.Usuario();
            usuario.Rol = new ML.Rol();

            Console.WriteLine("============= AGREGAR USUARIO ==============");

            Console.WriteLine("Ingresa tu nombre");
            usuario.Nombre = Console.ReadLine();

            Console.WriteLine("Ingresa tu apellido paterno");
            usuario.ApellidoPaterno = Console.ReadLine();

            Console.WriteLine("Ingresa tu apellido materno");
            usuario.ApellidoMaterno = Console.ReadLine();

            Console.WriteLine("Ingresa tu correo electronico");
            usuario.Email = Console.ReadLine();

            Console.WriteLine("Ingresa UserName");
            usuario.UserName = Console.ReadLine();

            Console.WriteLine("Ingresa contraseña");
            usuario.Password = Console.ReadLine();

            Console.WriteLine("Ingresa sexo");
            usuario.Sexo = Console.ReadLine();

            Console.WriteLine("Ingresa telefono");
            usuario.Telefono = Console.ReadLine();

            Console.WriteLine("Ingresa celular");
            usuario.Celular = Console.ReadLine();

            Console.WriteLine("Ingresa FechaNacimiento");
            usuario.FechaNacimiento = Console.ReadLine();

            Console.WriteLine("Ingresa CURP");
            usuario.Curp = Console.ReadLine();

            Console.WriteLine("Ingresa IdRol");
            usuario.Rol.IdRol = Convert.ToInt32(Console.ReadLine());


            //ML.Result resultAdd = BL.Usuario.Add(usuario);
            //ML.Result resultAdd = BL.Usuario.AddEF(usuario);
            ML.Result resultAdd = BL.Usuario.AddEFSP(usuario);
            if (resultAdd.Correct)
            {

                Console.WriteLine("Registro Exitoso");
            }
            else
            {
                Console.WriteLine("Ocurrio un problema");
            }

        }

        //ELIMINAR USUARIO 

        //pullic static void Delete()
        //publlic static void DeleteEF()
        public static void DeleteEFSP() {

            
            Console.WriteLine("============= ELIMINAR USUARIO ==============");
            Console.WriteLine("Ingresa el Id de Usuario que quieres eliminar");
            //ML.Result deleteExitoso = BL.Usuario.Delete(Convert.ToInt32(Console.ReadLine()));
            //ML.Result deleteExitoso = BL.Usuario.DeleteEF(Convert.ToInt32(Console.ReadLine()));
            ML.Result deleteExitoso = BL.Usuario.DeleteEFSP(Convert.ToInt32(Console.ReadLine()));

            if (deleteExitoso.Correct)
            {

                Console.WriteLine("El usuario se elimino correctamente");
            }
            else
            {
                Console.WriteLine("Ocurrio un problema, vuelve a intentarlo");
            }

        }

        // UPDATE USUARIO

        // public static void Update()
        // public static void UpdateEF()
        
        public static void UpdateEFSP() {

            ML.Usuario usuarioEdit = new ML.Usuario();
            usuarioEdit.Rol = new ML.Rol();

            Console.WriteLine("============= ACTUALIZAR DATOS ==============");
            Console.WriteLine("Ingresa el Id de usuario que quieres actualizar");
            int userIdEdit = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("Ingresa nombre de usuario");
            usuarioEdit.Nombre = Console.ReadLine();
            Console.WriteLine("Ingresa apellido paterno de usuario");
            usuarioEdit.ApellidoPaterno = Console.ReadLine();
            Console.WriteLine("Ingresa apellido materno de usuario");
            usuarioEdit.ApellidoMaterno = Console.ReadLine();
            Console.WriteLine("Ingresa correo electronico de usuario");
            usuarioEdit.Email = Console.ReadLine();
            Console.WriteLine("Ingresa UserName");
            usuarioEdit.UserName = Console.ReadLine();
            Console.WriteLine("Ingresa contraseña");
            usuarioEdit.Password = Console.ReadLine();
            Console.WriteLine("Ingresa sexo");
            usuarioEdit.Sexo = Console.ReadLine();
            Console.WriteLine("Ingresa telefono");
            usuarioEdit.Telefono = Console.ReadLine();
            Console.WriteLine("Ingresa celular");
            usuarioEdit.Celular = Console.ReadLine();
            Console.WriteLine("Ingresa FechaNacimiento");
            usuarioEdit.FechaNacimiento = Console.ReadLine();
            Console.WriteLine("Ingresa CURP");
            usuarioEdit.Curp = Console.ReadLine();
            Console.WriteLine("Ingresa IdRol");
            usuarioEdit.Rol.IdRol = Convert.ToInt32(Console.ReadLine());

            // Validacion de la operacion 
            // ML.Result result = BL.Usuario.Update(userIdEdit, usuarioEdit);
            //ML.Result result = BL.Usuario.UpdateEF(userIdEdit, usuarioEdit);
            ML.Result result = BL.Usuario.UpdateEFSP(userIdEdit, usuarioEdit);

            if (result.Correct)
            {

                Console.WriteLine("Los datos se actualizaron correctamente");

            }
            else
            {
                Console.WriteLine("Ocurrio un problema al actualizar los datos");
            }

        }

        // Get ALL
        //public static void GetAll()
        //public static void GetAllEF()

        public static void GetAllEFSP() {
            Console.WriteLine("============= MOSTRAR USUARIOS ==============");
            ML.Usuario usuario = new ML.Usuario();
            //ML.Result result = BL.Usuario.GetAllUsers();
            //ML.Result result = BL.Usuario.GetAllEF();
            ML.Result result = BL.Usuario.GetAllEFSP(usuario);
            

            if (result.Correct)
            {
                foreach (ML.Usuario usuarioBD in result.Objects)
                {
                    

                    Console.WriteLine(String.Format("|{0,-5}|{1,-5}|{2,-5}|{3,-5}|{4,-5}|{5,-5}|{6,-5}|{7,-5}|{8,-5}|{9,-5}|{9,-5}|{10,-5}|{11,-5}|{12,-5}", usuarioBD.IdUsuario, usuarioBD.Nombre, usuarioBD.ApellidoPaterno, usuarioBD.ApellidoMaterno, usuarioBD.Email, usuarioBD.UserName, usuarioBD.Sexo, usuarioBD.Password, usuarioBD.Telefono, usuarioBD.Celular, usuarioBD.FechaNacimiento, usuarioBD.Curp, usuarioBD.Rol.IdRol));
                }
            }

        }

        //Get By Id
        //public static void GetById()
        //public static void GetByIdEF()

        public static void GetByIdEFSP()
        {
            //BUSCAR Y MOSTRAR USUARIO POR ID
            Console.WriteLine("============= BUSCAR USUARIO POR ID ==============");
            Console.WriteLine("Ingresa el Id del usuario que desead buscar");
            //ML.Result result = BL.Usuario.GetById(Convert.ToInt32(Console.ReadLine()));
            //ML.Result result = BL.Usuario.GetByIdEF(Convert.ToInt32(Console.ReadLine()));
            ML.Result result = BL.Usuario.GetByIdEFSP(Convert.ToInt32(Console.ReadLine()));
            ML.Usuario getID = (ML.Usuario)result.Object;
            if (result.Correct)
            {

                Console.WriteLine((String.Format("|{0,-5}|{1,-5}|{2,-5}|{3,-5}|{4,-5}|{5,-5}|{6,-5}|{7,-5}|{8,-5}|{9,-5}|{9,-5}|{10,-5}|{11,-5}|{12, -5}",getID.IdUsuario, getID.Nombre, getID.ApellidoPaterno, getID.ApellidoMaterno, getID.Email, getID.UserName, getID.Sexo, getID.Password, getID.Telefono, getID.Celular, getID.FechaNacimiento, getID.Curp, getID.Rol.Nombre)));
                Console.WriteLine("EL usuario se mostro correctamente");
            }
            else
            {
                Console.WriteLine("Ocurrio un problema al mostrar al usuario");
                Console.WriteLine(result.ErrorMessage);
            }

        }


        public static ML.Result LeerConsola() {

       

            ML.Result result = new ML.Result();
            try {

                string file = @"C:\Users\digis\Documents\DiegoPradoCam\textousertest.txt";

                Console.WriteLine("Reading file using File.ReadAllText()");

                if (File.Exists(file))
                {
                    string[] str = File.ReadAllLines(file).Skip(1).ToArray();
                    result.Objects = new List<object>();

                    ML.Result resultValidar = PL.Usuario.ValidarDatos(str);

                    foreach (var item in str) {

                        //string[] newItem = item.Split('|');

                        if (resultValidar.Correct == false)
                        {
                            Console.WriteLine(resultValidar.ErrorMessage);
                        }
                        else {

                            ML.Usuario usuario = new ML.Usuario();
                            usuario.Rol = new ML.Rol();
                            string[] newItem = item.Split('|');

                            usuario.Nombre = newItem[0];
                            usuario.ApellidoPaterno = newItem[1];
                            usuario.ApellidoMaterno = newItem[2];
                            usuario.Rol.Nombre = newItem[3];

                            result.Objects.Add(usuario);

                        }
                    }

                    //foreach (var item in str)
                    //{
                    //    ML.Usuario usuario = new ML.Usuario();
                    //    usuario.Rol = new ML.Rol();
                    //    string[] newItem = item.Split('|');

                    //    usuario.Nombre = newItem[0];
                    //    usuario.ApellidoPaterno = newItem[1];
                    //    usuario.ApellidoMaterno = newItem[2];
                    //    usuario.Rol.Nombre = newItem[3];

                    //    ML.Result resultValidar = ValidarDatos(usuario);

                    //    if (resultValidar.Correct == false)
                    //    {
                    //        Console.WriteLine(resultValidar.ErrorMessage);
                    //    
                    //    result.Objects.Add(usuario);
                    //}


                    result.Correct = true;
                    
                    foreach (var text in result.Objects.ToList()) {
                        Console.WriteLine(text);
                    }
                    Console.WriteLine(str);

          
                }
                Console.WriteLine();

            }
            catch (Exception ex) {
                result.Correct = false;
                result.ErrorMessage = ex.Message;
                result.Ex = ex;
            
            }

            Console.WriteLine("Reading File using File.ReadAllLines()");
            return result;

        }


        public static ML.Result ValidarDatos(string[] str) { 
        
            ML.Result result = new ML.Result();

            try {


                //Dividir por "|"
                //foreach (var item in str) {
                //    string[] newItem = item.Split('|');

                //    ///Validar Nombre
                //    if (newItem[0] == null)
                //    {
                //        result.ErrorMessage = "Error: El nombre viene vacio";
                //    }
                //    //string isnull = usuario.Nombre ?? "Error: El nombre viene vacio";

                //    //Validar si Nombre contiene numeros
                //    bool isNumber = Regex.IsMatch(newItem[0], @"\d");
                //    bool isEspecial = Regex.IsMatch(newItem[0], @"[^\w\s]");
                //    if (isNumber || isEspecial)
                //    {
                //        result.Correct = false;
                //        //result.ErrorMessage = newItem[0] + " contiene caracteres invalidos";
                //        Console.WriteLine(newItem[0] + " contiene caracteres invalidos");
                //    }

                //}

                int arrayLenght = str.Length;

                foreach (var item in str) {
                    for (int i = 0; i < arrayLenght - 1; i++)
                    {
                        string[] newItem = item.Split('|');

                        ///Validar Nombre
                        if (newItem[i] == null)
                        {
                            result.ErrorMessage = "Error: El nombre viene vacio";
                        }
                        //string isnull = usuario.Nombre ?? "Error: El nombre viene vacio";

                        //Validar si Nombre contiene numeros
    
                        bool isNumber = Regex.IsMatch(newItem[i], @"\d");
                        bool isEspecial = Regex.IsMatch(newItem[i], @"[^\w\s]");


                        if (isNumber || isEspecial)
                        {
                            result.Correct = false;
                            //result.ErrorMessage = newItem[0] + " contiene caracteres invalidos";
                            Console.WriteLine(newItem[i] + " contiene caracteres invalidos");
                        }
                        else {
                            result.Correct = true;
                        }
                    }
                }
                
                

            }
            catch (Exception ex) 
            {
                result.Correct = false;
                result.ErrorMessage = ex.Message;
                result.Ex = ex;
            }

            return result;
        
        }



        //public static ML.Result LeerConsola2() {

        //    ML.Result result = new ML.Result();
        //    string file = @"C:\Users\digis\Documents\DiegoPradoCam\textousertest.txt";

        //    try {

        //        if (File.Exists(file))
        //        {
        //            string[] str = File.ReadAllLines(file).Skip(1).ToArray();
        //            result.Objects = new List<object>();

        //            ML.Usuario Usuario = new ML.Usuario();
        //           // Usuario.Errores = new List<object>();

        //            foreach (var textLine in str) 
        //            {
        //                string[] newItem = textLine.Split('|');
        //                ML.Usuario usuario = new ML.Usuario();
        //                usuario.Rol = new ML.Rol();
        //                usuario.Direccion = new ML.Direccion();

        //                usuario.IdUsuario = (newItem[0] == " ") ? 0 : Convert.ToInt32(newItem[0]);
        //                usuario.Nombre = (newItem[1] == null) ? " " : newItem[1];
        //                usuario.ApellidoPaterno = (newItem[2] == null) ? " " : newItem[2];
        //                usuario.ApellidoMaterno = (newItem[3] == null) ? " " : newItem[3];
        //                usuario.Email = (newItem[4] == null) ? " " : newItem[4];
        //                usuario.UserName = (newItem[5] == null) ? " " : newItem[5];
        //                usuario.Password = (newItem[6] == null) ? " " : newItem[6];
        //                usuario.Sexo = (newItem[7] == null) ? " " : newItem[7];
        //                usuario.Telefono = (newItem[8] == null) ? " " : newItem[8];
        //                usuario.Celular = (newItem[9] == null) ? " " : newItem[9];
        //                //usuario.FechaNacimiento = newItem[10];
        //                usuario.Curp = (newItem[10] == null) ? " " : newItem[10];
        //                usuario.Rol.IdRol = (newItem[11] == " ") ? 0 :  Convert.ToInt32(newItem[11]) ;
        //                //usuario.Imagen = newItem[12];
        //                usuario.Direccion.Calle = (newItem[12] == null) ? " " : newItem[12];
        //                usuario.Direccion.NumeroInterior = (newItem[13] == null) ? " " : newItem[13];
        //                usuario.Direccion.NumeroExterior = (newItem[14] == null) ? " " : newItem[14];

        //                //string erroresFile = PL.Usuario.ValidarDatos2(usuario);

        //                if (erroresFile != "") 
        //                {
        //                    //Usuario.Errores.Add(erroresFile);
        //                }

        //            }
        //            int numeroLinea = 1;

        //            foreach (var error in Usuario.Errores) 
        //            {

        //                Console.WriteLine($"Linea { numeroLinea} " + error);
        //                numeroLinea += 1;
        //            }

        //        }

        //    }
        //    catch (Exception ex) 
        //    { 
        //        result.Correct= false;
        //        result.ErrorMessage = ex.Message;   
        //        result.Ex = ex;
        //    }

        //    return result;
        
        //}


        //public static string ValidarDatos2(ML.Usuario Usuario) { 

        //    ML.Result result = new ML.Result();
        //    Usuario.Errores = new List<object>();

        //    try
        //    {
        //        result.Correct = true;
        //        //Validar Id
        //        if (Usuario.IdUsuario == 0 || Usuario.IdUsuario < 0) {
        //            Usuario.Errores.Add($"IdUsuario: {Usuario.IdUsuario} es invalido |");
        //        }
        //        //Validar Nombre
        //        if (!Regex.IsMatch(Usuario.Nombre, @"^[a-z A-Z]+$")) 
        //        {
        //            Usuario.Errores.Add($"Nombre: {Usuario.Nombre} es invalido |");
        //        }
        //        //Validar ApellidoPaterno
        //        if (!Regex.IsMatch(Usuario.ApellidoPaterno, @"^[a-z A-Z]+$"))
        //        {
        //            Usuario.Errores.Add($"ApellidoPaterno: {Usuario.ApellidoPaterno} es invalido |");

        //        }
        //        //Validar ApellidoMaterno
        //        if (!Regex.IsMatch(Usuario.ApellidoMaterno, @"^[a-z A-Z]+$"))
        //        {
        //            Usuario.Errores.Add($"ApellidoMaterno: {Usuario.ApellidoMaterno} es invalido |");
        //        }
        //        //Validar Email 
        //        if (!Regex.IsMatch(Usuario.Email, @"^([\w\.\-]+)@([\w\-]+)((\.(\w){2,3})+)$"))
        //        {
        //            Usuario.Errores.Add($"Email: {Usuario.Email} es invalido |");
        //        }
        //        //Validar UserName
        //        if (!Regex.IsMatch(Usuario.UserName, @"^[a-z A-Z]+$"))
        //        {
        //            Usuario.Errores.Add($"UserName: {Usuario.UserName} es invalido |");
        //        }
        //        //Validar Password
        //        if (!Regex.IsMatch(Usuario.Password,"^(?=.*?[A-Z])(?=.*?[a-z])(?=.*?[0-9])(?=.*?[#?!@$%^&*-]).{8,}$"))
        //        {
        //            Usuario.Errores.Add($"Contrasena : {Usuario.Password} es invalido |");
        //        }
        //        //Validar Sexo
        //        if (!Regex.IsMatch(Usuario.Sexo, @"^[a-z A-Z]+$"))
        //        {
        //            Usuario.Errores.Add($"Sexo: {Usuario.Sexo} es invalido |");
        //        }
        //        //Validar Telefono 
        //        if (!Regex.IsMatch(Usuario.Telefono, "^\\+?[1-9][0-9]{7,14}$"))
        //        {
        //            Usuario.Errores.Add($"Telefono: {Usuario.Telefono} es invalido |");
        //        }
        //        //Validar Celular 
        //        if (!Regex.IsMatch(Usuario.Celular, "^\\+?[1-9][0-9]{7,14}$"))
        //        {
        //            Usuario.Errores.Add($"Celular: {Usuario.Celular} es invalido |");
        //        }
        //        //Validar CURP
        //        if (!Regex.IsMatch(Usuario.Curp, @"^([A-Z][AEIOUX][A-Z]{2}\d{2}(?:0[1-9]|1[0-2])(?:0[1-9]|[12]\d|3[01])[HM](?:AS|B[CS]|C[CLMSH]|D[FG]|G[TR]|HG|JC|M[CNS]|N[ETL]|OC|PL|Q[TR]|S[PLR]|T[CSL]|VZ|YN|ZS)[B-DF-HJ-NP-TV-Z]{3}[A-Z\d])(\d)$"))
        //        {
        //            Usuario.Errores.Add($"CURP: {Usuario.Curp} es invalido |");
        //        }
        //        //Validar IdRol
        //        if (Usuario.Rol.IdRol == 0 || Usuario.Rol.IdRol < 0)
        //        {
        //            Usuario.Errores.Add($"IdRol: {Usuario.Rol.IdRol} es invalido |");
        //        }
        //        //Validar Calle
        //        if (!Regex.IsMatch(Usuario.Direccion.Calle, @"^[a-z A-Z]+$"))
        //        {
        //            Usuario.Errores.Add($"Calle: {Usuario.Direccion.Calle} es invalida |");
        //        }
        //        //Validar NumeroInterior
        //        if (!Regex.IsMatch(Usuario.Direccion.NumeroInterior, @"^\d+$"))
        //        {
        //            Usuario.Errores.Add($"NumeroInterior {Usuario.Direccion.NumeroInterior} es invalido |");
        //        }
        //        //Validar NumeroExtrior
        //        if (!Regex.IsMatch(Usuario.Direccion.NumeroExterior, @"^\d+$"))
        //        {
        //            Usuario.Errores.Add($"NumeroExterior: {Usuario.Direccion.NumeroExterior} es invalido |");
        //        }

        //        if (Usuario.Errores.Count > 0) 
        //        {
        //            return  string.Join("", Usuario.Errores);
        //        }

        //    }
        //    catch (Exception ex)
        //    { 
        //        result.Correct = false;
        //        result.ErrorMessage = ex.Message;
        //        result.Ex = ex;
        //    }

        //    return " ";
        //}
    }
}
