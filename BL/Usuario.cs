using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
//Importamos libreria
using System.Data.SqlClient;
using System.Runtime.InteropServices;
using ML;
using System.Data;
using DL_EF;
using System.Diagnostics;
using System.Security.Policy;
using System.Xml.Linq;
using System.Data.Entity.Migrations;
using System.Diagnostics.Eventing.Reader;
using System.IO;
using System.Text.RegularExpressions;

namespace BL
{

    public class Usuario
    {

        //Metodo para agregar datos 

        public static ML.Result Add(ML.Usuario Usuario) {

            ML.Result result = new ML.Result();
            Usuario.Rol = new ML.Rol();

            try
            {
                using (SqlConnection context = new SqlConnection(DL.Connection.GetConnection())) {

                    SqlCommand command = new SqlCommand("UsuarioAdd", context);
                    command.CommandType = System.Data.CommandType.StoredProcedure;

                    command.Parameters.AddWithValue("@Nombre", Usuario.Nombre);
                    command.Parameters.AddWithValue("@ApellidoPaterno", Usuario.ApellidoPaterno);
                    command.Parameters.AddWithValue("@ApellidoMaterno", Usuario.ApellidoMaterno);
                    command.Parameters.AddWithValue("@Email", Usuario.Email);
                    command.Parameters.AddWithValue("@UserName", Usuario.UserName);
                    command.Parameters.AddWithValue("@Password", Usuario.Password);
                    command.Parameters.AddWithValue("@Sexo", Usuario.Sexo);
                    command.Parameters.AddWithValue("@Telefono", Usuario.Telefono);
                    command.Parameters.AddWithValue("@Celular", Usuario.Celular);
                    command.Parameters.AddWithValue("@FechaNacimiento", Usuario.FechaNacimiento);
                    command.Parameters.AddWithValue("@CURP", Usuario.Curp);
                    command.Parameters.AddWithValue("@IdRol", Usuario.Rol.IdRol);

                    context.Open();

                    int filasAfectadas = command.ExecuteNonQuery();

                    if (filasAfectadas > 0)
                    {
                        //El inserto de datos fue correcto
                        result.Correct = true;
                    }
                    else {
                        result.Correct = false;
                        result.ErrorMessage = "Ocurrio un error al insertar los datos";
                        //Ocurrio un Error
                    }
                }
            }
            catch (Exception ex) {
                result.Correct = false;
                result.ErrorMessage = ex.Message;
                result.Ex = ex;

            }

            return result;

        }

        //Metodo para eliminar datos 

        public static ML.Result Delete(int IdUsuario) {

            ML.Result result = new ML.Result();

            try {

                using (SqlConnection context = new SqlConnection(DL.Connection.GetConnection())) {



                    SqlCommand command = new SqlCommand("UsuarioDelete", context);
                    command.CommandType = System.Data.CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@IdUsuario", IdUsuario);

                    context.Open();

                    int filasAfectadas = command.ExecuteNonQuery();

                    if (filasAfectadas > 0)
                    {
                        result.Correct = true;
                    }
                    else {
                        result.Correct = false;
                        result.ErrorMessage = "Ocurrio un problema al eliminar los datos";
                        //Ocurrio un problema al emilinar el registro
                    }


                }

            }
            catch (Exception ex) {

                result.Correct = false;
                result.ErrorMessage = ex.Message;
                result.Ex = ex;
                Console.WriteLine(ex);

            }

            return result;

        }


        //Metodo para actualizar datos 


