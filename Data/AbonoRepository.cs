using System;
using System.Collections.Generic;
using System.Linq;
using Dapper;
using Microsoft.Data.Sqlite;
using RegistroUsuarios.Models;

namespace RegistroUsuarios.Data
{
    public class AbonoRepository
    {
       // readonly string _cs = "Data Source=registro.db";
        private readonly string _conn;

        public void Delete(int abonoId)
        {
            using var cn = new SqliteConnection(_conn);
            cn.Open();
            cn.Execute("DELETE FROM Abonos WHERE Id=@abonoId", new { abonoId });
        }

        public void DeleteAll(int pagoId)
        {
            using var cn = new SqliteConnection(_conn);
            cn.Open();
            cn.Execute("DELETE FROM Abonos WHERE PagoId=@pagoId", new { pagoId });
        }
        public AbonoRepository(string? connectionString = null)
        {

            _conn = string.IsNullOrWhiteSpace(connectionString)
                ? "Data Source=registro.db" // ajusta si ya usas otra cadena
                : connectionString;

            
        }

        private SqliteConnection GetConnection() => new(_conn);

        //        private void EnsureCreated()
//        {
//            using var cn = GetConnection();
//            cn.Open();
//            // Tabla e índices
//            cn.Execute(@"
//CREATE TABLE IF NOT EXISTS Abonos (
//    Id              INTEGER PRIMARY KEY AUTOINCREMENT,
//    PagoId          INTEGER NOT NULL,
//    FechaAbono      TEXT    NOT NULL,          -- ISO8601
//    Monto           REAL    NOT NULL,          -- decimal almacenado como REAL
//    MedioPago       TEXT    NULL,
//    RefTransaccion  TEXT    NULL,
//    Notas           TEXT    NULL,
//    CreatedAt       TEXT    NOT NULL
//);
//CREATE INDEX IF NOT EXISTS IX_Abonos_PagoId ON Abonos(PagoId);
//");
//        }

        public int Add(Abono a)
        {
            const string sql = @"
INSERT INTO Abonos (PagoId, FechaAbono, Monto, MedioPago, RefTransaccion, Notas, CreatedAt)
VALUES (@PagoId, @FechaAbono, @Monto, @MedioPago, @RefTransaccion, @Notas, @CreatedAt);
SELECT last_insert_rowid();";
            using var cn = GetConnection();
            cn.Open();
            var id = cn.ExecuteScalar<long>(sql, new
            {
                a.PagoId,
                FechaAbono = a.FechaAbono.ToString("yyyy-MM-dd"),
                a.Monto,
                a.MedioPago,
                a.RefTransaccion,
                a.Notas,
                CreatedAt = a.CreatedAt.ToString("yyyy-MM-dd HH:mm:ss")
            });
            return (int)id;
        }

        public void Update(Abono a)
        {
            const string sql = @"
UPDATE Abonos
SET FechaAbono = @FechaAbono,
    Monto = @Monto,
    MedioPago = @MedioPago,
    RefTransaccion = @RefTransaccion,
    Notas = @Notas
WHERE Id = @Id;";
            using var cn = GetConnection();
            cn.Open();
            cn.Execute(sql, new
            {
                a.Id,
                FechaAbono = a.FechaAbono.ToString("yyyy-MM-dd"),
                a.Monto,
                a.MedioPago,
                a.RefTransaccion,
                a.Notas
            });
        }

      

        public IEnumerable<Abono> GetByPago(int pagoId)
        {
            const string sql = @"
SELECT Id, PagoId,
       DATE(FechaAbono) as FechaAbono,
       Monto, MedioPago, RefTransaccion, Notas, CreatedAt
FROM Abonos
WHERE PagoId = @PagoId
ORDER BY DATE(FechaAbono) DESC, Id DESC;";
            using var cn = GetConnection();
            cn.Open();

            // Mapeo manual para DateTime por seguridad
            var rows = cn.Query(sql, new { PagoId = pagoId }).ToList();

            return rows.Select(r => new Abono
            {
                Id = (int)r.Id,
                PagoId = (int)r.PagoId,
                FechaAbono = DateTime.Parse(r.FechaAbono),
                Monto = Convert.ToDecimal(r.Monto),
                MedioPago = (string?)r.MedioPago,
                RefTransaccion = (string?)r.RefTransaccion,
                Notas = (string?)r.Notas,
                CreatedAt = DateTime.TryParse((string?)r.CreatedAt, out var ca) ? ca : DateTime.MinValue
            });
        }

        public decimal TotalAbonado(int pagoId)
        {
            using var cn = GetConnection();
            cn.Open();
            // CAST asegura tipo numérico estable y COALESCE evita null
            var total = cn.ExecuteScalar<decimal>(
                "SELECT COALESCE(CAST(SUM(Monto) AS REAL), 0.0) FROM Abonos WHERE PagoId=@pagoId",
                new { pagoId });
            return total;
        }

    }
}


