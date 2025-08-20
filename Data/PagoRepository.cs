using Dapper;
using Microsoft.Data.Sqlite;
using RegistroUsuarios.Models;
using System;
using System.Collections.Generic;
using System.Linq;

namespace RegistroUsuarios.Data
{
    public class PagoRepository
    {
        readonly string _cs = Db.ConnectionString;

        // Lee pagos por usuario (para tu grid)
        public IEnumerable<Pago> GetByUsuario(int usuarioId)
        {
            const string sql = @"
SELECT Id, UsuarioId, Anio, Importe, FechaVencimiento, PagadoEn, Notas, Identificador, CreatedAt
FROM Pagos
WHERE UsuarioId=@usuarioId
ORDER BY Anio DESC, Id DESC;";
            using var cn = new SqliteConnection(_cs);
            return cn.Query<Pago>(sql, new { usuarioId });
        }

        // Crea si no existe la cuota anual; si existe, deja o actualiza importe/NI si los pasas (>0 o no nulos)
        public void EnsureAnual(int usuarioId, int anio, decimal importe, string? notas, string? ident)
        {
            using var cn = new SqliteConnection(_cs);
            cn.Open();

            var id = cn.ExecuteScalar<int?>(
                "SELECT Id FROM Pagos WHERE UsuarioId=@usuarioId AND Anio=@anio",
                new { usuarioId, anio });

            var venc = new DateTime(anio, 12, 31);

            if (id is null)
            {
                cn.Execute(@"
INSERT INTO Pagos(UsuarioId, Anio, Importe, FechaVencimiento, PagadoEn, Notas, Identificador, CreatedAt)
VALUES(@usuarioId, @anio, @importe, @venc, NULL, @notas, @ident, @now);",
                    new { usuarioId, anio, importe, venc = venc.ToString("yyyy-MM-dd"), notas, ident, now = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") });
            }
            else
            {
                cn.Execute(@"
UPDATE Pagos
SET Importe = CASE WHEN @importe > 0 THEN @importe ELSE Importe END,
    Notas = COALESCE(@notas, Notas),
    Identificador = COALESCE(@ident, Identificador),
    FechaVencimiento = @venc
WHERE Id=@id;",
                    new { id, importe, notas, ident, venc = venc.ToString("yyyy-MM-dd") });

                // Si cambió el importe, podría afectar PagadoEn
                Recalcular(id.Value);
            }
        }

        public void MarcarPagado(int pagoId, DateTime fecha)
        {
            using var cn = new SqliteConnection(_cs);
            cn.Execute("UPDATE Pagos SET PagadoEn=@f WHERE Id=@pagoId",
                new { f = fecha.ToString("yyyy-MM-dd"), pagoId });
        }


        public void ActualizarImporte(int pagoId, decimal nuevoImporte)
        {
            using var cn = new SqliteConnection(_cs);
            cn.Open();
            cn.Execute("UPDATE Pagos SET Importe=@imp WHERE Id=@id", new { imp = nuevoImporte, id = pagoId });
            Recalcular(pagoId); // asegurar coherencia con abonos
        }

        public void ActualizarNotasIdentificador(int pagoId, string? notas, string? ident)
        {
            using var cn = new SqliteConnection(_cs);
            cn.Execute("UPDATE Pagos SET Notas=@notas, Identificador=@ident WHERE Id=@id",
                new { notas, ident, id = pagoId });
        }

        public void Eliminar(int pagoId)
        {
            using var cn = new SqliteConnection(_cs);
            cn.Open();
            using var tx = cn.BeginTransaction();
            // Si quieres cascada manual de abonos:
            cn.Execute("DELETE FROM Abonos WHERE PagoId=@id", new { id = pagoId }, tx);
            cn.Execute("DELETE FROM Pagos WHERE Id=@id", new { id = pagoId }, tx);
            tx.Commit();
        }

        // ====== Coherencia: PagadoEn depende de los abonos ======
        public void Recalcular(int pagoId)
        {
            using var cn = new SqliteConnection(_cs);
            cn.Open();

            var total = cn.ExecuteScalar<decimal>("SELECT Importe FROM Pagos WHERE Id=@pagoId", new { pagoId });
            var abonado = cn.ExecuteScalar<decimal>("SELECT COALESCE(SUM(Monto),0) FROM Abonos WHERE PagoId=@pagoId", new { pagoId });

            string? pagadoEn = null;
            if (total > 0 && abonado >= total)
            {
                // última fecha de abono, formateada como date-only
                pagadoEn = cn.ExecuteScalar<string>(
                    "SELECT DATE(MAX(FechaAbono)) FROM Abonos WHERE PagoId=@pagoId", new { pagoId });
            }

            cn.Execute("UPDATE Pagos SET PagadoEn=@pagadoEn WHERE Id=@pagoId", new { pagadoEn, pagoId });
        }


        // Utilidad para resumen
        public decimal GetAbonado(int pagoId)
        {
            using var cn = new SqliteConnection(_cs);
            return cn.ExecuteScalar<decimal>("SELECT IFNULL(SUM(Monto),0) FROM Abonos WHERE PagoId=@pagoId", new { pagoId });
        }
    }
}