        public static ML.Result Update(int IdUsuario, ML.Usuario Usuario) {

            ML.Result result = new ML.Result();

            try {

                using (SqlConnection context = new SqlConnection(DL.Connection.GetConnection())) {

                    SqlCommand sqlcommand = new SqlCommand("UsuarioUpdate", context);
                    sqlcommand.CommandType = System.Data.CommandType.StoredProcedure;

                    context.Open();
                    sqlcommand.Parameters.AddWithValue("@IdUsuario", IdUsuario);
                    sqlcommand.Parameters.AddWithValue("@Nombre", Usuario.Nombre);
                    sqlcommand.Parameters.AddWithValue("@ApellidoPaterno", Usuario.ApellidoPaterno);
                    sqlcommand.Parameters.AddWithValue("@ApellidoMaterno", Usuario.ApellidoMaterno);
                    sqlcommand.Parameters.AddWithValue("@Email", Usuario.Email);
                    sqlcommand.Parameters.AddWithValue("@UserName", Usuario.UserName);
                    sqlcommand.Parameters.AddWithValue("@Password", Usuario.Password);
                    sqlcommand.Parameters.AddWithValue("@Sexo", Usuario.Sexo);
                    sqlcommand.Parameters.AddWithValue("@Telefono", Usuario.Telefono);
                    sqlcommand.Parameters.AddWithValue("@Celular", Usuario.Celular);
                    sqlcommand.Parameters.AddWithValue("@FechaNacimiento", Usuario.FechaNacimiento);
                    sqlcommand.Parameters.AddWithValue("@CURP", Usuario.Curp);
                    sqlcommand.Parameters.AddWithValue("@IdRol", Usuario.Rol.IdRol);

                    int filasAfectadas = sqlcommand.ExecuteNonQuery();

                    if (filasAfectadas > 0)
                    {
                        result.Correct = true;
                    }
                    else {
                        result.Correct = false;
                        result.ErrorMessage = "Ocurrio un erros al actualizar los datos";
                        //Ocurrio un error al hacer el update
                    }

                }

            }
            catch (Exception ex) {

                result.Correct = false;
                result.ErrorMessage = ex.Message;
                result.Ex = ex;
                Console.WriteLine(ex);
            }

            return result;
        }

        //GetAllUsers 

        public static ML.Result GetAllUsers() {

            ML.Result result = new ML.Result();


            try {

                using (SqlConnection context = new SqlConnection(DL.Connection.GetConnection())) {


                    string query = "UsuarioGetAll";
                    SqlCommand sqlcommand = new SqlCommand(query, context);
                    sqlcommand.CommandType = CommandType.StoredProcedure;
                    SqlDataAdapter adapter = new SqlDataAdapter(sqlcommand);
                    DataTable dataTable = new DataTable();
                    adapter.Fill(dataTable);

                    if (dataTable.Rows.Count > 0)
                    {
                        result.Objects = new List<object>();

                        foreach (DataRow row in dataTable.Rows) {

                            ML.Usuario usuario = new ML.Usuario();
                            usuario.Rol = new ML.Rol();
                            usuario.IdUsuario = Convert.ToInt32(row[0]);
                            usuario.Nombre = row[1].ToString();
                            usuario.ApellidoPaterno = row[2].ToString();
                            usuario.ApellidoMaterno = row[3].ToString();
                            usuario.Email = row[4].ToString();
                            usuario.UserName = row[5].ToString();
                            usuario.Password = row[6].ToString();
                            usuario.Sexo = row[7].ToString();
                            usuario.Telefono = row[8].ToString();
                            usuario.Celular = row[9].ToString();
                            usuario.FechaNacimiento = row[10].ToString();
                            usuario.Curp = row[11].ToString();
                            usuario.Rol.IdRol = Convert.ToInt32(row[12]);

                            result.Objects.Add(usuario);
                        }

                        result.Correct = true;

                    }
                    else {

                        result.Correct = false;
                        result.ErrorMessage = "Ocurrio un problema al obtener los datos";

                    }

                }

            }
            catch (Exception ex) {
                result.Correct = false;
                result.ErrorMessage = ex.Message;
                result.Ex = ex;
                Console.WriteLine(ex);
            }

            return result;

        }


        // Mostrar usuario por ID

