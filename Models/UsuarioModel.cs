using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ApiExamenCubos.Models
{
    public class UsuarioModel
    {
        public int IDUSUARIO { get; set; }
        public string NOMBRE { get; set; }
        public string EMAIL { get; set; }
        public string PASS { get; set; }
        public string Imagen { get; set; }
    }
}
