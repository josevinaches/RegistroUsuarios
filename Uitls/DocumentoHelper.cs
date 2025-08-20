using System;
using System.Text.RegularExpressions;

namespace RegistroUsuarios.Utils
{
    public static class DocumentoHelper
    {
        // Secuencia oficial para la letra
        private const string Tabla = "TRWAGMYFPDXBNJZSQVHLCKE";

        // ---------- API principal ----------
        public static bool EsValido(string? doc)
        {
            if (string.IsNullOrWhiteSpace(doc)) return false;
            doc = doc.Trim().ToUpperInvariant();
            return EsDniValido(doc) || EsNieValido(doc);
        }

        public static string? AutocompletarLetra(string? doc)
        {
            if (string.IsNullOrWhiteSpace(doc)) return null;
            doc = doc.Trim().ToUpperInvariant();

            // DNI sin letra: 7-8 dígitos
            if (Regex.IsMatch(doc, @"^\d{7,8}$"))
                return doc + CalcularLetraDni(doc);

            // NIE sin letra: X/Y/Z + 7 dígitos
            if (Regex.IsMatch(doc, @"^[XYZ]\d{7}$"))
                return doc + CalcularLetraNie(doc);

            // DNI con letra -> normaliza
            if (Regex.IsMatch(doc, @"^\d{7,8}[A-Z]$") && EsDniValido(doc)) return doc;

            // NIE con letra -> normaliza
            if (Regex.IsMatch(doc, @"^[XYZ]\d{7}[A-Z]$") && EsNieValido(doc)) return doc;

            return null; // formato desconocido
        }

        // ---------- Cálculo de letra ----------
        public static char CalcularLetraDni(string numeros8)
        {
            if (!Regex.IsMatch(numeros8, @"^\d{7,8}$"))
                throw new ArgumentException("DNI debe tener 7-8 dígitos.");
            int num = int.Parse(numeros8);
            return Tabla[num % 23];
        }
        public static string? ForzarConLetra(string? doc)
        {
            if (string.IsNullOrWhiteSpace(doc)) return null;
            doc = doc.Trim().ToUpperInvariant();

            // DNI solo números (7-8 dígitos) -> completa letra
            if (System.Text.RegularExpressions.Regex.IsMatch(doc, @"^\d{7,8}$"))
                return doc + CalcularLetraDni(doc);

            // NIE base (X/Y/Z + 7 dígitos) -> completa letra
            if (System.Text.RegularExpressions.Regex.IsMatch(doc, @"^[XYZ]\d{7}$"))
                return doc + CalcularLetraNie(doc);

            // DNI/NIE con letra -> valida
            if (EsDniValido(doc) || EsNieValido(doc)) return doc;

            // Cualquier otro formato -> inválido
            return null;
        }

        public static char CalcularLetraNie(string nieSinLetra) // ej: X1234567
        {
            if (!Regex.IsMatch(nieSinLetra, @"^[XYZ]\d{7}$"))
                throw new ArgumentException("NIE debe empezar por X/Y/Z + 7 dígitos.");
            string mapeo = nieSinLetra[0] switch { 'X' => "0", 'Y' => "1", 'Z' => "2", _ => "0" };
            int num = int.Parse(mapeo + nieSinLetra.Substring(1)); // 0/1/2 + 7 dígitos
            return Tabla[num % 23];
        }

        // ---------- Validaciones ----------
        public static bool EsDniValido(string doc) // 8 dígitos + letra
        {
            doc = doc.Trim().ToUpperInvariant();
            if (!Regex.IsMatch(doc, @"^\d{7,8}[A-Z]$")) return false;
            string nums = doc[..^1];
            char letra = doc[^1];
            return CalcularLetraDni(nums) == letra;
        }

        public static bool EsNieValido(string doc) // X/Y/Z + 7 dígitos + letra
        {
            doc = doc.Trim().ToUpperInvariant();
            if (!Regex.IsMatch(doc, @"^[XYZ]\d{7}[A-Z]$")) return false;
            string baseNie = doc[..^1];
            char letra = doc[^1];
            return CalcularLetraNie(baseNie) == letra;
        }
    }
}