        public static ML.Result GetById(int IdUsuario) {

            ML.Result result = new Result();

            try
            {

                using (SqlConnection context = new SqlConnection(DL.Connection.GetConnection()))
                {

                    string query = "UsuarioGetById";
                    SqlCommand sqlcommand = new SqlCommand(query, context);
                    sqlcommand.CommandType = CommandType.StoredProcedure;
                    SqlDataAdapter adapter = new SqlDataAdapter(sqlcommand);
                    sqlcommand.Parameters.AddWithValue("@IdUsuario", IdUsuario);
                    DataTable dataTable = new DataTable();
                    adapter.Fill(dataTable);

                    if (dataTable.Rows.Count > 0)
                    {

                        ML.Usuario usuario = new ML.Usuario();
                        usuario.Rol = new ML.Rol();

                        DataRow row = dataTable.Rows[0];

                        usuario.IdUsuario = Convert.ToInt32(row[0]);
                        usuario.Nombre = row[1].ToString();
                        usuario.ApellidoPaterno = row[2].ToString();
                        usuario.ApellidoMaterno = row[3].ToString();
                        usuario.Email = row[4].ToString();
                        usuario.UserName = row[5].ToString();
                        usuario.Password = row[6].ToString();
                        usuario.Sexo = row[7].ToString();
                        usuario.Telefono = row[8].ToString();
                        usuario.Celular = row[9].ToString();
                        usuario.FechaNacimiento = row[10].ToString();
                        usuario.Curp = row[11].ToString();
                        usuario.Rol.IdRol = Convert.ToInt32(row[12]);

                        result.Object = usuario;

                    }

                    result.Correct = true;

                }
            }
            catch (Exception ex)
            {

                result.Correct = false;
                result.ErrorMessage = ex.Message;
                result.Ex = ex;


                Console.WriteLine(ex);
            }

            return result;

        }


        // AGREGAR USUARIO POR ENTITYFRAMEWORK

        public static ML.Result AddEF(ML.Usuario Usuario) {

            ML.Result result = new ML.Result();

            try {

                using (DL_EF.DPradoProgramacionNCapasEntities context = new DL_EF.DPradoProgramacionNCapasEntities()) {

                    DL_EF.Usuario usuario = new DL_EF.Usuario();
                    //ML.Usuario usuarrio = new ML.Usuario();
                    //usuario.Rol = new ML.Rol();
                    usuario.Nombre = Usuario.Nombre;
                    usuario.ApellidoPaterno = Usuario.ApellidoPaterno;
                    usuario.ApellidoMaterno = Usuario.ApellidoMaterno;
                    usuario.Email = Usuario.Email;
                    usuario.UserName = Usuario.UserName;
                    usuario.Password = Usuario.Password;
                    usuario.Sexo = Usuario.Sexo;
                    usuario.Telefono = Usuario.Telefono;
                    usuario.Celular = Usuario.Celular;
                    usuario.FechaNacimiento = Convert.ToDateTime(Usuario.FechaNacimiento);
                    usuario.CURP = Usuario.Curp;
                    //usuario.IdRol = Convert.ToInt32(Usuario.IdRol);

                    context.Usuarios.Add(usuario);
                    int filasAfectadas = context.SaveChanges();

                    if (filasAfectadas > 0)
                    {

                        result.Correct = true;
                    }
                    else {
                        result.Correct = false;
                        result.ErrorMessage = "Ocurrio un problema al agregar los datos del usuario";
                    }

                }


            }
            catch (Exception ex) {

                result.Correct = false;
                result.ErrorMessage = ex.Message;
                result.Ex = ex;
            }

            return result;

        }

        // ELIMINAR USUARIO POR ENTITYFRAMEWORK

        public static ML.Result DeleteEF(int UsuarioId) {

            ML.Result result = new ML.Result();

            try {

                using (DL_EF.DPradoProgramacionNCapasEntities context = new DL_EF.DPradoProgramacionNCapasEntities())
                {

                    var query = (from usuario in context.Usuarios
                                 where usuario.IdUsuario == UsuarioId
                                 select usuario).SingleOrDefault();

                    if (query != null)
                    {

                        context.Usuarios.Remove(query);
                        int filasAfectadas = context.SaveChanges();

                        if (filasAfectadas > 0) {
                            result.Correct = true;
                        }


                    }
                    else {
                        result.ErrorMessage = "No se encontro la materia";
                        result.Correct = false;
                    }

                    
   

                }

            }
            catch (Exception ex) {
                result.Correct = false;
                result.ErrorMessage = ex.Message;
                result.Ex = ex;
            }

            return result;

        }


