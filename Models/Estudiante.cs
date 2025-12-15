using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace WebAppPruebaFinal.Models
{
    public class Estudiante
    {
        public int EstudianteID { get; set; }
        public string Carnet { get; set; }
        public string PrimerNombre { get; set; }
        public string SegundoNombre { get; set; }
        public string PrimerApellido { get; set; }
        public string SegundoApellido { get; set; }
        public string Carrera { get; set; }
        public string Email { get; set; }
        public string Telefono { get; set; }
        public DateTime FechaNacimiento { get; set; }
        public string Direccion { get; set; }
        public string UsuarioCreacion { get; set; }
        public string UsuarioModificacion { get; set; }
    }
}