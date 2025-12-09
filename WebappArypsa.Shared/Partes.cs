using System.ComponentModel.DataAnnotations;

namespace WebappArypsa.Shared
{
    public class Partes
    {
        [Key]
        public int Id { get; set; } // SQL: id_parte

        [Required(ErrorMessage = "El número de parte es obligatorio")]
        public string Numero { get; set; } = string.Empty; // SQL: numero_parte

        public string Descripcion { get; set; } = string.Empty; // SQL: descripcion

        public bool Vigente { get; set; } = true; // SQL: estatus_vigencia (1=Activo, 0=Inactivo)

        public bool EstatusBorrado { get; set; } = false; // SQL: estatus_borrado
    }
}