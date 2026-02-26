using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BibliotecaMVC.Models
{
    [Table("detalle_prestamo")]
    public class DetallePrestamo
    {
        [Key]
        [Column("id_detalleprestamo")]
        public int IdDetallePrestamo { get; set; }

        [Column("codigo_detalleprestamo")]
        public string CodigoDetallePrestamo { get; set; } = string.Empty;

        [Column("id_prestamo")]
        public int IdPrestamo { get; set; }

        [Column("id_libro")]
        public int IdLibro { get; set; }

        [Column("cantidad")]
        public int Cantidad { get; set; }
    }
}