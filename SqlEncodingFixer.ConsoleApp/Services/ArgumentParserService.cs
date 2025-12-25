using SqlEncodingFixer.ConsoleApp.Models;

namespace SqlEncodingFixer.ConsoleApp.Services
{
    /// <summary>
    /// Servicio para parsear argumentos de línea de comandos
    /// </summary>
    public interface IArgumentParserService
    {
        ApplicationOptions ParseArguments(string[] args);
    }

    public class ArgumentParserService : IArgumentParserService
    {
        public ApplicationOptions ParseArguments(string[] args)
        {
            var options = new ApplicationOptions();

            if (args == null || args.Length == 0)
            {
                throw new ArgumentException("El directorio de origen es obligatorio.");
            }

            // Primer argumento es el directorio
            options.SourceDirectory = args[0];

            // Parsear argumentos opcionales
            for (int i = 1; i < args.Length; i++)
            {
                var arg = args[i];

                if (arg.StartsWith("--ext=", StringComparison.OrdinalIgnoreCase))
                {
                    options.FileExtension = arg.Substring(6).TrimStart('.');
                }
                else if (arg.StartsWith("--lineending=", StringComparison.OrdinalIgnoreCase))
                {
                    var value = arg.Substring(13).ToUpperInvariant();
                    if (value == "CRLF" || value == "LF")
                    {
                        options.TargetLineEnding = value;
                    }
                    else
                    {
                        throw new ArgumentException($"Retorno de carro inválido: {value}. Use 'LF' o 'CRLF'.");
                    }
                }
                else if (arg.StartsWith("--backup=", StringComparison.OrdinalIgnoreCase))
                {
                    options.BackupDirectory = arg.Substring(9);
                }
                else if (arg == "--dryrun")
                {
                    options.DryRun = true;
                }
            }

            return options;
        }
    }
}
