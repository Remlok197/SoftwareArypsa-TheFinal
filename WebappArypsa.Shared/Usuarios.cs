using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace WebappArypsa.Shared
{
    public class Usuarios
    {
        [Key]
        public int Id { get; set; }
        [Required]
        public string Nombre { get; set; } = string.Empty;
        [Required]
        public string Rol { get; set; } = string.Empty;
        [Required]
        public string Contrasena {  get; set; } = string.Empty;
        public bool EstatusBorrado { get; set; } = false;
    }
}
