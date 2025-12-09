using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebappArypsa.Shared
{
    public class Lotes
    {
        [Key]
        public int Id { get; set; } // SQL: id_lote

        [Required]
        public string Numero { get; set; } = string.Empty; // SQL: numero_lote

        [Required]
        public int IdParte { get; set; } // SQL: id_parte (FK)

        [Required]
        public int Cantidad { get; set; } // SQL: cantidad_parte

        [Required]
        public DateTime FechaRegistro { get; set; } = DateTime.Now; // SQL: fecha_registro

        [Required]
        public string Situacion { get; set; } = "Registrado"; // SQL: situacion ('Registrado', 'Almacén', etc.)

        [Required]
        public string Calidad { get; set; } = "Vigente"; // SQL: estatus_calidad ('Vigente', 'Vencido')

        public DateTime UltimaAprobacion { get; set; } // SQL: ultima_aprobacion_calidad

        public bool EstatusBorrado { get; set; } = false; // SQL: estatus_borrado

        // Propiedad de navegación (Para ver datos de la Parte sin hacer otra consulta)
        [ForeignKey("IdParte")]
        public virtual Partes? Parte { get; set; }
    }
}