using System.Text;

namespace SqlEncodingFixer.ConsoleApp.Services
{
    /// <summary>
    /// Servicio de logging configurable
    /// </summary>
    public interface ILoggingService
    {
        void LogInfo(string message);
        void LogWarning(string message);
        void LogError(string message);
        void LogDebug(string message);
    }

    public class LoggingService : ILoggingService
    {
        private readonly string _logFilePath;
        private readonly object _lockObject = new object();

        public LoggingService(string logFilePath)
        {
            _logFilePath = logFilePath;

            // Crear directorio si no existe
            var directory = Path.GetDirectoryName(logFilePath);
            if (!string.IsNullOrEmpty(directory) && !Directory.Exists(directory))
            {
                Directory.CreateDirectory(directory);
            }
        }

        public void LogInfo(string message)
        {
            Log("INFO", message);
        }

        public void LogWarning(string message)
        {
            Log("WARNING", message);
        }

        public void LogError(string message)
        {
            Log("ERROR", message);
        }

        public void LogDebug(string message)
        {
            Log("DEBUG", message);
        }

        private void Log(string level, string message)
        {
            var timestamp = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff");
            var logMessage = $"[{timestamp}] [{level}] {message}{Environment.NewLine}";

            lock (_lockObject)
            {
                try
                {
                    File.AppendAllText(_logFilePath, logMessage, Encoding.UTF8);
                }
                catch
                {
                    // Si no se puede escribir en el archivo, al menos lo mostramos en consola
                    Console.WriteLine(logMessage);
                }
            }

            // También mostrar en consola con colores
            var previousColor = Console.ForegroundColor;
            try
            {
                Console.ForegroundColor = level switch
                {
                    "INFO" => ConsoleColor.White,
                    "WARNING" => ConsoleColor.Yellow,
                    "ERROR" => ConsoleColor.Red,
                    "DEBUG" => ConsoleColor.Gray,
                    _ => ConsoleColor.White
                };
                Console.WriteLine($"[{level}] {message}");
            }
            finally
            {
                Console.ForegroundColor = previousColor;
            }
        }
    }
}
