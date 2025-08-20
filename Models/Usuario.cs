using System;

namespace RegistroUsuarios.Models
{
    public class Usuario
    {
        public int Id { get; set; }
        public string NumeroRegistro { get; set; } = string.Empty;
        public string Nombre { get; set; } = string.Empty;
        public string? Telefono { get; set; }
        public string? Correo { get; set; }
        public string? Documento { get; set; }
        public DateTime? FechaNacimiento { get; set; }
        public int? Edad { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
