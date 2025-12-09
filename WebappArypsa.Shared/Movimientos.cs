using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebappArypsa.Shared
{
    public class Movimientos
    {
        [Key]
        public int Id { get; set; } // SQL: id_movimiento

        [Required]
        public int IdLote { get; set; } // SQL: id_lote (FK)

        [Required]
        public int IdUsuario { get; set; } // SQL: id_usuario (FK)

        [Required]
        public string Tipo { get; set; } = string.Empty; // SQL: tipo_movimiento ('Ingreso', 'Embarque', etc.)

        [Required]
        public DateTime FechaHora { get; set; } = DateTime.Now; // SQL: fecha_hora_movimiento

        
        public string Notas { get; set; } = string.Empty; // SQL: notas

        // Propiedades de navegación
        [ForeignKey("IdLote")]
        public virtual Lotes? Lote { get; set; }

        [ForeignKey("IdUsuario")]
        public virtual Usuarios? Usuario { get; set; }
    }
}