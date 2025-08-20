using System;

namespace RegistroUsuarios.Models
{
    public class Pago
    {
        public int Id { get; set; }
        public int UsuarioId { get; set; }
        public int Anio { get; set; }
        public decimal Importe { get; set; }
        public DateTime FechaVencimiento { get; set; }   // 31/12/Anio
        public DateTime? PagadoEn { get; set; }          // null = pendiente
        public string? Notas { get; set; }               // ← nuevo: notas libres
        public string? Identificador { get; set; }       // ← nuevo: id del pago (ref, recibo, etc.)
        public DateTime CreatedAt { get; set; }
        public bool EstaPagado => PagadoEn != null;
        public bool Vencido => !EstaPagado && DateTime.Today > FechaVencimiento;
    }
}
