using System;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Threading;
using System.Windows.Forms;
using QuestPDF.Infrastructure;

namespace RegistroUsuarios
{
    internal static class Program
    {
        // --- Instancia única (opcional) ---
        private static Mutex? _singleInstanceMutex;

        // --- Logging simple a archivo ---
        private static string LogDir =>
            Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                         "RegistroUsuarios", "logs");

        private static string LogFilePath =>
            Path.Combine(LogDir, $"{DateTime.Now:yyyy-MM-dd}.log");

        [STAThread]
        static void Main()
        {
            // 1) Config temprana (antes de cualquier otra cosa)
            QuestPDF.Settings.License = LicenseType.Community;
            System.Text.Encoding.RegisterProvider(System.Text.CodePagesEncodingProvider.Instance);
            Application.SetUnhandledExceptionMode(UnhandledExceptionMode.CatchException);

            // Cultura opcional (coméntalo si no quieres forzarla)
            CultureInfo.DefaultThreadCurrentCulture = new CultureInfo("es-ES");
            CultureInfo.DefaultThreadCurrentUICulture = new CultureInfo("es-ES");

            // Crea carpeta de logs y listener de Trace
            InitLogging();

            // Handlers globales
            Application.ThreadException += (_, e) => HandleUiException(e.Exception);
            AppDomain.CurrentDomain.UnhandledException += (_, e) =>
                HandleNonUiException(e.ExceptionObject as Exception);

            // 2) Instancia única (opcional)
            bool createdNew = false;
            _singleInstanceMutex = new Mutex(true, "RegistroUsuarios_SingleInstance", out createdNew);
            if (!createdNew)
            {
                MessageBox.Show("La aplicación ya está en ejecución.", "Registro de usuarios",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            // 3) Inicialización de servicios base (BD)
            try
            {
                Trace.WriteLine("[INIT] Inicializando base de datos…");
                Data.Db.Init();
                Trace.WriteLine("[INIT] Base de datos OK.");
            }
            catch (Exception ex)
            {
                LogError(ex, "Fallo inicializando la base de datos");
                ShowError(
                    "No se pudo inicializar la base de datos. La aplicación se cerrará.",
                    ex,
                    allowCopyToClipboard: true
                );
                return;
            }

            // 4) Arranque de WinForms
            ApplicationConfiguration.Initialize();
            Application.Run(new Forms.FrmInicio());
        }

        // ------------------------
        // Helpers de logging/errores
        // ------------------------
        private static void InitLogging()
        {
            try
            {
                Directory.CreateDirectory(LogDir);

                // Redirige Trace a archivo (rotación diaria por nombre)
                var textListener = new TextWriterTraceListener(LogFilePath) { TraceOutputOptions = TraceOptions.DateTime };
                Trace.AutoFlush = true;
                Trace.Listeners.Clear();
                Trace.Listeners.Add(textListener);

                Trace.WriteLine($"========== Inicio {DateTime.Now:yyyy-MM-dd HH:mm:ss} ==========");
                Trace.WriteLine("[INIT] Logging inicializado.");
            }
            catch
            {
                // Si el logging falla, no bloqueamos la app.
            }
        }

        private static void LogError(Exception ex, string context)
        {
            try
            {
                Trace.WriteLine($"[ERROR] {context}");
                Trace.WriteLine(ex.ToString());
            }
            catch { /* no-op */ }
        }

        private static void HandleUiException(Exception? ex)
        {
            if (ex == null) return;
            LogError(ex, "Excepción no controlada (UI thread)");
            ShowError("Ocurrió un error y la operación no pudo completarse.", ex, allowCopyToClipboard: true);
        }

        private static void HandleNonUiException(Exception? ex)
        {
            if (ex == null) return;
            LogError(ex, "Excepción no controlada (Non-UI thread)");
            ShowError("Se produjo un error inesperado y la aplicación debe cerrarse.", ex, allowCopyToClipboard: true);
            // Opcional: Environment.Exit(1);
        }

        private static void ShowError(string message, Exception ex, bool allowCopyToClipboard)
        {
            string details = ex.ToString();
            var result = MessageBox.Show(
                $"{message}\n\nDetalles:\n{ex.Message}\n\n" +
                (allowCopyToClipboard ? "¿Quieres copiar los detalles completos al portapapeles?" : ""),
                "Error",
                allowCopyToClipboard ? MessageBoxButtons.YesNo : MessageBoxButtons.OK,
                MessageBoxIcon.Error
            );

            if (allowCopyToClipboard && result == DialogResult.Yes)
            {
                try { Clipboard.SetText(details); }
                catch { /* portapapeles no disponible */ }
            }
        }
    }
}
