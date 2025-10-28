using System;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using Microsoft.Extensions.Configuration;
using POSBusSuray.Visualizador.Models;
using Serilog;

namespace POSBusSuray.Visualizador.Config
{
    /// <summary>
    /// Manejador de configuración de la aplicación
    /// </summary>
    public class AppConfig
    {
        private static readonly ILogger _logger = Log.ForContext<AppConfig>();
        private static AppConfiguration? _configuration;
        private static readonly string _configFilePath = "appsettings.json";
        private static readonly byte[] _encryptionKey = Encoding.UTF8.GetBytes("POSBusSuray2025SecureKey1234567890"); // 32 bytes

        /// <summary>
        /// Obtiene la configuración actual de la aplicación
        /// </summary>
        public static AppConfiguration Configuration
        {
            get
            {
                if (_configuration == null)
                {
                    CargarConfiguracion();
                }
                return _configuration ?? new AppConfiguration();
            }
        }

        /// <summary>
        /// Carga la configuración desde el archivo appsettings.json
        /// </summary>
        public static void CargarConfiguracion()
        {
            try
            {
                if (!File.Exists(_configFilePath))
                {
                    _logger.Warning("Archivo de configuración no encontrado, creando uno por defecto");
                    CrearConfiguracionPorDefecto();
                }

                var builder = new ConfigurationBuilder()
                    .SetBasePath(Directory.GetCurrentDirectory())
                    .AddJsonFile(_configFilePath, optional: false, reloadOnChange: true);

                var config = builder.Build();

                _configuration = new AppConfiguration
                {
                    DatabaseConnection = config.GetSection("DatabaseConnection").Get<DatabaseConfiguration>() ?? new(),
                    AppSettings = config.GetSection("AppSettings").Get<AppSettings>() ?? new(),
                    Export = config.GetSection("Export").Get<ExportSettings>() ?? new()
                };

                // Desencriptar contraseña si está encriptada
                if (!string.IsNullOrEmpty(_configuration.DatabaseConnection.Password))
                {
                    try
                    {
                        _configuration.DatabaseConnection.Password =
                            DesencriptarTexto(_configuration.DatabaseConnection.Password);
                    }
                    catch
                    {
                        // Si falla, asumimos que ya está en texto plano
                        _logger.Warning("No se pudo desencriptar la contraseña, usando valor original");
                    }
                }

                _logger.Information("Configuración cargada exitosamente");
            }
            catch (Exception ex)
            {
                _logger.Error(ex, "Error al cargar configuración");
                _configuration = new AppConfiguration();
            }
        }

        /// <summary>
        /// Guarda la configuración actual en el archivo
        /// </summary>
        public static void GuardarConfiguracion()
        {
            try
            {
                if (_configuration == null)
                {
                    _logger.Error("No hay configuración para guardar");
                    return;
                }

                // Crear una copia para encriptar la contraseña
                var configParaGuardar = new
                {
                    DatabaseConnection = new
                    {
                        _configuration.DatabaseConnection.Host,
                        _configuration.DatabaseConnection.Port,
                        _configuration.DatabaseConnection.Database,
                        _configuration.DatabaseConnection.Username,
                        Password = EncriptarTexto(_configuration.DatabaseConnection.Password),
                        _configuration.DatabaseConnection.SslMode,
                        _configuration.DatabaseConnection.Timeout
                    },
                    _configuration.AppSettings,
                    _configuration.Export
                };

                var options = new JsonSerializerOptions
                {
                    WriteIndented = true,
                    PropertyNamingPolicy = JsonNamingPolicy.CamelCase
                };

                string json = JsonSerializer.Serialize(configParaGuardar, options);
                File.WriteAllText(_configFilePath, json);

                _logger.Information("Configuración guardada exitosamente");
            }
            catch (Exception ex)
            {
                _logger.Error(ex, "Error al guardar configuración");
                throw;
            }
        }

        /// <summary>
        /// Crea un archivo de configuración por defecto
        /// </summary>
        private static void CrearConfiguracionPorDefecto()
        {
            _configuration = new AppConfiguration();
            GuardarConfiguracion();
        }

