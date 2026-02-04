using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.Data.SqlClient;
using Microsoft.Identity.Client;
using PracticaFinal.Models;
using System.Data;

namespace PracticaFinal.Repositories
{

    #region VISTAS
//    CREATE VIEW VistaAlumnoTajamar AS
//SELECT u.NOMBRE AS Nombre_Alumno, u.APELLIDOS, u.EMAIL, u.IMAGEN,
//        a.nombre AS Nombre_Actividad, i.fecha_inscripcion, i.quiere_ser_capitan, c.NOMBRE AS Nombre_Curso
//FROM USUARIOSTAJAMAR u
//    JOIN CURSOSTAJAMAR c ON u.IDCURSO = c.IDCURSO
//    JOIN inscripciones i ON u.IDUSUARIO = i.id_usuario
//    JOIN evento_actividades e ON i.IdEventoActividad = e.IdEventoActividad
//    JOIN actividades a ON a.id_actividad = e.IdActividad
    #endregion
    public class RepositoryTajamar
    {
        private DataTable tablaAlumnos;

        public RepositoryTajamar()
        {
            string connectionString = @"Data Source=LOCALHOST\DEVELOPER;Initial Catalog=MARTESCASA;Persist Security Info=True;User ID=sa;Trust Server Certificate=True";
            string sql = "SELECT * FROM VistaAlumnoTajamar";
            SqlDataAdapter ad = new SqlDataAdapter(sql, connectionString);
            this.tablaAlumnos = new DataTable();
            ad.Fill(this.tablaAlumnos);
        }

        public List<DatosUsuarioTajamarDeportes> GetAlumnos()
        {
            var consulta = from datos in this.tablaAlumnos.AsEnumerable() select datos;
            List<DatosUsuarioTajamarDeportes> alumnos = new List<DatosUsuarioTajamarDeportes>();

            foreach(var row in consulta)
            {
                DatosUsuarioTajamarDeportes alumno = new DatosUsuarioTajamarDeportes
                {
                    Nombre = row.Field<string>("Nombre_Alumno"),
                    Apellido = row.Field<string>("APELLIDOS"),
                    Email = row.Field<string>("EMAIL"),
                    Imagen = row.Field<string>("IMAGEN"),
                    NombreCurso = row.Field<string>("Nombre_Curso"),
                    NombreActividad = row.Field<string>("Nombre_Actividad"),
                    FehcaInscripcion = row.Field<DateTime>("fecha_inscripcion"),
                    QuiereCapitan = row.Field<Boolean>("quiere_ser_capitan")

                };
                alumnos.Add(alumno);
            }

            return alumnos;
        }

        public DatosUsuarioTajamarDeportes FindUsuario(string apellidos)
        {
            var consulta = from datos in this.tablaAlumnos.AsEnumerable()
                           where datos.Field<string>("APELLIDOS") == apellidos
                           select datos;

            var row = consulta.First();
            DatosUsuarioTajamarDeportes alumno = new DatosUsuarioTajamarDeportes
            {
                Nombre = row.Field<string>("Nombre_Alumno"),
                Apellido = row.Field<string>("APELLIDOS"),
                Email = row.Field<string>("EMAIL"),
                Imagen = row.Field<string>("IMAGEN"),
                NombreCurso = row.Field<string>("Nombre_Curso"),
                NombreActividad = row.Field<string>("Nombre_Activiedad"),
                FehcaInscripcion = row.Field<DateTime>("fecha_inscripcion"),
                QuiereCapitan = row.Field<Boolean>("quiere_ser_capitan")

            };

            return alumno;
        }

    }
}
