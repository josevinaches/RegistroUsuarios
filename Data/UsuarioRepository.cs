using System;
using System.Collections.Generic;
using Dapper;
using Microsoft.Data.Sqlite;
using RegistroUsuarios.Models;

namespace RegistroUsuarios.Data
{
    public class UsuarioRepository
    {
        public bool ExistsNumeroRegistro(string numero, int? excludeId = null)
        {
            using var con = new SqliteConnection(Db.ConnectionString);
            if (excludeId.HasValue)
                return con.ExecuteScalar<int>(
                    "SELECT COUNT(1) FROM Usuarios WHERE NumeroRegistro = @numero AND Id <> @excludeId",
                    new { numero, excludeId }) > 0;

            return con.ExecuteScalar<int>(
                "SELECT COUNT(1) FROM Usuarios WHERE NumeroRegistro = @numero",
                new { numero }) > 0;
        }

        public void Add(Usuario u)
        {
            using var con = new SqliteConnection(Db.ConnectionString);
            const string sql = @"INSERT INTO Usuarios
(NumeroRegistro, Nombre, Telefono, Correo, Documento, FechaNacimiento, Edad, CreatedAt)
VALUES (@NumeroRegistro, @Nombre, @Telefono, @Correo, @Documento, @FechaNacimientoStr, @Edad, @CreatedAtStr);";

            string? fechaNacStr = u.FechaNacimiento?.ToString("yyyy-MM-dd");
            string createdAtStr = (u.CreatedAt == default ? DateTime.Now : u.CreatedAt).ToString("yyyy-MM-dd HH:mm:ss");

            con.Execute(sql, new
            {
                u.NumeroRegistro,
                u.Nombre,
                u.Telefono,
                u.Correo,
                u.Documento,
                FechaNacimientoStr = fechaNacStr,
                u.Edad,
                CreatedAtStr = createdAtStr
            });
        }

        public void Update(Usuario u)
        {
            using var con = new SqliteConnection(Db.ConnectionString);
            const string sql = @"UPDATE Usuarios SET
                NumeroRegistro=@NumeroRegistro,
                Nombre=@Nombre,
                Telefono=@Telefono,
                Correo=@Correo,
                Documento=@Documento,
                FechaNacimiento=@FechaNacimientoStr,
                Edad=@Edad
                WHERE Id=@Id";

            string? fechaNacStr = u.FechaNacimiento?.ToString("yyyy-MM-dd");
            con.Execute(sql, new
            {
                u.NumeroRegistro,
                u.Nombre,
                u.Telefono,
                u.Correo,
                u.Documento,
                FechaNacimientoStr = fechaNacStr,
                u.Edad,
                u.Id
            });
        }

        public void DeleteById(int id)
        {
            using var con = new SqliteConnection(Db.ConnectionString);
            con.Execute("DELETE FROM Usuarios WHERE Id=@id", new { id });
        }

        public IEnumerable<Usuario> GetAll()
        {
            using var con = new SqliteConnection(Db.ConnectionString);
            var rows = con.Query("SELECT * FROM Usuarios ORDER BY Id DESC");

            foreach (var r in rows)
            {
                var fechaNac = ParseDate(r.FechaNacimiento);
                var edad = ParseInt(r.Edad);
                var created = ParseDate(r.CreatedAt) ?? DateTime.Now;

                yield return new Usuario
                {
                    Id = ParseInt(r.Id) ?? 0,
                    NumeroRegistro = Convert.ToString(r.NumeroRegistro) ?? string.Empty,
                    Nombre = Convert.ToString(r.Nombre) ?? string.Empty,
                    Telefono = Convert.ToString(r.Telefono),
                    Correo = Convert.ToString(r.Correo),
                    Documento = Convert.ToString(r.Documento),
                    FechaNacimiento = fechaNac,
                    Edad = edad,
                    CreatedAt = created
                };
            }
        }

        public IEnumerable<Usuario> Search(string q, int take = 100, int skip = 0)
        {
            using var con = new SqliteConnection(Db.ConnectionString);
            string like = $"%{q}%";
            var rows = con.Query(@"
                SELECT * FROM Usuarios
                WHERE Nombre LIKE @like
                   OR NumeroRegistro LIKE @like
                   OR Documento LIKE @like
                   OR Correo LIKE @like
                   OR Telefono LIKE @like
                ORDER BY Nombre
                LIMIT @take OFFSET @skip",
                new { like, take, skip });

            foreach (var r in rows)
            {
                var fechaNac = ParseDate(r.FechaNacimiento);
                var edad = ParseInt(r.Edad);
                var created = ParseDate(r.CreatedAt) ?? DateTime.Now;

                yield return new Usuario
                {
                    Id = ParseInt(r.Id) ?? 0,
                    NumeroRegistro = Convert.ToString(r.NumeroRegistro) ?? string.Empty,
                    Nombre = Convert.ToString(r.Nombre) ?? string.Empty,
                    Telefono = Convert.ToString(r.Telefono),
                    Correo = Convert.ToString(r.Correo),
                    Documento = Convert.ToString(r.Documento),
                    FechaNacimiento = fechaNac,
                    Edad = edad,
                    CreatedAt = created
                };
            }
        }

        // ===== Helpers seguros (evitan variables no asignadas) =====
        private static DateTime? ParseDate(object? value)
        {
            var s = value as string ?? Convert.ToString(value);
            if (!string.IsNullOrWhiteSpace(s) && DateTime.TryParse(s, out DateTime dt))
                return dt;
            return null;
        }

        private static int? ParseInt(object? value)
        {
            if (value is int i) return i;
            var s = Convert.ToString(value);
            if (!string.IsNullOrWhiteSpace(s) && int.TryParse(s, out int n))
                return n;
            return null;
        }
    }
}