        // UPDATE USUARIO POR ENTITYFRAMEWORK

        public static ML.Result UpdateEF(int UserId, ML.Usuario Usuario) {

            ML.Result result = new ML.Result();
            Usuario.Rol = new ML.Rol();

            try {

                using (DL_EF.DPradoProgramacionNCapasEntities context = new DL_EF.DPradoProgramacionNCapasEntities()) {

                    //DL_EF.Usuario usuario = new DL_EF.Usuario();

                    //var query = (from usuario1 in context.Usuarios
                    //             where usuario1.IdUsuario == UsuarioId
                    //             select new usuario1).SingleOrDefault();

                    var usuario = (from user in context.Usuarios
                                 where user.IdUsuario == UserId
                                 select user).FirstOrDefault();


                    usuario.Nombre = Usuario.Nombre;
                    usuario.ApellidoPaterno = Usuario.ApellidoPaterno;
                    usuario.ApellidoMaterno = Usuario.ApellidoMaterno;
                    usuario.Email = Usuario.Email;
                    usuario.UserName = Usuario.UserName;
                    usuario.Password = Usuario.Password;
                    usuario.Sexo = Usuario.Sexo;
                    usuario.Telefono = Usuario.Telefono;
                    usuario.Celular = Usuario.Celular;
                    usuario.FechaNacimiento = Convert.ToDateTime(Usuario.FechaNacimiento);
                    usuario.CURP = Usuario.Curp;
                    usuario.IdRol = Convert.ToInt32(Usuario.Rol.IdRol);

                    context.Usuarios.AddOrUpdate(usuario);
                    int filasAfectadas = context.SaveChanges();

                    if (filasAfectadas > 0)
                    {

                        result.Correct = true;
                    }
                    else {
                        result.Correct = false;
                        result.ErrorMessage = "Ocurrio un problema al ediar usuario";
                    }

                }

            }
            catch (Exception ex) {
                result.Correct = false;
                result.ErrorMessage = ex.Message;
                result.Ex = ex;
            }


            return result;
        }


        // GetAll con ENTITY FRAMEWORK

        public static ML.Result GetAllEF() {

            ML.Result result = new ML.Result();
            
            try {

                using (DL_EF.DPradoProgramacionNCapasEntities context = new DL_EF.DPradoProgramacionNCapasEntities()) {

                    var query = (from usuario in context.Usuarios
                                 select new
                                 {
                                     usuario.IdUsuario,
                                     usuario.Nombre,
                                     usuario.ApellidoPaterno,
                                     usuario.ApellidoMaterno,
                                     usuario.Email,
                                     usuario.UserName,
                                     usuario.Password,
                                     usuario.Sexo,
                                     usuario.Telefono,
                                     usuario.Celular,
                                     usuario.FechaNacimiento,
                                     usuario.CURP,
                                     usuario.IdRol

                                 }).ToList();

                    if (query.Count > 0)
                    {

                        result.Objects = new List<object>();
                        foreach (var dataUser in query)
                        {
                            ML.Usuario usuario = new ML.Usuario();
                            usuario.Rol = new ML.Rol();

                            usuario.IdUsuario = dataUser.IdUsuario;
                            usuario.Nombre = dataUser.Nombre;
                            usuario.ApellidoPaterno = dataUser.ApellidoPaterno;
                            usuario.ApellidoMaterno = dataUser.ApellidoMaterno;
                            usuario.Email = dataUser.Email;
                            usuario.UserName = dataUser.UserName;
                            usuario.Password = dataUser.Password;
                            usuario.Sexo = dataUser.Sexo;
                            usuario.Telefono = dataUser.Telefono;
                            usuario.Celular = dataUser.Celular;
                            usuario.FechaNacimiento = dataUser.FechaNacimiento.ToString();
                            usuario.Curp = dataUser.CURP;
                            usuario.Rol.IdRol = Convert.ToInt32(dataUser.IdRol);


                            result.Objects.Add(usuario);

                        }

                        result.Correct = true;

                    }
                    else {
                        result.Correct = false;
                        result.ErrorMessage = "Ocurrio un error al mostrar la informacion";
                    }
                
                }

            }
            catch (Exception ex) {
                result.Correct = false;
                result.ErrorMessage = ex.Message;
                result.Ex = ex;
            }

            return result;
        
        }


