using System;
using System.IO;
using System.Windows;
using POSBusSuray.Visualizador.Config;
using Serilog;

namespace POSBusSuray.Visualizador
{
    /// <summary>
    /// Lógica de interacción para App.xaml
    /// </summary>
    public partial class App : Application
    {
        /// <summary>
        /// Se ejecuta al iniciar la aplicación
        /// </summary>
        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            // Configurar Serilog para logging
            ConfigurarLogging();

            Log.Information("=== Iniciando POSBUS Suray Visualizador ===");
            Log.Information($"Versión: {AppConfig.ObtenerVersion()}");
            Log.Information($"Fecha: {DateTime.Now:dd/MM/yyyy HH:mm:ss}");

            try
            {
                // Cargar configuración
                AppConfig.CargarConfiguracion();
                Log.Information("Configuración cargada exitosamente");

                // Validar configuración
                if (!AppConfig.ValidarConfiguracion())
                {
                    Log.Warning("La configuración no es válida, se usarán valores por defecto");
                }

                // Crear directorios necesarios
                CrearDirectoriosNecesarios();

                // La MainWindow se abrirá automáticamente por StartupUri en App.xaml
            }
            catch (Exception ex)
            {
                Log.Fatal(ex, "Error crítico al iniciar la aplicación");
                MessageBox.Show(
                    $"Error al iniciar la aplicación:\n{ex.Message}",
                    "Error de Inicio",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);

                Shutdown(1);
            }
        }

        /// <summary>
        /// Se ejecuta al cerrar la aplicación
        /// </summary>
        protected override void OnExit(ExitEventArgs e)
        {
            Log.Information("=== Cerrando POSBUS Suray Visualizador ===");
            Log.CloseAndFlush();

            base.OnExit(e);
        }

        /// <summary>
        /// Configura el sistema de logging con Serilog
        /// </summary>
        private void ConfigurarLogging()
        {
            // Crear directorio de logs si no existe
            string logDirectory = "logs";
            if (!Directory.Exists(logDirectory))
            {
                Directory.CreateDirectory(logDirectory);
            }

            // Configurar Serilog
            Log.Logger = new LoggerConfiguration()
                .MinimumLevel.Debug()
                .WriteTo.File(
                    path: Path.Combine(logDirectory, $"app-{DateTime.Now:yyyyMMdd}.log"),
                    outputTemplate: "{Timestamp:yyyy-MM-dd HH:mm:ss.fff zzz} [{Level:u3}] {Message:lj}{NewLine}{Exception}",
                    rollingInterval: RollingInterval.Day,
                    retainedFileCountLimit: 30,
                    shared: true)
                .CreateLogger();
        }

        /// <summary>
        /// Crea los directorios necesarios para la aplicación
        /// </summary>
        private void CrearDirectoriosNecesarios()
        {
            try
            {
                string[] directorios = { "logs", "exports", "templates" };

                foreach (string directorio in directorios)
                {
                    if (!Directory.Exists(directorio))
                    {
                        Directory.CreateDirectory(directorio);
                        Log.Debug($"Directorio creado: {directorio}");
                    }
                }
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Error al crear directorios necesarios");
            }
        }

        /// <summary>
        /// Maneja excepciones no controladas
        /// </summary>
        private void Application_DispatcherUnhandledException(object sender, System.Windows.Threading.DispatcherUnhandledExceptionEventArgs e)
        {
            Log.Error(e.Exception, "Excepción no controlada en la aplicación");

            MessageBox.Show(
                $"Ha ocurrido un error inesperado:\n{e.Exception.Message}\n\nLa aplicación se cerrará.",
                "Error Inesperado",
                MessageBoxButton.OK,
                MessageBoxImage.Error);

            e.Handled = true;
            Shutdown(1);
        }
    }
}
