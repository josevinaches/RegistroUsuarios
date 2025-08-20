using System;

namespace RegistroUsuarios.Models
{
    public class Abono
    {
        public int Id { get; set; }
        public int PagoId { get; set; }
        public DateTime FechaAbono { get; set; }
        public decimal Monto { get; set; }
        public string? MedioPago { get; set; }
        public string? RefTransaccion { get; set; }
        public string? Notas { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}