        // GetById with Entity framework

        public static ML.Result GetByIdEF(int UserId) {

            ML.Result result = new Result();

            try {

                using (DL_EF.DPradoProgramacionNCapasEntities context = new DL_EF.DPradoProgramacionNCapasEntities()) {

                    var query = (from usuario in context.Usuarios
                                 where usuario.IdUsuario == UserId
                                 select new {

                                     usuario.IdUsuario,
                                     usuario.Nombre,
                                     usuario.ApellidoPaterno,
                                     usuario.ApellidoMaterno,
                                     usuario.Email,
                                     usuario.UserName,
                                     usuario.Password,
                                     usuario.Sexo,
                                     usuario.Telefono,
                                     usuario.Celular,
                                     usuario.FechaNacimiento,
                                     usuario.CURP,
                                     usuario.IdRol

                                 }).SingleOrDefault();

                    if (query != null)
                    {

                        ML.Usuario usuario = new ML.Usuario();
                        usuario.Rol = new ML.Rol();

                        usuario.IdUsuario = query.IdUsuario;
                        usuario.Nombre = query.Nombre;
                        usuario.ApellidoPaterno = query.ApellidoPaterno;
                        usuario.ApellidoMaterno = query.ApellidoMaterno;
                        usuario.Email = query.Email;
                        usuario.UserName = query.UserName;
                        usuario.Password = query.Password;
                        usuario.Sexo = query.Sexo;
                        usuario.Telefono = query.Telefono;
                        usuario.Celular = query.Celular;
                        usuario.FechaNacimiento = query.FechaNacimiento.ToString();
                        usuario.Curp = query.CURP;
                        usuario.Rol.IdRol = Convert.ToInt32(query.IdRol);

                        result.Object = usuario;

                        result.Correct = true;


                    }
                    else {

                        result.Correct = false;
                        result.ErrorMessage = "Ocurrio un error al mostrar el usuario";

                    }

                }
            
            
            }
            catch(Exception ex) {

                result.Correct = false;
                result.ErrorMessage = ex.Message;
                result.Ex = ex;
            }

            return result;
        }


        // AGREGAR USUARIO MENDIANTE ENTITYFRAMEWORK CON STOREPROCEDURE

        public static ML.Result AddEFSP(ML.Usuario Usuario) {

            ML.Result result = new ML.Result();
            

            try {

                using (DL_EF.DPradoProgramacionNCapasEntities context = new DL_EF.DPradoProgramacionNCapasEntities()) {

                    int filasAfectadas =  context.UsuarioAdd(Usuario.Nombre, Usuario.ApellidoPaterno, Usuario.ApellidoMaterno, Usuario.Email, Usuario.UserName, Usuario.Password, Usuario.Sexo, Usuario.Telefono, Usuario.Celular, Usuario.FechaNacimiento, Usuario.Curp, Usuario.Rol.IdRol,Usuario.Imagen, Usuario.Direccion.Calle, Usuario.Direccion.NumeroInterior, Usuario.Direccion.NumeroExterior, Usuario.Direccion.Colonia.IdColonia);
                    

                    if (filasAfectadas > 0)
                    {

                        result.Correct = true;
                    }
                    else {
                        result.Correct = false;
                        result.ErrorMessage = "Ocurrio un error al agregar usuario";
                    }

                }
         
            }
            catch(Exception ex) {

                result.Correct = false;
                result.ErrorMessage = ex.Message;
                result.Ex = ex;
            }

            return result;

        }