        /// <summary>
        /// Actualiza la configuración de base de datos
        /// </summary>
        public static void ActualizarConfiguracionBaseDatos(DatabaseConfiguration dbConfig)
        {
            if (_configuration == null)
            {
                CargarConfiguracion();
            }

            if (_configuration != null)
            {
                _configuration.DatabaseConnection = dbConfig;
                GuardarConfiguracion();
                _logger.Information("Configuración de base de datos actualizada");
            }
        }

        /// <summary>
        /// Actualiza la configuración de la aplicación
        /// </summary>
        public static void ActualizarConfiguracionApp(AppSettings appSettings)
        {
            if (_configuration == null)
            {
                CargarConfiguracion();
            }

            if (_configuration != null)
            {
                _configuration.AppSettings = appSettings;
                GuardarConfiguracion();
                _logger.Information("Configuración de aplicación actualizada");
            }
        }

        #region Encriptación

        /// <summary>
        /// Encripta un texto usando AES
        /// </summary>
        private static string EncriptarTexto(string textoPlano)
        {
            if (string.IsNullOrEmpty(textoPlano))
                return string.Empty;

            try
            {
                using var aes = Aes.Create();
                aes.Key = _encryptionKey;
                aes.GenerateIV();

                var encryptor = aes.CreateEncryptor(aes.Key, aes.IV);

                using var msEncrypt = new MemoryStream();
                // Primero escribimos el IV
                msEncrypt.Write(aes.IV, 0, aes.IV.Length);

                using (var csEncrypt = new CryptoStream(msEncrypt, encryptor, CryptoStreamMode.Write))
                using (var swEncrypt = new StreamWriter(csEncrypt))
                {
                    swEncrypt.Write(textoPlano);
                }

                return Convert.ToBase64String(msEncrypt.ToArray());
            }
            catch (Exception ex)
            {
                _logger.Error(ex, "Error al encriptar texto");
                return textoPlano; // Si falla, retornar texto plano
            }
        }

        /// <summary>
        /// Desencripta un texto usando AES
        /// </summary>
        private static string DesencriptarTexto(string textoCifrado)
        {
            if (string.IsNullOrEmpty(textoCifrado))
                return string.Empty;

            try
            {
                byte[] fullCipher = Convert.FromBase64String(textoCifrado);

                using var aes = Aes.Create();
                aes.Key = _encryptionKey;

                // Extraer IV (primeros 16 bytes)
                byte[] iv = new byte[16];
                Array.Copy(fullCipher, 0, iv, 0, iv.Length);
                aes.IV = iv;

                var decryptor = aes.CreateDecryptor(aes.Key, aes.IV);

                using var msDecrypt = new MemoryStream(fullCipher, iv.Length, fullCipher.Length - iv.Length);
                using var csDecrypt = new CryptoStream(msDecrypt, decryptor, CryptoStreamMode.Read);
                using var srDecrypt = new StreamReader(csDecrypt);

                return srDecrypt.ReadToEnd();
            }
            catch (Exception ex)
            {
                _logger.Error(ex, "Error al desencriptar texto");
                throw;
            }
        }

        #endregion

        /// <summary>
        /// Obtiene la versión de la aplicación
        /// </summary>
        public static string ObtenerVersion()
        {
            try
            {
                var version = System.Reflection.Assembly.GetExecutingAssembly().GetName().Version;
                return version != null ? $"{version.Major}.{version.Minor}.{version.Build}" : "1.0.0";
            }
            catch
            {
                return "1.0.0";
            }
        }

        /// <summary>
        /// Valida la configuración actual
        /// </summary>
        public static bool ValidarConfiguracion()
        {
            if (_configuration == null)
            {
                return false;
            }

            // Validar configuración de base de datos
            if (string.IsNullOrWhiteSpace(_configuration.DatabaseConnection.Host) ||
                string.IsNullOrWhiteSpace(_configuration.DatabaseConnection.Database) ||
                string.IsNullOrWhiteSpace(_configuration.DatabaseConnection.Username))
            {
                _logger.Warning("Configuración de base de datos incompleta");
                return false;
            }

            return true;
        }
    }
}
