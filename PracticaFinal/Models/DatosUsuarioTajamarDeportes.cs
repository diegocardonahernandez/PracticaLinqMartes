namespace PracticaFinal.Models
{
    public class DatosUsuarioTajamarDeportes
    {
        public string Nombre { get; set; }
        public string Apellido { get; set; }
        public string Email { get; set; }
        public string Imagen { get; set; }
        public string NombreCurso { get; set; }

        public string NombreActividad {get;set;}
        public DateTime FehcaInscripcion { get; set; }
        public Boolean QuiereCapitan { get; set; }
    }
}