        // DELETE Usuario con Entity Framework y Store Procedure

        public static ML.Result DeleteEFSP(int UsuarioID) {

            ML.Result result = new ML.Result();

            try {

                using (DL_EF.DPradoProgramacionNCapasEntities context = new DL_EF.DPradoProgramacionNCapasEntities()) {

                    int filasAfectadas = context.UsuarioDelete(UsuarioID);

                    if (filasAfectadas > 0)
                    {
                        result.Correct = true;
                    }
                    else 
                    {
                        result.Correct = false;
                        result.ErrorMessage = "Ocurrio un problema al eliminar al usuario";
                    }
                }
            
            }
            catch (Exception ex) {

                result.Correct = false;
                result.ErrorMessage = ex.Message;
                result.Ex = ex;
            }
            

            return result;
        
        }


        //UPDATE Usuario con EntityFramework y StoreProcedure

        public static ML.Result UpdateEFSP( int UsuarioId, ML.Usuario Usuario) {

            ML.Result result = new ML.Result();
            

            try
            {

                using (DL_EF.DPradoProgramacionNCapasEntities context = new DL_EF.DPradoProgramacionNCapasEntities())
                {
                    int filasAfectadas = context.UsuarioUpdate(UsuarioId,Usuario.Nombre, Usuario.ApellidoPaterno, Usuario.ApellidoMaterno, Usuario.Email, Usuario.UserName, Usuario.Password, Usuario.Sexo, Usuario.Telefono, Usuario.Celular, Usuario.FechaNacimiento,Usuario.Curp, Usuario.Rol.IdRol, Usuario.Imagen, Usuario.Direccion.Calle, Usuario.Direccion.NumeroInterior, Usuario.Direccion.NumeroExterior,Usuario.Direccion.Colonia.IdColonia );

                    if (filasAfectadas > 0)
                    {

                        result.Correct = true;
                    }
                    else {
                        result.Correct = false;
                        result.ErrorMessage = "Ocurrio un problema al actualizar los datos del usuario";
                    }

                }            
            }
            catch (Exception ex) {

                result.Correct = false;
                result.ErrorMessage = ex.Message;
                result.Ex = ex;
            }

            return result;
        }

        // GetAll EntityFramework Stored Procedure 

        public static ML.Result GetAllEFSP(ML.Usuario Usuario) {

            ML.Result result = new ML.Result();

            try {

                using (DL_EF.DPradoProgramacionNCapasEntities context = new DL_EF.DPradoProgramacionNCapasEntities()) 
                {

                    result.Objects = new List<object>();

                    var query = context.UsuarioGetAll(Usuario.Nombre, Usuario.ApellidoPaterno, Usuario.ApellidoMaterno, Usuario.Rol.IdRol).ToList();

                    if (query.Count > 0)
                    {
                        foreach (var row in query)
                        {

                            ML.Usuario usuario = new ML.Usuario();
                            usuario.Rol = new ML.Rol();
                            usuario.Direccion = new ML.Direccion();
                            

                            usuario.IdUsuario = row.IdUsuario;
                            usuario.Nombre = row.Nombre;
                            usuario.ApellidoPaterno = row.ApellidoPaterno;
                            usuario.ApellidoMaterno = row.ApellidoMaterno;
                            usuario.Email = row.Email;
                            usuario.UserName = row.UserName;
                            usuario.Password = row.Password;
                            usuario.Sexo = row.Sexo;
                            usuario.Telefono = row.Telefono;
                            usuario.Celular = row.Celular;
                            usuario.FechaNacimiento = row.FechaNacimiento;
                            usuario.Curp = row.CURP;
                            usuario.Rol.Nombre = row.Rol;
                            usuario.Imagen = row.Imagen;
                            if (usuario.Imagen == null)
                            {
                                usuario.ImagenBase64 = "";
                            }
                            else { 
                                usuario.ImagenBase64 = Convert.ToBase64String(usuario.Imagen);
                            }
                            usuario.Direccion.Calle = row.Calle;
                            usuario.Direccion.NumeroInterior = row.NumeroInterior;
                            usuario.Direccion.NumeroExterior = row.NumeroExterior;

                            result.Objects.Add(usuario);

                        }

                        result.Correct = true;

                    }
                    else {
                        result.Correct = false;
                        result.ErrorMessage = "Ocurrio un problema al traer la informacion de usuarios";
                    }
                    
                    
                }

            }
            catch (Exception ex) {

                result.Correct = false;
                result.ErrorMessage = ex.Message;
                result.Ex = ex;
            }


            return result;
        }

