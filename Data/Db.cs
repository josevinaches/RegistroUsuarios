using System;
using System.IO;
using Microsoft.Data.Sqlite;

namespace RegistroUsuarios.Data
{
    public static class Db
    {
        public static string DbPath { get; } = Path.Combine(AppContext.BaseDirectory, "registro.db");
        public static string ConnectionString => $"Data Source={DbPath}";

        public static void Init()
        {
            var firstTime = !File.Exists(DbPath);
            if (firstTime)
            {
                using var fs = File.Create(DbPath);
                fs.Close();
            }

            using var con = new SqliteConnection(ConnectionString);
            con.Open();

            // ¡ACTÍVALO SIEMPRE!
            using (var pragma = con.CreateCommand())
            {
                pragma.CommandText = "PRAGMA foreign_keys = ON;";
                pragma.ExecuteNonQuery();
            }

            using var cmd = con.CreateCommand();
            cmd.CommandText = @"
    CREATE TABLE IF NOT EXISTS Usuarios (
        Id INTEGER PRIMARY KEY AUTOINCREMENT,
        NumeroRegistro TEXT NOT NULL UNIQUE,
        Nombre TEXT NOT NULL,
        Telefono TEXT,
        Correo TEXT,
        Documento TEXT,
        FechaNacimiento TEXT,
        Edad INTEGER,
        CreatedAt TEXT NOT NULL
    );
    -- deja SOLO uno de estos dos (recomiendo el UNIQUE parcial):
    CREATE UNIQUE INDEX IF NOT EXISTS IX_Usuarios_Documento ON Usuarios(Documento) WHERE Documento IS NOT NULL;
    CREATE INDEX IF NOT EXISTS IX_Usuarios_Nombre ON Usuarios(Nombre);
    CREATE INDEX IF NOT EXISTS IX_Usuarios_NumeroRegistro ON Usuarios(NumeroRegistro);

    CREATE TABLE IF NOT EXISTS Pagos (
        Id INTEGER PRIMARY KEY AUTOINCREMENT,
        UsuarioId INTEGER NOT NULL,
        Anio INTEGER NOT NULL,
        Importe REAL NOT NULL,
        FechaVencimiento TEXT NOT NULL,
        PagadoEn TEXT NULL,
        Notas TEXT NULL,
        Identificador TEXT NULL,
        CreatedAt TEXT NOT NULL,
        UNIQUE (UsuarioId, Anio),
        FOREIGN KEY (UsuarioId) REFERENCES Usuarios(Id) ON DELETE CASCADE
    );

    CREATE TABLE IF NOT EXISTS Abonos (
        Id INTEGER PRIMARY KEY AUTOINCREMENT,
        PagoId INTEGER NOT NULL,
        FechaAbono TEXT NOT NULL,
        Monto REAL NOT NULL,
        MedioPago TEXT NULL,
        RefTransaccion TEXT NULL,
        Notas TEXT NULL,
        CreatedAt TEXT NOT NULL,
        FOREIGN KEY (PagoId) REFERENCES Pagos(Id) ON DELETE CASCADE
    );
    CREATE INDEX IF NOT EXISTS IX_Abonos_PagoId ON Abonos(PagoId);
";
            cmd.ExecuteNonQuery();
        }
    }
}
