using System;
using System.Net.Mail;
using System.Text.RegularExpressions;

namespace RegistroUsuarios.Utils
{
    public static class EmailHelper
    {
        // Valida formato y descarta dominios imposibles (opcional)
        public static bool EsValido(string? email)
        {
            if (string.IsNullOrWhiteSpace(email)) return false;
            email = email.Trim();

            try
            {
                var addr = new MailAddress(email);
                // Rechaza espacios, dobles puntos y sin TLD razonable
                if (!Regex.IsMatch(addr.Address, @"^[^\s@]+@[^\s@]+\.[^\s@]{2,}$")) return false;
                return true;
            }
            catch { return false; }
        }

        public static string Normalizar(string email)
            => email.Trim().ToLowerInvariant();
    }
}