        //GetAllByID EntityFramework StoredProcedure

        public static ML.Result GetByIdEFSP(int IdUsuario) {

            ML.Result result = new ML.Result();

            try {

                using (DL_EF.DPradoProgramacionNCapasEntities context = new DL_EF.DPradoProgramacionNCapasEntities()) {

                    ML.Usuario usuario = new ML.Usuario();
                    usuario.Rol = new ML.Rol();
                    usuario.Direccion = new ML.Direccion();
                    usuario.Direccion.Colonia = new ML.Colonia();
                    usuario.Direccion.Colonia.Municipio = new ML.Municipio();
                    usuario.Direccion.Colonia.Municipio.Estado = new ML.Estado();
                    var row = context.UsuarioGetById(IdUsuario).SingleOrDefault();

                    usuario.IdUsuario = row.IdUsuario;
                    usuario.Nombre = row.Nombre;
                    usuario.ApellidoPaterno = row.ApellidoPaterno;
                    usuario.ApellidoMaterno = row.ApellidoMaterno;
                    usuario.Email = row.Email;
                    usuario.UserName = row.UserName;
                    usuario.Password = row.Password;
                    usuario.Sexo = row.Sexo;
                    usuario.Telefono = row.Telefono;
                    usuario.Celular = row.Celular;
                    usuario.FechaNacimiento = row.FechaNacimiento.ToString();
                    usuario.Curp = row.CURP;
                    usuario.Rol.IdRol = row.IdRol.Value;
                    usuario.Imagen = row.Imagen;
                    usuario.Direccion.IdDireccion = (row.IdDireccion == null) ? 0 : row.IdDireccion.Value;
                    usuario.Direccion.Calle = row.Calle ?? " ";
                    usuario.Direccion.NumeroInterior = row.NumeroInterior ?? " ";
                    usuario.Direccion.NumeroExterior = row.NumeroExterior ?? " ";
                    usuario.Direccion.Colonia.IdColonia = (row.IdDireccion == null) ? 0 : row.IdColonia;
                    usuario.Direccion.Colonia.Municipio.IdMunicipio = (row.IdMunicipio == null) ? 0 : row.IdMunicipio.Value;
                    usuario.Direccion.Colonia.Municipio.Estado.IdEstado = (row.IdEstado == null) ? 0 : row.IdEstado.Value;
                    result.Object = usuario;

                    if (result.Object != null)
                    {
                        
                        result.Correct = true;
                    }
                    else {
                        result.Correct = false;
                        result.ErrorMessage = "Ocurrio un problema al traer los datos del usuario";
                    }

                }

            }
            catch (Exception ex) {
                result.Correct = true;
                result.ErrorMessage = ex.Message;
                result.Ex = ex;
            }

            return result;
        }


        //Set Status 

