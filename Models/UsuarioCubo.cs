using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ApiExamenCubos.Models
{
    [Table("USUARIOSCUBO")]
    public class UsuarioCubo
    {
        [Key]
        [Column("ID_USUARIO")]
        public int IDUSUARIO { get; set; }
        [Column("NOMBRE")]
        public string NOMBRE { get; set; }
        [Column("EMAIL")]
        public string EMAIL { get; set; }
        [Column("PASS")]
        public string PASS { get; set; }
        [Column("imagen")]
        public string Imagen { get; set; }
    }
}
