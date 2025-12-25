namespace SqlEncodingFixer.ConsoleApp.Models
{
    /// <summary>
    /// Opciones de configuración de la aplicación
    /// </summary>
    public class ApplicationOptions
    {
        public string SourceDirectory { get; set; } = string.Empty;
        public string FileExtension { get; set; } = "sql";
        public string TargetLineEnding { get; set; } = "LF"; // LF o CRLF
        public string? BackupDirectory { get; set; }
        public bool DryRun { get; set; } = false;
    }
}
