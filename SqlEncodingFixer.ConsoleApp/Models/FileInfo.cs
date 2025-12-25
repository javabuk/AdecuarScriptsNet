using System.Text;

namespace SqlEncodingFixer.ConsoleApp.Models
{
    /// <summary>
    /// Información sobre un archivo SQL incluyendo encoding y tipo de retorno de carro
    /// </summary>
    public class SqlFileInfo
    {
        public string FilePath { get; set; } = string.Empty;
        public string FileName { get; set; } = string.Empty;
        public Encoding DetectedEncoding { get; set; } = Encoding.UTF8;
        public string LineEnding { get; set; } = "LF"; // LF o CRLF
        public bool IsCorrect { get; set; } // true si encoding es UTF-8 y line ending es el esperado
        public long FileSizeBytes { get; set; }
    }
}
