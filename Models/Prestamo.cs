using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BibliotecaMVC.Models
{
    [Table("prestamos")]
    public class Prestamo
    {
        [Key]
        [Column("id_prestamo")]
        public int IdPrestamo { get; set; }

        [Column("codigo_prestamo")]
        public string CodigoPrestamo { get; set; } = string.Empty;

        [Column("nombre_persona")]
        public string NombrePersona { get; set; } = string.Empty;

        [Column("fecha_prestamo")]
        public DateTime FechaPrestamo { get; set; }

        [Column("fecha_devolucion_esperada")]
        public DateTime FechaDevolucionEsperada { get; set; }

        [Column("fecha_devolucion_real")]
        public DateTime? FechaDevolucionReal { get; set; }

        [Column("estado")]
        public string Estado { get; set; } = string.Empty;
    }
}