        public static ML.Result SetStatus(int IdUsuario, bool statusCheck) { 
            
            ML.Result result = new ML.Result();
            try 
            {
                using (DL_EF.DPradoProgramacionNCapasEntities context = new DL_EF.DPradoProgramacionNCapasEntities())
                {
                    var query = context.UsuarioStatusSet(IdUsuario, statusCheck);

                    if (query > 0)
                    {
                        result.Correct = true;
                    }
                    else { 
                        result.Correct= false;
                        result.ErrorMessage = "Ocurrio un problema al actualizar status";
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


        public static ML.Result GetAllView() {

            ML.Result result = new ML.Result();

            try {

                using (DL_EF.DPradoProgramacionNCapasEntities context = new DL_EF.DPradoProgramacionNCapasEntities()) 
                {

                    var query = context.vwUsuarios.ToList();
                    result.Objects = new List<object>();

                    if (query.Count > 0)
                    {

                        foreach (var item in query)
                        {

                            ML.Usuario usuario = new ML.Usuario();
                            usuario.Rol = new ML.Rol();
                            usuario.Direccion = new ML.Direccion();
                            usuario.IdUsuario = item.IdUsuario;
                            usuario.Nombre = item.Nombre;
                            usuario.ApellidoPaterno = item.ApellidoPaterno;
                            usuario.ApellidoMaterno = item.ApellidoMaterno;
                            usuario.Email = item.Email;
                            usuario.UserName = item.UserName;
                            usuario.Password = item.Password;
                            usuario.Telefono = item.Telefono;
                            usuario.Celular = item.Celular;
                            usuario.FechaNacimiento = item.FechaNacimiento.ToString();
                            usuario.Curp = item.CURP;
                            usuario.Rol.IdRol = item.IdRol;
                            usuario.Rol.Nombre = item.Rol;
                            usuario.Direccion.Calle = item.Calle;
                            usuario.Direccion.NumeroExterior = item.NumeroExterior;
                            usuario.Direccion.NumeroInterior = item.NumeroInterior;
                            usuario.Imagen = item.Imagen;

                            result.Objects.Add(usuario);
                        }

                        result.Correct = true;

                    }
                    else {
                        result.Correct = false;
                        result.ErrorMessage = "Ocurrio un error al obtener los datos";
                    }
                
                }

            }
            catch (Exception ex) {

                result.Correct = false;
                result.ErrorMessage = ex.Message;
                result.Ex = ex;
            }

            return result;
        
        }


        public static ML.Result InsertUser(string path) 
        {
            ML.Result result = new ML.Result();

            try {

                using(DL_EF.DPradoProgramacionNCapasEntities context = new DL_EF.DPradoProgramacionNCapasEntities()) 
                {
                    ML.CargaMasiva cargaMasiva = new ML.CargaMasiva();
                    cargaMasiva.Errores = new List<string>();
                    cargaMasiva.Validados = new List<string>();

                    ML.Result resultCarga = BL.CargaMasiva.LeerArchivoExcel(path, cargaMasiva.Errores, cargaMasiva.Validados);

                    foreach (ML.Usuario usuarioCarga in resultCarga.Objects) {
                        ML.Usuario usuario = new ML.Usuario();
                        usuario.Rol = new ML.Rol();

                        

                        int filasAfectadas = context.UsuarioInsert(usuario.Nombre = usuarioCarga.Nombre, usuario.ApellidoMaterno = usuarioCarga.ApellidoPaterno, usuario.ApellidoMaterno = usuarioCarga.ApellidoMaterno, usuario.Email = usuarioCarga.Email, usuario.UserName = usuarioCarga.UserName, usuario.Password = usuarioCarga.Password, usuario.Sexo = usuarioCarga.Sexo, usuario.Telefono = usuarioCarga.Telefono, usuario.Celular = usuarioCarga.Celular, usuario.FechaNacimiento = usuarioCarga.FechaNacimiento, usuario.Curp = usuarioCarga.Curp, usuario.Rol.IdRol = usuarioCarga.Rol.IdRol);


                        if (filasAfectadas > 0)
                        {
                            result.Correct = true;
                        }
                        else
                        {
                            result.Correct = false;
                            result.ErrorMessage = "Ocurrio un problema al insertar datos";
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

    }

}
