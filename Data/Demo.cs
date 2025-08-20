using Dapper;
using DocumentFormat.OpenXml.ExtendedProperties;
using Microsoft.Data.Sqlite;
using RegistroUsuarios.Models;
using System;
using System.Collections.Generic;

namespace RegistroUsuarios.Data
{
    public static class Demo
    {
        // Parámetros demo
        private const string NR = "TEST-0001";
        private const string NOMBRE = "Juan Pérez (DEMO)";
        private const int ANIO = 2025;
        private const decimal IMPORTE = 120.00m;
        private const string ID_PAGO = "DEMO-2025-001";
        private const string NOTA_PAGO = "Cuota anual de demostración";

        public static int Run()
        {
            using var con = new SqliteConnection(Db.ConnectionString);

            // 1) Usuario (si no existe)
            var uid = con.ExecuteScalar<int?>("SELECT Id FROM Usuarios WHERE NumeroRegistro=@nr", new { nr = NR });
            if (uid is null)
            {
                var repoU = new UsuarioRepository();
                repoU.Add(new Usuario
                {
                    NumeroRegistro = NR,
                    Nombre = NOMBRE,
                    Telefono = "600000000",
                    Correo = "demo@example.com",
                    Documento = "00000000X",
                    FechaNacimiento = new DateTime(1990, 1, 1),
                    Edad = 35,
                    CreatedAt = DateTime.Now
                });
                uid = con.ExecuteScalar<int>("SELECT Id FROM Usuarios WHERE NumeroRegistro=@nr", new { nr = NR });
            }

            // 2) Pago anual (si no existe en ese año)
            var pid = con.ExecuteScalar<int?>(
                "SELECT Id FROM Pagos WHERE UsuarioId=@u AND Anio=@a LIMIT 1",
                new { u = uid, a = ANIO });

            if (pid is null)
            {
                var repo = new PagoRepository();
                repo.EnsureAnual(uid.Value, ANIO, IMPORTE, NOTA_PAGO, ID_PAGO);

                pid = con.ExecuteScalar<int>(
                    "SELECT Id FROM Pagos WHERE UsuarioId=@u AND Anio=@a ORDER BY Id DESC LIMIT 1",
                    new { u = uid, a = ANIO });
            }


            // 3) Abonos (si no hay, crear dos)
            var tieneAbonos = con.ExecuteScalar<long>(
                "SELECT COUNT(1) FROM Abonos WHERE PagoId=@p", new { p = pid }) > 0;

            if (!tieneAbonos)
            {
                var repoA = new AbonoRepository();
                repoA.Add(new Abono
                {
                    PagoId = pid.Value,
                    FechaAbono = DateTime.Today.AddDays(-10),
                    Monto = 50.00m,
                    MedioPago = "Tarjeta",
                    RefTransaccion = "DEM-AB-001",
                    Notas = "Primer abono",
                    CreatedAt = DateTime.Now
                });
                repoA.Add(new Abono
                {
                    PagoId = pid.Value,
                    FechaAbono = DateTime.Today.AddDays(-2),
                    Monto = 70.00m,
                    MedioPago = "Transferencia",
                    RefTransaccion = "DEM-AB-002",
                    Notas = "Segundo abono",
                    CreatedAt = DateTime.Now
                });
            }

            return uid.Value; // devuelve el Id de usuario demo
        }
    }
}

